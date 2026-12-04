// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Formatting;

namespace StyleSharp.Analyzers;

/// <summary>
/// Inverts a trailing wrapping <c>if</c> into an early-exit guard (SST2273): the condition is negated to head
/// a <c>if (!cond) { return; }</c> (or <c>continue;</c> inside a loop), and the previously wrapped work is
/// lifted to the outer block. The rewritten block is formatter-annotated so the lifted work is re-indented.
/// </summary>
/// <remarks>
/// A directive anywhere in the wrapped body declines the fix. Lifting the work drops the body's braces, and
/// the <c>#endif</c> that closes a region inside it is the leading trivia of the brace that goes — so the
/// close disappears while the open rides out on a lifted statement.
/// </remarks>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sst2273PreferGuardClauseCodeFixProvider))]
[Shared]
public sealed class Sst2273PreferGuardClauseCodeFixProvider : CodeFixProvider
{
    /// <summary>Batches this fix's edits across a document.</summary>
    private static readonly BatchEditFixAllProvider FixAll = new((Func<SyntaxNode, SemanticModel, Diagnostic, NodeReplacement?>)TryRewrite);

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArrays.Of(ModernSyntaxRules.PreferGuardClause.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => FixAll;

    /// <inheritdoc/>
    public override Task RegisterCodeFixesAsync(CodeFixContext context) =>
        ReplaceNodeCodeFix.RegisterAsync(
            context,
            "Convert to an early-exit guard clause",
            nameof(Sst2273PreferGuardClauseCodeFixProvider),
            CanRewrite,
            TryRewrite);

    /// <summary>Resolves the reported <c>if</c> and rewrites its block with the guard and the lifted work.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="model">The semantic model, used to decide whether a relational operator can be flipped.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>The block replacement, or <see langword="null"/> when the shape no longer matches.</returns>
    private static NodeReplacement? TryRewrite(SyntaxNode root, SemanticModel model, Diagnostic diagnostic)
    {
        if (root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<IfStatementSyntax>() is not { } ifStatement
            || ifStatement.Parent is not BlockSyntax block
            || !Sst2273PreferGuardClauseAnalyzer.TryGetGuard(ifStatement, out var jumpKind)
            || DirectiveBoundaries.Cross(ifStatement, ifStatement.Statement.FullSpan)
            || !Sst2273PreferGuardClauseAnalyzer.IsBoolean(ifStatement.Condition, model, CancellationToken.None))
        {
            return null;
        }

        var guard = BuildGuard(ifStatement, jumpKind, model);

        // The rewrite is only correct if the guard tests the opposite of what the 'if' tested. Every branch of
        // Negate produces that by construction, so a guard that came back equivalent to the original condition
        // means the negation did not happen — and an inverted guard compiles clean and silently reverses which
        // work runs. Decline rather than emit one.
        if (SyntaxFactory.AreEquivalent(guard.Condition, ExpressionShapes.WalkDownParentheses(ifStatement.Condition), topLevel: false))
        {
            return null;
        }

        var index = block.Statements.IndexOf(ifStatement);
        var work = ifStatement.Statement is BlockSyntax body
            ? body.Statements
            : SyntaxFactory.SingletonList(ifStatement.Statement);

        var statements = block.Statements
            .RemoveAt(index)
            .Insert(index, guard)
            .InsertRange(index + 1, work);
        var newBlock = block.Update(block.AttributeLists, block.OpenBraceToken, statements, block.CloseBraceToken).WithAdditionalAnnotations(Formatter.Annotation);
        return new NodeReplacement(block, newBlock);
    }

    /// <summary>Builds the guard <c>if (!cond) { return; }</c> / <c>if (!cond) { continue; }</c>.</summary>
    /// <param name="ifStatement">The original trailing <c>if</c>, used for its leading trivia.</param>
    /// <param name="jumpKind">The jump kind for the guard.</param>
    /// <param name="model">The semantic model.</param>
    /// <returns>The formatter-friendly guard statement.</returns>
    /// <remarks>
    /// The jump is braced, and the guard carries a trailing line break, so the result satisfies the brace and
    /// blank-line rules a project may have enabled rather than trading one diagnostic for two.
    /// </remarks>
    private static IfStatementSyntax BuildGuard(IfStatementSyntax ifStatement, SyntaxKind jumpKind, SemanticModel model)
    {
        StatementSyntax jump = jumpKind == SyntaxKind.ContinueStatement
            ? SyntaxFactory.ContinueStatement()
            : SyntaxFactory.ReturnStatement();
        return SyntaxFactory.IfStatement(
            attributeLists: default,
            SyntaxFactory.Token(ifStatement.GetLeadingTrivia(), SyntaxKind.IfKeyword, SyntaxFactory.TriviaList(SyntaxFactory.ElasticMarker)),
            SyntaxFactory.Token(SyntaxKind.OpenParenToken),
            Negate(ifStatement.Condition, model),
            SyntaxFactory.Token(SyntaxKind.CloseParenToken),
            SyntaxFactory.Block(
                attributeLists: default,
                SyntaxFactory.Token(SyntaxKind.OpenBraceToken),
                SyntaxFactory.SingletonList(jump),
                SyntaxFactory.Token(SyntaxFactory.TriviaList(SyntaxFactory.ElasticMarker), SyntaxKind.CloseBraceToken, SyntaxFactory.TriviaList(SyntaxFactory.ElasticCarriageReturnLineFeed))),
            @else: null);
    }

    /// <summary>Negates a condition, pushing the negation inward rather than wrapping the whole thing.</summary>
    /// <param name="condition">The condition to negate.</param>
    /// <param name="model">The semantic model.</param>
    /// <returns>The trivia-free negated condition.</returns>
    /// <remarks>
    /// <para>
    /// A leading <c>!</c> is dropped, a pattern gains or loses its <c>not</c>, a comparison flips its
    /// operator, and <c>&amp;&amp;</c>/<c>||</c> distribute by De Morgan's laws — which preserve short-circuit
    /// order, since <c>!a || !b</c> evaluates <c>b</c> in exactly the cases <c>a &amp;&amp; b</c> did.
    /// </para>
    /// <para>
    /// A relational operator is only flipped when neither operand can be null or NaN: <c>!(a &lt; b)</c> is
    /// true for a NaN operand where <c>a &gt;= b</c> is false. Built-in equality can flip even there.
    /// User-defined operators are preserved inside <c>!(...)</c>.
    /// </para>
    /// </remarks>
    private static ExpressionSyntax Negate(ExpressionSyntax condition, SemanticModel model)
    {
        var inner = ExpressionShapes.WalkDownParentheses(condition);

        if (inner is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalNotExpression } negation
            && Sst2273PreferGuardClauseAnalyzer.IsBoolean(negation.Operand, model, CancellationToken.None))
        {
            return ExpressionShapes.WalkDownParentheses(negation.Operand).WithoutTrivia();
        }

        if (inner is IsPatternExpressionSyntax pattern && TryNegatePattern(pattern) is { } negatedPattern)
        {
            return negatedPattern;
        }

        if (inner is BinaryExpressionSyntax binary && TryNegateBinary(binary, model) is { } negatedBinary)
        {
            return negatedBinary;
        }

        var operand = PrimaryExpressionClassification.IsPrimary(inner)
            ? inner.WithoutTrivia()
            : SyntaxFactory.ParenthesizedExpression(inner.WithoutTrivia());
        return SyntaxFactory.PrefixUnaryExpression(SyntaxKind.LogicalNotExpression, operand);
    }

