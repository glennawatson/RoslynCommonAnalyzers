// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;

namespace PerformanceSharp.Analyzers;

/// <summary>Reports cancellable calls that omit an unambiguous token held by the current instance (PSH1319, opt-in).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Psh1319PassMemberCancellationTokenAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptor for omitted member tokens.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(ConcurrencyRules.PassMemberCancellationToken);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(static start =>
        {
            var tokenType = new LazyMetadataType(start.Compilation, CancellationTokenScope.TokenMetadataName);
            var targets = new LazyCompilationValue<ConcurrentDictionary<ISymbol, ImmutableArray<CancellationTokenOverload.TokenTarget>>>(
                start.Compilation,
                static _ => new ConcurrentDictionary<ISymbol, ImmutableArray<CancellationTokenOverload.TokenTarget>>(SymbolEqualityComparer.Default),
                runOnce: true);

            start.RegisterSymbolStartAction(
                scope => RegisterType(scope, tokenType, targets),
                SymbolKind.NamedType);
        });
    }

    /// <summary>Registers call analysis only when the type declares one usable source of cancellation.</summary>
    /// <param name="scope">The analysis scope for the declaring type.</param>
    /// <param name="tokenType">The lazily resolved token type.</param>
    /// <param name="targets">The lazily allocated overload cache.</param>
    private static void RegisterType(
        SymbolStartAnalysisContext scope,
        LazyMetadataType tokenType,
        LazyCompilationValue<ConcurrentDictionary<ISymbol, ImmutableArray<CancellationTokenOverload.TokenTarget>>> targets)
    {
        if (scope.Symbol is INamedTypeSymbol { TypeKind: TypeKind.Class or TypeKind.Struct, IsStatic: false } owner
            && MemberCancellationToken.Find(owner, tokenType, scope.Compilation, scope.CancellationToken) is { } source
            && tokenType.Get() is { } token)
        {
            scope.RegisterSyntaxNodeAction(context => AnalyzeInvocation(context, owner, token, source, targets), SyntaxKind.InvocationExpression);
        }
    }

    /// <summary>Reports a call only when the member token can be passed to the intended method.</summary>
    /// <param name="context">The call site.</param>
    /// <param name="owner">The type that declares the token source.</param>
    /// <param name="tokenType">The bound cancellation token type.</param>
    /// <param name="source">The member expression that supplies the token.</param>
    /// <param name="targets">The per-compilation overload cache.</param>
    private static void AnalyzeInvocation(
        in SyntaxNodeAnalysisContext context,
        INamedTypeSymbol owner,
        INamedTypeSymbol tokenType,
        string source,
        LazyCompilationValue<ConcurrentDictionary<ISymbol, ImmutableArray<CancellationTokenOverload.TokenTarget>>> targets)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;
        var model = context.SemanticModel;
        if (!SymbolEqualityComparer.Default.Equals(context.ContainingSymbol?.ContainingType, owner)
            || !CancellationTokenScope.CanUseInstance(invocation, owner.IsReferenceType)
            || ConditionalAccessSpeculation.ReachedThroughConditionalAccess(invocation.Expression)
            || HasTokenParameter(model, invocation, tokenType, context.CancellationToken)
            || CancellationTokenOverload.TryFindTarget(model, invocation, tokenType, targets.Get(), context.CancellationToken) is not { } target
            || !BindsWithMember(model, invocation, target, source))
        {
            return;
        }

        context.ReportDiagnostic(DiagnosticHelper.Create(
            ConcurrencyRules.PassMemberCancellationToken,
            invocation.SyntaxTree,
            invocation.Span,
            source,
            target.Method.Name));
    }

    /// <summary>Leaves token parameters to the parameter-based forwarding rule.</summary>
    /// <param name="model">The call's semantic model.</param>
    /// <param name="invocation">The call being checked.</param>
    /// <param name="tokenType">The cancellation token type.</param>
    /// <param name="cancellationToken">A token that cancels binding.</param>
    /// <returns>Whether a token parameter is in scope.</returns>
    private static bool HasTokenParameter(SemanticModel model, InvocationExpressionSyntax invocation, INamedTypeSymbol tokenType, CancellationToken cancellationToken) =>
        CancellationTokenScope.TryFindInScope(invocation) is { } parameter
        && CancellationTokenScope.TryResolveName(model, parameter, tokenType, cancellationToken) is not null;

    /// <summary>Proves the call still binds to the intended method with the member token.</summary>
    /// <param name="model">The call's semantic model.</param>
    /// <param name="invocation">The original call.</param>
    /// <param name="target">The proposed method and token slot.</param>
    /// <param name="source">The member expression to insert.</param>
    /// <returns>Whether the compiler chooses the intended method.</returns>
    private static bool BindsWithMember(SemanticModel model, InvocationExpressionSyntax invocation, CancellationTokenOverload.TokenTarget target, string source)
    {
        var arguments = invocation.ArgumentList.Arguments;
        var token = SyntaxFactory.Argument(SyntaxFactory.ParseExpression(source));
        var revised = CancellationTokenOverload.CanPassPositionally(arguments, target.TokenIndex)
            ? arguments.Insert(target.TokenIndex, token)
            : arguments.Add(token.WithNameColon(SyntaxFactory.NameColon(target.Method.Parameters[target.TokenIndex].Name)));
        return CancellationTokenOverload.BindsToTarget(model, invocation, invocation.ArgumentList.WithArguments(revised), target.Method);
    }
}
