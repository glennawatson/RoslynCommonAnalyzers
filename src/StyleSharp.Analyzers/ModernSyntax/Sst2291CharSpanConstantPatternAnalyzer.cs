// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Match a character span against a string pattern (SST2291).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2291CharSpanConstantPatternAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptors the analyzer can report.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(ModernSyntaxRules.UseCharSpanConstantPattern);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.InvocationExpression);
    }

    /// <summary>Reports character span equality against a literal that can be used as a pattern.</summary>
    /// <param name="context">The invocation to analyze.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;
        if (invocation.Expression is not MemberAccessExpressionSyntax { Name.Identifier.ValueText: "SequenceEqual", Expression: var receiver }
            || invocation.ArgumentList.Arguments is not [var argument]
            || !argument.Expression.IsKind(SyntaxKind.StringLiteralExpression)
            || !LanguageVersions.IsAtLeast(invocation, LanguageVersion.CSharp11)
            || !IsMemoryExtensionsCall(context, invocation)
            || !IsCharacterSpan(context, receiver))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(ModernSyntaxRules.UseCharSpanConstantPattern, invocation.GetLocation()));
    }

    /// <summary>Checks that the invocation binds to an extension method from System.MemoryExtensions.</summary>
    /// <param name="context">The invocation's analysis context.</param>
    /// <param name="invocation">The invocation to bind.</param>
    /// <returns>Whether the method binds to the expected framework type.</returns>
    private static bool IsMemoryExtensionsCall(in SyntaxNodeAnalysisContext context, InvocationExpressionSyntax invocation) =>
        context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol is IMethodSymbol { ReducedFrom: { } reduced }
        && reduced.ContainingType.Name == "MemoryExtensions"
        && NamespaceChain.IsTopLevel(reduced.ContainingType.ContainingNamespace, nameof(System));

    /// <summary>Checks for a writable or read-only span of characters.</summary>
    /// <param name="context">The invocation's analysis context.</param>
    /// <param name="receiver">The receiver whose type is checked.</param>
    /// <returns>Whether the receiver is a framework character span.</returns>
    private static bool IsCharacterSpan(in SyntaxNodeAnalysisContext context, ExpressionSyntax receiver) =>
        context.SemanticModel.GetTypeInfo(receiver, context.CancellationToken).Type is INamedTypeSymbol
            {
                Name: "Span" or "ReadOnlySpan",
                TypeArguments: [{ SpecialType: SpecialType.System_Char }],
            } spanType
        && NamespaceChain.IsTopLevel(spanType.ContainingNamespace, nameof(System));
}