    /// <summary>Uses an opposite type test, Boolean operation, or comparison when it preserves meaning.</summary>
    /// <param name="binary">The binary condition to negate.</param>
    /// <param name="model">The semantic model for the original condition.</param>
    /// <returns>The equivalent negation, or null when the original expression must be kept intact.</returns>
    private static ExpressionSyntax? TryNegateBinary(BinaryExpressionSyntax binary, SemanticModel model) =>
        binary.IsKind(SyntaxKind.IsExpression)
            ? TryNegateTypeCheck(binary)
            : TryApplyDeMorgan(binary, model) ?? TryFlipComparison(binary, model);

    /// <summary>Distributes a negation over <c>&amp;&amp;</c> or <c>||</c> by De Morgan's laws.</summary>
    /// <param name="binary">The logical expression to negate.</param>
    /// <param name="model">The semantic model.</param>
    /// <returns>The distributed expression, or <see langword="null"/> when the operator is not a conjunction or disjunction.</returns>
    /// <remarks>
    /// Each operand is negated in turn, so <c>!(a &amp;&amp; b &gt; 0)</c> becomes <c>!a || b &lt;= 0</c>
    /// rather than stopping at one level. An operand that comes back as the opposite logical operator is
    /// parenthesized, because <c>&amp;&amp;</c> binds tighter than <c>||</c> and would otherwise regroup.
    /// </remarks>
    private static BinaryExpressionSyntax? TryApplyDeMorgan(BinaryExpressionSyntax binary, SemanticModel model)
    {
        var (resultKind, tokenKind, _) = binary.Kind() switch
        {
            SyntaxKind.LogicalAndExpression => new OperatorForm(SyntaxKind.LogicalOrExpression, SyntaxKind.BarBarToken, "||"),
            SyntaxKind.LogicalOrExpression => new OperatorForm(SyntaxKind.LogicalAndExpression, SyntaxKind.AmpersandAmpersandToken, "&&"),
            _ => new OperatorForm(SyntaxKind.None, SyntaxKind.None, string.Empty),
        };

        return resultKind == SyntaxKind.None
            || !Sst2273PreferGuardClauseAnalyzer.IsBoolean(binary.Left, model, CancellationToken.None)
            || !Sst2273PreferGuardClauseAnalyzer.IsBoolean(binary.Right, model, CancellationToken.None)
            ? null
            : SyntaxFactory.BinaryExpression(
            resultKind,
            Regroup(Negate(binary.Left, model), resultKind),
            SyntaxFactory.Token(SyntaxFactory.TriviaList(SyntaxFactory.Space), tokenKind, SyntaxFactory.TriviaList(SyntaxFactory.Space)),
            Regroup(Negate(binary.Right, model), resultKind));
    }

