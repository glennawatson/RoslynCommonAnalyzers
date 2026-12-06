// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>
/// Reports a value owned by a <c>using</c> that is returned out of the <c>using</c> scope (SST2423):
/// <c>return local;</c>, an element of <c>return (local, …);</c>, or <c>yield return local;</c>, where
/// <c>local</c> is declared by a <c>using</c> declaration or a <c>using</c> statement (including
/// <c>await using</c>). The <c>using</c> disposes the value on the way out through the return, so the
/// caller receives an object that was disposed during the return, and the failure surfaces later as an
/// <c>ObjectDisposedException</c> with a misleading stack.
/// </summary>
/// <remarks>
/// The clean path is syntactic: the rule only binds a <c>return</c>/<c>yield return</c> whose expression
/// is a bare identifier, or a tuple of identifiers. Anything else — a member of the value, a different
/// object, a method call — never reaches the semantic model.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2423DisposableReturnedFromUsingAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(CorrectnessRules.DisposableReturnedFromUsing);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        CompilationStateRegistration.RegisterSyntaxNodeAction(
            context,
            static compilation => new LazyCompilationValue<DisposableTypes?>(compilation, DisposableTypes.Create),
            Analyze,
            SyntaxKind.ReturnStatement,
            SyntaxKind.YieldReturnStatement);
    }

    /// <summary>Analyzes one return or yield-return statement.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="types">The lazily resolved disposal types for this compilation.</param>
    private static void Analyze(in SyntaxNodeAnalysisContext context, LazyCompilationValue<DisposableTypes?> types)
    {
        // The rule only registers return and yield return statements.
        var expression = context.Node is ReturnStatementSyntax returnStatement
            ? returnStatement.Expression
            : ((YieldStatementSyntax)context.Node).Expression;

        switch (expression)
        {
            case IdentifierNameSyntax identifier:
            {
                CheckIdentifier(context, types, identifier);
                break;
            }

            case TupleExpressionSyntax tuple:
            {
                var arguments = tuple.Arguments;
                for (var i = 0; i < arguments.Count; i++)
                {
                    if (arguments[i].Expression is IdentifierNameSyntax element)
                    {
                        CheckIdentifier(context, types, element);
                    }
                }

                break;
            }
        }
    }

    /// <summary>Reports when an identifier resolves to a <c>using</c>-owned disposable being returned.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="types">The lazily resolved disposal types for this compilation.</param>
    /// <param name="identifier">The returned identifier.</param>
    private static void CheckIdentifier(in SyntaxNodeAnalysisContext context, LazyCompilationValue<DisposableTypes?> types, IdentifierNameSyntax identifier)
    {
        if (context.SemanticModel.GetSymbolInfo(identifier, context.CancellationToken).Symbol is not ILocalSymbol { IsUsing: true } local
            || ReturnsFromNestedFunction(context.Node, local)
            || types.Get() is not { } resolved
            || !resolved.ImplementsDisposable(local.Type))
        {
            return;
        }

        context.ReportDiagnostic(DiagnosticHelper.Create(
            CorrectnessRules.DisposableReturnedFromUsing,
            identifier.GetLocation(),
            local.Name));
    }

    /// <summary>Returns whether the return exits a lambda or local function nested inside the local's scope.</summary>
    /// <param name="returnStatement">The return or yield-return statement.</param>
    /// <param name="local">The <c>using</c> local being returned.</param>
    /// <returns><see langword="true"/> when the return leaves a callback, not the <c>using</c> scope.</returns>
    /// <remarks>
    /// A callback that captures the local hands it to whoever invoked the callback, while the owning scope is
    /// still running. Whether that caller keeps it past the scope is not visible here, so it is not reported.
    /// </remarks>
    private static bool ReturnsFromNestedFunction(SyntaxNode returnStatement, ILocalSymbol local) =>
        returnStatement.FirstAncestorOrSelf<SyntaxNode>(static current => current is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or MemberDeclarationSyntax)
            is (AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax) and var function
        && !function.Span.Contains(local.Locations[0].SourceSpan);
}
