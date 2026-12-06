// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Do not compare a new array by reference (SST2803).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2803NewArrayIdentityComparisonAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The diagnostic for this rule.</summary>
    private static readonly DiagnosticDescriptor Rule = DescriptorFactory.Create(
        "SST2803",
        "Do not compare a new array by reference",
        "This operator compares array identities, not their contents",
        "Correctness",
        "An array created in the comparison has a different identity, even if it contains identical elements.");

    /// <summary>The descriptors the analyzer can report.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(Rule);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.EqualsExpression, SyntaxKind.NotEqualsExpression);
    }

    /// <summary>Reports identity comparisons that create an array as an operand.</summary>
    /// <param name="context">The binary expression to check.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var comparison = (BinaryExpressionSyntax)context.Node;
        if (!IsArrayCreation(comparison.Left) && !IsArrayCreation(comparison.Right))
        {
            return;
        }

        var model = context.SemanticModel;
        var cancellationToken = context.CancellationToken;
        if (model.GetTypeInfo(comparison.Left, cancellationToken).Type is IArrayTypeSymbol
            && model.GetTypeInfo(comparison.Right, cancellationToken).Type is IArrayTypeSymbol
            && model.GetTypeInfo(comparison, cancellationToken).Type!.SpecialType == SpecialType.System_Boolean)
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, comparison.OperatorToken.GetLocation()));
        }
    }

    /// <summary>Identifies expressions that create a new array instance.</summary>
    /// <param name="expression">The comparison operand.</param>
    /// <returns>True when the operand necessarily produces a fresh array.</returns>
    private static bool IsArrayCreation(ExpressionSyntax expression) =>
        ExpressionShapes.WalkDownParentheses(expression) is ArrayCreationExpressionSyntax or ImplicitArrayCreationExpressionSyntax
            or CastExpressionSyntax { Type: ArrayTypeSyntax, Expression: CollectionExpressionSyntax { Elements: [ExpressionElementSyntax, ..] } };
}
