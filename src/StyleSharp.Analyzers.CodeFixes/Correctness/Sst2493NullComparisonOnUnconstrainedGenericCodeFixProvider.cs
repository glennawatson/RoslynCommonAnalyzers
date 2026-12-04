// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>
/// Rewrites <c>x == null</c> / <c>x != null</c> on an unconstrained type parameter (SST2493) to the
/// constant pattern <c>x is null</c> / <c>x is not null</c>, which is correct for every substitution and
/// never boxes. The non-null operand is kept; the whole comparison takes its place.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sst2493NullComparisonOnUnconstrainedGenericCodeFixProvider))]
[Shared]
public sealed class Sst2493NullComparisonOnUnconstrainedGenericCodeFixProvider : CodeFixProvider
{
    /// <summary>Batches this fix's edits across a document.</summary>
    private static readonly BatchEditFixAllProvider FixAll = new(TryRewrite);

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArrays.Of(CorrectnessRules.NullComparisonOnUnconstrainedGeneric.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => FixAll;

    /// <inheritdoc/>
    public override Task RegisterCodeFixesAsync(CodeFixContext context) =>
        ReplaceNodeCodeFix.RegisterAsync(
            context,
            "Use 'is null' / 'is not null'",
            nameof(Sst2493NullComparisonOnUnconstrainedGenericCodeFixProvider),
            CanRewrite,
            TryRewrite);

    /// <summary>Checks applicability without constructing replacement syntax.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>Whether the reported shape can be rewritten.</returns>
    private static bool CanRewrite(SyntaxNode root, Diagnostic diagnostic) =>
        root.FindNode(diagnostic.Location.SourceSpan)?.FirstAncestorOrSelf<BinaryExpressionSyntax>() is { } binary
            && Sst2493NullComparisonOnUnconstrainedGenericAnalyzer.SupportsNullPattern(binary)
            && ExpressionShapes.OperandComparedToNull(binary) is { };

    /// <summary>Resolves the reported comparison and builds its constant-pattern replacement.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>The node to replace, or <see langword="null"/> when the shape no longer matches.</returns>
    private static NodeReplacement? TryRewrite(SyntaxNode root, Diagnostic diagnostic)
    {
        if (root.FindNode(diagnostic.Location.SourceSpan)?.FirstAncestorOrSelf<BinaryExpressionSyntax>() is not { } binary
            || !Sst2493NullComparisonOnUnconstrainedGenericAnalyzer.SupportsNullPattern(binary)
            || ExpressionShapes.OperandComparedToNull(binary) is not { } operand)
        {
            return null;
        }

        var pattern = NullPattern(binary.IsKind(SyntaxKind.NotEqualsExpression));
        var isKeyword = SyntaxFactory.Token(SyntaxFactory.TriviaList(SyntaxFactory.Space), SyntaxKind.IsKeyword, SyntaxFactory.TriviaList(SyntaxFactory.Space));
        var replacement = SyntaxFactory.IsPatternExpression(operand.WithoutTrivia(), isKeyword, pattern)
            .WithTriviaFrom(binary);
        return new NodeReplacement(binary, replacement);
    }

    /// <summary>Builds the <c>null</c> constant pattern, negated for a not-equal comparison.</summary>
    /// <param name="negated">Whether the comparison was <c>!=</c>.</param>
    /// <returns>The pattern <c>null</c> or <c>not null</c>.</returns>
    private static PatternSyntax NullPattern(bool negated)
    {
        var constant = SyntaxFactory.ConstantPattern(SyntaxFactory.LiteralExpression(SyntaxKind.NullLiteralExpression));
        if (!negated)
        {
            return constant;
        }

        var notKeyword = SyntaxFactory.Token(default, SyntaxKind.NotKeyword, SyntaxFactory.TriviaList(SyntaxFactory.Space));
        return SyntaxFactory.UnaryPattern(notKeyword, constant);
    }
}
