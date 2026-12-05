// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>
/// Reports a conditional expression with exactly one boolean-literal branch (SST2288):
/// <c>a ? b : false</c> is <c>a &amp;&amp; b</c>, and <c>a ? true : b</c> is <c>a || b</c>.
/// </summary>
/// <remarks>
/// The shape match is syntactic, so a conditional that is not this shape costs one pattern match. Only once a
/// branch is known to be a literal is the other branch bound and the rewrite text built.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2288UseLogicalOperatorAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(ModernSyntaxRules.UseLogicalOperatorOverConditional);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.ConditionalExpression);
    }

    /// <summary>Classifies a conditional whose branches include exactly one boolean literal.</summary>
    /// <param name="conditional">The conditional expression.</param>
    /// <param name="negateCondition">Whether the rewrite negates the condition.</param>
    /// <param name="isConjunction">Whether the rewrite uses <c>&amp;&amp;</c> rather than <c>||</c>.</param>
    /// <param name="other">The branch that is not a literal.</param>
    /// <returns><see langword="true"/> when the conditional folds to a logical operator.</returns>
    /// <remarks>
    /// <c>a ? b : false</c> keeps the condition and conjoins; <c>a ? b : true</c> negates it and disjoins;
    /// <c>a ? true : b</c> keeps and disjoins; <c>a ? false : b</c> negates and conjoins. A conditional whose
    /// branches are both literals is left to the rule that collapses it to the condition.
    /// </remarks>
    internal static bool TryClassify(
        ConditionalExpressionSyntax conditional,
        out bool negateCondition,
        out bool isConjunction,
        out ExpressionSyntax other)
    {
        negateCondition = false;
        isConjunction = false;
        other = null!;

        var whenTrue = LiteralValue(conditional.WhenTrue);
        var whenFalse = LiteralValue(conditional.WhenFalse);
        if (whenTrue.HasValue == whenFalse.HasValue)
        {
            return false;
        }

        if (whenFalse is { } falseLiteral)
        {
            other = conditional.WhenTrue;
            isConjunction = !falseLiteral;
            negateCondition = falseLiteral;
            return true;
        }

        other = conditional.WhenFalse;
        var trueLiteral = whenTrue!.Value;
        isConjunction = !trueLiteral;
        negateCondition = !trueLiteral;
        return true;
    }

    /// <summary>Gets the value of a boolean literal branch.</summary>
    /// <param name="expression">The branch expression.</param>
    /// <returns>The literal's value, or <see langword="null"/> when the branch is not a boolean literal.</returns>
    private static bool? LiteralValue(ExpressionSyntax expression) => expression.Kind() switch
    {
        SyntaxKind.TrueLiteralExpression => true,
        SyntaxKind.FalseLiteralExpression => false,
        _ => null,
    };

    /// <summary>Reports one conditional that folds to a logical operator.</summary>
    /// <param name="context">The syntax node context.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var conditional = (ConditionalExpressionSyntax)context.Node;
        if (!TryClassify(conditional, out var negate, out var conjunction, out var other))
        {
            return;
        }

        // '&&' and '||' take two bool operands. The branch opposite the literal can be 'bool?' or 'null' and
        // still make a legal conditional, and the folded operator would then have nothing to apply.
        // A bare 'default' takes its type from the other branch, so it has none once it is an operand.
        if (ExpressionShapes.WalkDownParentheses(other).IsKind(SyntaxKind.DefaultLiteralExpression)
            || context.SemanticModel.GetTypeInfo(other, context.CancellationToken).Type is not { SpecialType: SpecialType.System_Boolean })
        {
            return;
        }

        var condition = negate ? NegatedText(conditional.Condition) : conditional.Condition.ToString();
        var suggestion = $"{condition} {(conjunction ? "&&" : "||")} {other}";
        context.ReportDiagnostic(DiagnosticHelper.Create(
            ModernSyntaxRules.UseLogicalOperatorOverConditional,
            conditional.SyntaxTree,
            conditional.Span,
            suggestion));
    }

    /// <summary>Renders a negated condition the way the code fix writes it.</summary>
    /// <param name="condition">The condition to negate.</param>
    /// <returns>The negated text, parenthesized where <c>!</c> would otherwise bind too tightly.</returns>
    /// <remarks>
    /// A bare <c>!</c> in front of a pattern or a binary operator binds to the left operand alone, so the
    /// message would name an expression that does not compile.
    /// </remarks>
    private static string NegatedText(ExpressionSyntax condition)
    {
        var inner = ExpressionShapes.WalkDownParentheses(condition);
        if (inner is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalNotExpression } negation)
        {
            return ExpressionShapes.WalkDownParentheses(negation.Operand).WithoutTrivia().ToString();
        }

        if (condition.SyntaxTree.Options is CSharpParseOptions { LanguageVersion: >= LanguageVersion.CSharp9 })
        {
            switch (inner)
            {
                case IsPatternExpressionSyntax pattern:
                {
                    var flipped = pattern.Pattern is UnaryPatternSyntax { RawKind: (int)SyntaxKind.NotPattern } negated
                        ? negated.Pattern.WithoutTrivia().ToString()
                        : $"not {pattern.Pattern.WithoutTrivia()}";
                    return $"{pattern.Expression.WithoutTrivia()} is {flipped}";
                }

                case BinaryExpressionSyntax { RawKind: (int)SyntaxKind.IsExpression } typeTest:
                    return $"{typeTest.Left.WithoutTrivia()} is not {typeTest.Right.WithoutTrivia()}";
            }
        }

        var text = inner.WithoutTrivia().ToString();
        return PrimaryExpressionClassification.IsPrimary(inner) ? $"!{text}" : $"!({text})";
    }
}
