// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Flags <c>Substring</c> results passed to methods whose overload set accepts
/// <c>ReadOnlySpan&lt;char&gt;</c> in the same position (PSH1212). <c>AsSpan</c> takes the
/// same start and length arguments and produces the slice with no allocation. Reported only
/// when the span overload exists — identical apart from the one parameter — and when
/// <c>AsSpan</c> resolves at the call site, so the rename fix always compiles.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Psh1212AsSpanOverSubstringAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The sliced member name the syntax gate requires.</summary>
    internal const string SubstringMethodName = "Substring";

    /// <summary>The replacement member name.</summary>
    internal const string AsSpanMethodName = "AsSpan";

    /// <summary>The most arguments a Substring call carries (start and length).</summary>
    private const int MaxSliceArgumentCount = 2;

    /// <summary>The metadata name of the extensions type providing AsSpan.</summary>
    private const string MemoryExtensionsMetadataName = "System.MemoryExtensions";

    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(StringRules.UseAsSpanOverSubstring);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        CompilationStateRegistration.RegisterSyntaxNodeAction(
            context,
            static compilation => LazyCompilationProbe.CreateSynchronized(compilation, HasAsSpan),
            AnalyzeInvocation,
            SyntaxKind.InvocationExpression);
    }

    /// <summary>Returns whether an invocation is a plain <c>x.Substring(...)</c> in an argument position, before any binding.</summary>
    /// <param name="invocation">The invocation to inspect.</param>
    /// <returns><see langword="true"/> when the shape matches.</returns>
    internal static bool IsSubstringArgumentShape(InvocationExpressionSyntax invocation) =>
        invocation.ArgumentList.Arguments.Count is >= 1 and <= MaxSliceArgumentCount
            && invocation.Expression is MemberAccessExpressionSyntax { RawKind: (int)SyntaxKind.SimpleMemberAccessExpression } access
            && access.Name.Identifier.ValueText == SubstringMethodName
            && invocation.Parent is ArgumentSyntax { NameColon: null };

    /// <summary>Reports PSH1212 for a Substring argument the consumer can take as a span.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="hasAsSpan">Whether the compilation provides <c>AsSpan</c>, resolved on first demand.</param>
    private static void AnalyzeInvocation(in SyntaxNodeAnalysisContext context, LazyCompilationProbe hasAsSpan)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;
        if (!IsSubstringArgumentShape(invocation)
            || invocation.Parent!.Parent is not ArgumentListSyntax { Parent: InvocationExpressionSyntax outer } argumentList
            || !hasAsSpan.Get()
            || TryBindConsumer(context, invocation, outer) is not { } method)
        {
            return;
        }

        var index = argumentList.Arguments.IndexOf((ArgumentSyntax)invocation.Parent);
        var parameters = method.Parameters;
        if (index >= parameters.Length
            || parameters[index].Type.SpecialType != SpecialType.System_String
            || !HasSpanOverload(method, parameters, index)
            || !ResolvesAsSpan(context.SemanticModel, invocation.SpanStart, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(DiagnosticHelper.Create(
            StringRules.UseAsSpanOverSubstring,
            invocation.SyntaxTree,
            invocation.Span,
            method.Name));
    }

    /// <summary>Binds the consuming invocation when the sliced receiver is a string.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="invocation">The Substring invocation.</param>
    /// <param name="outer">The consuming invocation.</param>
    /// <returns>The consumer's method symbol, or <see langword="null"/>.</returns>
    private static IMethodSymbol? TryBindConsumer(in SyntaxNodeAnalysisContext context, InvocationExpressionSyntax invocation, InvocationExpressionSyntax outer)
    {
        var model = context.SemanticModel;
        var access = (MemberAccessExpressionSyntax)invocation.Expression;
        return model.GetTypeInfo(access.Expression, context.CancellationToken).Type?.SpecialType != SpecialType.System_String
            || model.GetSymbolInfo(outer, context.CancellationToken).Symbol is not IMethodSymbol method

            // A reduced extension call is also an extension method, so this one check covers both forms.
            || method.IsExtensionMethod
            ? null
            : method;
    }

    /// <summary>Scans the method group for a sibling overload taking a char span at the slot.</summary>
    /// <param name="method">The bound string-taking method.</param>
    /// <param name="parameters">The bound method's parameters.</param>
    /// <param name="index">The parameter position of the Substring result.</param>
    /// <returns><see langword="true"/> when the span overload exists.</returns>
    private static bool HasSpanOverload(IMethodSymbol method, in ImmutableArray<IParameterSymbol> parameters, int index)
    {
        foreach (var member in method.ContainingType.GetMembers(method.Name))
        {
            if (SiblingOverloads.IsSameShapeSibling(member, method, parameters.Length, out var sibling, out var siblingParameters)
                && SymbolEqualityComparer.Default.Equals(sibling.ReturnType, method.ReturnType)
                && AcceptsCharSpanAt(siblingParameters, parameters, index))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether a sibling's parameters match the method's except for a char-span slot.</summary>
    /// <param name="siblingParameters">The candidate overload's parameters.</param>
    /// <param name="parameters">The bound string-taking method's parameters.</param>
    /// <param name="index">The parameter position of the Substring result.</param>
    /// <returns><see langword="true"/> when the slot is <c>ReadOnlySpan&lt;char&gt;</c> and the other parameters match.</returns>
    /// <remarks>
    /// The caller has already required the return types to agree, otherwise the swap changes the call's own type:
    /// <c>Path.GetFileName(string)</c> returns a string while its span overload returns a span.
    /// </remarks>
    private static bool AcceptsCharSpanAt(in ImmutableArray<IParameterSymbol> siblingParameters, in ImmutableArray<IParameterSymbol> parameters, int index) =>
        SiblingOverloads.ParameterTypesMatchExcept(siblingParameters, parameters, index)
            && ReadOnlySpanType.IsSpanOf(siblingParameters[index].Type, SpecialType.System_Char);

    /// <summary>Returns whether the <c>AsSpan</c> extension is in scope at a position.</summary>
    /// <param name="model">The semantic model.</param>
    /// <param name="position">The lookup position.</param>
    /// <param name="cancellationToken">A token that cancels the lookup.</param>
    /// <returns><see langword="true"/> when the extension form binds after the rename.</returns>
    /// <remarks>
    /// The extension is in scope when <c>System</c> is imported (including a global or implicit using), when
    /// <c>System.MemoryExtensions</c> is imported with <c>using static</c>, or when the code sits inside the
    /// <c>System</c> namespace. Reading the import scopes binds only the using directives; a name lookup for
    /// <c>MemoryExtensions</c> instead populated the member map of every namespace in scope.
    /// </remarks>
    private static bool ResolvesAsSpan(SemanticModel model, int position, CancellationToken cancellationToken)
    {
        foreach (var scope in model.GetImportScopes(position, cancellationToken))
        {
            foreach (var import in scope.Imports)
            {
                if (IsSystemNamespaceOrMemoryExtensions(import.NamespaceOrType))
                {
                    return true;
                }
            }
        }

        // A position inside a member always has an enclosing symbol.
        for (var current = model.GetEnclosingSymbol(position, cancellationToken)!.ContainingNamespace; current is not null; current = current.ContainingNamespace)
        {
            if (IsSystemNamespace(current))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether an imported symbol makes <c>MemoryExtensions</c>' extension methods visible.</summary>
    /// <param name="symbol">The imported namespace or type.</param>
    /// <returns><see langword="true"/> for the <c>System</c> namespace or the <c>System.MemoryExtensions</c> type.</returns>
    private static bool IsSystemNamespaceOrMemoryExtensions(INamespaceOrTypeSymbol symbol) =>
        symbol is INamespaceSymbol ns
            ? IsSystemNamespace(ns)
            : symbol is INamedTypeSymbol { Name: nameof(MemoryExtensions), ContainingNamespace: { } containing } && IsSystemNamespace(containing);

    /// <summary>Returns whether a namespace is the top-level <c>System</c> namespace.</summary>
    /// <param name="ns">The namespace.</param>
    /// <returns><see langword="true"/> for <c>System</c>.</returns>
    private static bool IsSystemNamespace(INamespaceSymbol ns) =>
        ns is { Name: nameof(System), ContainingNamespace.IsGlobalNamespace: true };

    /// <summary>Returns whether the compilation provides an AsSpan member.</summary>
    /// <param name="compilation">The analyzed compilation.</param>
    /// <returns><see langword="true"/> when the extensions type declares AsSpan.</returns>
    private static bool HasAsSpan(Compilation compilation) =>
        compilation.GetTypeByMetadataName(MemoryExtensionsMetadataName) is { } extensions
            && !extensions.GetMembers(AsSpanMethodName).IsEmpty;
}
