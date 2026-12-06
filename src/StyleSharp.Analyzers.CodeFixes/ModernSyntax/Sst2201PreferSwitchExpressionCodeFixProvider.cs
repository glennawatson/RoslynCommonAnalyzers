// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Rewrites a return-only switch statement as a switch expression (SST2201).</summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sst2201PreferSwitchExpressionCodeFixProvider))]
[Shared]
public sealed class Sst2201PreferSwitchExpressionCodeFixProvider : CodeFixProvider
{
    /// <summary>Batches this fix's edits across a document.</summary>
    private static readonly BatchEditFixAllProvider FixAll = new(TryRewrite);

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArrays.Of(ModernSyntaxRules.PreferSwitchExpression.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => FixAll;

    /// <inheritdoc/>
    public override Task RegisterCodeFixesAsync(CodeFixContext context) =>
        ReplaceNodeCodeFix.RegisterAsync(
            context,
            "Rewrite switch as an expression",
            nameof(Sst2201PreferSwitchExpressionCodeFixProvider),
            static (root, diagnostic) => DiagnosticAncestor.Find<SwitchStatementSyntax>(root, diagnostic.Location.SourceSpan) is not null,
            TryRewrite);

    /// <summary>Resolves the reported switch statement and builds the switch-expression return statement.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to fix.</param>
    /// <returns>The nodes to swap, or <see langword="null"/> when the switch cannot be rewritten.</returns>
    internal static NodeReplacement? TryRewrite(SyntaxNode root, Diagnostic diagnostic)
    {
        var switchStatement = DiagnosticAncestor.Find<SwitchStatementSyntax>(root, diagnostic.Location.SourceSpan);
        if (switchStatement is null || !Sst2201PreferSwitchExpressionAnalyzer.IsReturnOnlySwitchExpressionCandidate(switchStatement))
        {
            return null;
        }

        SeparatedSyntaxList<SwitchExpressionArmSyntax> arms = default;
        var sections = switchStatement.Sections;
        for (var i = 0; i < sections.Count; i++)
        {
            arms = arms.Add(CreateArm(sections[i]));
        }

        var switchExpression = SyntaxFactory.SwitchExpression(switchStatement.Expression.WithoutTrivia(), arms);
        return new NodeReplacement(
            switchStatement,
            SyntaxFactory.ReturnStatement(
                default,
                SyntaxFactory.Token(switchStatement.GetLeadingTrivia(), SyntaxKind.ReturnKeyword, SyntaxFactory.TriviaList(SyntaxFactory.ElasticMarker)),
                switchExpression,
                SyntaxFactory.Token(SyntaxFactory.TriviaList(SyntaxFactory.ElasticMarker), SyntaxKind.SemicolonToken, switchStatement.GetTrailingTrivia())));
    }

    /// <summary>Creates a switch expression arm from a switch section.</summary>
    /// <param name="section">The switch section to rewrite.</param>
    /// <returns>The switch expression arm.</returns>
    /// <remarks>
    /// The candidate check admits only sections with one label and one statement, a <c>return</c> with a value
    /// or a <c>throw</c> with an exception. A label is a <c>default</c>, a <c>case</c> constant or a
    /// <c>case</c> pattern, the only three kinds the language has.
    /// </remarks>
    private static SwitchExpressionArmSyntax CreateArm(SwitchSectionSyntax section)
    {
        var pattern = section.Labels[0] switch
        {
            DefaultSwitchLabelSyntax => SyntaxFactory.DiscardPattern(),
            CaseSwitchLabelSyntax caseLabel => SyntaxFactory.ConstantPattern(caseLabel.Value.WithoutTrivia()),
            _ => ((CasePatternSwitchLabelSyntax)section.Labels[0]).Pattern.WithoutTrivia(),
        };

        var expression = section.Statements[0] is ReturnStatementSyntax returnStatement
            ? returnStatement.Expression!
            : SyntaxFactory.ThrowExpression(((ThrowStatementSyntax)section.Statements[0]).Expression!.WithoutTrivia());

        return SyntaxFactory.SwitchExpressionArm(pattern, expression.WithoutTrivia());
    }
}