    /// <summary>Parenthesizes an operand whose own operator would regroup inside the one being built.</summary>
    /// <param name="operand">The negated operand.</param>
    /// <param name="outerKind">The logical operator the operand is being placed under.</param>
    /// <returns>The operand, parenthesized when precedence requires it.</returns>
    private static ExpressionSyntax Regroup(ExpressionSyntax operand, SyntaxKind outerKind) =>
        outerKind == SyntaxKind.LogicalAndExpression && operand.IsKind(SyntaxKind.LogicalOrExpression)
            ? SyntaxFactory.ParenthesizedExpression(operand)
            : operand;

    /// <summary>Flips a comparison to its opposite operator, when that is exactly the negation.</summary>
    /// <param name="binary">The comparison to flip.</param>
    /// <param name="model">The semantic model.</param>
    /// <returns>The flipped comparison, or <see langword="null"/> when flipping would not preserve meaning.</returns>
    private static BinaryExpressionSyntax? TryFlipComparison(BinaryExpressionSyntax binary, SemanticModel model)
    {
        if (!ExpressionSimplificationAnalyzer.TryGetOpposite(binary.Kind(), out var expressionKind, out var tokenKind, out _)
            || model.GetSymbolInfo(binary, CancellationToken.None).Symbol is IMethodSymbol { MethodKind: MethodKind.UserDefinedOperator })
        {
            return null;
        }

        // '!(a < b)' is true when an operand is NaN and 'a >= b' is false, so a relational flip needs both
        // operands to be values that can be neither null nor NaN. Equality agrees either way.
        return ExpressionSimplificationAnalyzer.IsRelational(binary.Kind())
            && (ExpressionSimplificationAnalyzer.IsUnsafeRelationalOperand(binary.Left, model, CancellationToken.None)
                || ExpressionSimplificationAnalyzer.IsUnsafeRelationalOperand(binary.Right, model, CancellationToken.None))
            ? null
            : SyntaxFactory.BinaryExpression(
            expressionKind,
            binary.Left.WithoutTrivia(),
            SyntaxFactory.Token(SyntaxFactory.TriviaList(SyntaxFactory.Space), tokenKind, SyntaxFactory.TriviaList(SyntaxFactory.Space)),
            binary.Right.WithoutTrivia());
    }

