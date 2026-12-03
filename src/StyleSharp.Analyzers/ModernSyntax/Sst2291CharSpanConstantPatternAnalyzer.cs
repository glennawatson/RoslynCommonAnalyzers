// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Match a character span against a string pattern (SST2291).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2291CharSpanConstantPatternAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The diagnostic for this rule.</summary>
    private static readonly DiagnosticDescriptor Rule = DescriptorFactory.CreateInfo(
        "SST2291",
        "Match a character span against a string pattern",
        "Match this character span with a constant string pattern",
        "ModernSyntax",
        "C# 11 can match a Span<char> or ReadOnlySpan<char> directly against a string literal.");

    /// <summary>The descriptors the analyzer can report.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(Rule);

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

        context.ReportDiagnostic(Diagnostic.Create(Rule, invocation.GetLocation()));
    }
}
