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
            || context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol is not IMethodSymbol
            {
                ReducedFrom.ContainingType:
                {
                    Name: "MemoryExtensions",
                    ContainingNamespace: { Name: nameof(System), ContainingNamespace.IsGlobalNamespace: true },
                },
            }
            || context.SemanticModel.GetTypeInfo(receiver, context.CancellationToken).Type is not INamedTypeSymbol
            {
                Name: "Span" or "ReadOnlySpan",
                TypeArguments: [{ SpecialType: SpecialType.System_Char }],
                ContainingNamespace: { Name: nameof(System), ContainingNamespace.IsGlobalNamespace: true },
            })
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(ModernSyntaxRules.UseCharSpanConstantPattern, invocation.GetLocation()));
    }
}
