// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Test a nullable value with a null pattern (SST2290).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2290NullableHasValuePatternAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The diagnostic for this rule.</summary>
    private static readonly DiagnosticDescriptor Rule = DescriptorFactory.CreateInfo(
        "SST2290",
        "Test a nullable value with a null pattern",
        "Express this HasValue check as a null pattern",
        "ModernSyntax",
        "A null pattern expresses the presence or absence of a nullable value without relying on the HasValue member.");

    /// <summary>The descriptors the analyzer can report.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(Rule);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.SimpleMemberAccessExpression);
    }

    /// <summary>Reports a nullable presence check where a null pattern can be written.</summary>
    /// <param name="context">The member access to analyze.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var access = (MemberAccessExpressionSyntax)context.Node;
        if (access.Name.Identifier.ValueText != "HasValue"
            || !LanguageVersions.IsAtLeast(access, LanguageVersion.CSharp9)
            || context.SemanticModel.GetSymbolInfo(access, context.CancellationToken).Symbol is not IPropertySymbol
            {
                ContainingType.OriginalDefinition.SpecialType: SpecialType.System_Nullable_T,
            }
            || access.FirstAncestorOrSelf<ArgumentSyntax>() is
            {
                Parent.Parent: InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" } },
            }
            || access.FirstAncestorOrSelf<QueryExpressionSyntax>() is not null
            || NullPatternContext.IsInExpressionTree(access, context.SemanticModel, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule, access.GetLocation()));
    }
}
