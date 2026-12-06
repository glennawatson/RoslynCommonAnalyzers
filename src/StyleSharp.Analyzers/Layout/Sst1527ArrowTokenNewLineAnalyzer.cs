// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>
/// Reports an expression-bodied member whose <c>=&gt;</c> wraps onto the wrong side of its line break
/// (SST1527), configured with <c>stylesharp.arrow_token_new_line</c> (<c>after</c> | <c>before</c>;
/// default <c>after</c>). Only an arrow with an adjacent line break is checked, so a single-line
/// expression body is never touched.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst1527ArrowTokenNewLineAnalyzer : DiagnosticAnalyzer
{
    /// <summary>Rule-specific editorconfig key for the arrow placement (SST1527).</summary>
    internal const string SpecificKey = "stylesharp.SST1527.arrow_token_new_line";

    /// <summary>General editorconfig key for the arrow placement.</summary>
    internal const string GeneralKey = "stylesharp.arrow_token_new_line";

    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(LayoutRules.ArrowTokenNewLine);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.ArrowExpressionClause);
    }

    /// <summary>Reports an expression-body arrow on the wrong side of its line break.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var clause = (ArrowExpressionClauseSyntax)context.Node;
        var arrow = clause.ArrowToken;
        var breakBefore = LayoutHelpers.HasLineBreakBefore(arrow);
        var breakAfter = LayoutHelpers.HasLineBreakAfter(arrow);
        if ((!breakBefore && !breakAfter) || SitsAcrossADirective(arrow))
        {
            return;
        }

        if (!LayoutHelpers.IsBreakMisplaced(context, SpecificKey, GeneralKey, defaultBreakBefore: false, breakBefore, breakAfter, out var wantBreakBefore))
        {
            return;
        }

        LayoutHelpers.ReportMisplacedBreak(context, LayoutRules.ArrowTokenNewLine, arrow, wantBreakBefore);
    }

    /// <summary>Returns whether a conditional directive sits between the arrow and the signature.</summary>
    /// <param name="arrow">The expression body's arrow token.</param>
    /// <returns><see langword="true"/> when moving the arrow would move it across the directive.</returns>
    /// <remarks>
    /// An expression body written once per <c>#if</c> branch keeps the arrow inside the branch. Moving it
    /// up to the signature would hoist it out of the branch and change which body each one selects.
    /// </remarks>
    private static bool SitsAcrossADirective(SyntaxToken arrow)
    {
        // The parser always attaches a directive to the leading trivia of the token after it, never to the
        // trailing trivia of the token before, so the arrow's leading trivia is the only place to look.
        foreach (var trivia in arrow.LeadingTrivia)
        {
            if (trivia.IsDirective)
            {
                return true;
            }
        }

        return false;
    }
}