    /// <summary>Negates an <c>is</c> pattern by adding or removing its <c>not</c>, when that is legal.</summary>
    /// <param name="expression">The pattern expression to negate.</param>
    /// <returns>The negated pattern, or <see langword="null"/> when it must be wrapped in <c>!</c> instead.</returns>
    /// <remarks>
    /// <c>x is not null</c> reads better negated as <c>x is null</c> than as <c>!(x is not null)</c>. Adding a
    /// <c>not</c> is only legal for a pattern that binds nothing — a <c>not</c> pattern cannot declare a
    /// variable — so a declaration or recursive pattern falls through to the <c>!</c> wrapper.
    /// </remarks>
    private static IsPatternExpressionSyntax? TryNegatePattern(IsPatternExpressionSyntax expression) => expression.Pattern switch
    {
        UnaryPatternSyntax { RawKind: (int)SyntaxKind.NotPattern } negated
            => expression.Update(
                expression.Expression.WithLeadingTrivia(default(SyntaxTriviaList)),
                expression.IsKeyword,
                negated.Pattern.WithoutTrivia()),
        ConstantPatternSyntax or TypePatternSyntax when LanguageVersions.IsAtLeast(expression, LanguageVersion.CSharp9)
            => expression.Update(
                expression.Expression.WithLeadingTrivia(default(SyntaxTriviaList)),
                expression.IsKeyword,
                SyntaxFactory.UnaryPattern(expression.Pattern.WithoutTrivia())),
        _ => null,
    };

    /// <summary>Negates a classic <c>x is T</c> type check as the <c>x is not T</c> pattern.</summary>
    /// <param name="typeCheck">The <c>is</c> type check.</param>
    /// <returns>The negated pattern, or <see langword="null"/> below C# 9, where <c>not</c> patterns do not exist.</returns>
    private static IsPatternExpressionSyntax? TryNegateTypeCheck(BinaryExpressionSyntax typeCheck) => typeCheck.Right is not TypeSyntax type
            || typeCheck.SyntaxTree.Options is not CSharpParseOptions { LanguageVersion: >= LanguageVersion.CSharp9 }
        ? null
        : SyntaxFactory.IsPatternExpression(
            typeCheck.Left.WithoutTrivia(),
            SyntaxFactory.UnaryPattern(SyntaxFactory.TypePattern(type.WithoutTrivia())));

    /// <summary>Checks the trailing guard and directive boundary before constructing its negation.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="model">The semantic model for the original condition.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>Whether the wrapped work can be lifted into the enclosing block.</returns>
    private static bool CanRewrite(SyntaxNode root, SemanticModel model, Diagnostic diagnostic) =>
        root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<IfStatementSyntax>() is { } ifStatement
            && Sst2273PreferGuardClauseAnalyzer.TryGetGuard(ifStatement, out _)
            && !DirectiveBoundaries.Cross(ifStatement, ifStatement.Statement.FullSpan)
            && Sst2273PreferGuardClauseAnalyzer.IsBoolean(ifStatement.Condition, model, CancellationToken.None);
}
