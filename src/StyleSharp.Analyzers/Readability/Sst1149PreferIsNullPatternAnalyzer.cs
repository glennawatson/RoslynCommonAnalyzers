// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>
/// Reports null checks written as <c>x == null</c> / <c>x != null</c> (SST1149), preferring
/// the pattern forms <c>x is null</c> / <c>x is not null</c>. The check stays syntactic on the
/// hot path and only consults semantic information after it has found a candidate, where it
/// suppresses diagnostics inside expression-tree lambdas because pattern matching is not legal
/// there.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst1149PreferIsNullPatternAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(ReadabilityRules.PreferIsNullPattern);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterSyntaxNodeAction(static nodeContext => Analyze(nodeContext), SyntaxKind.EqualsExpression, SyntaxKind.NotEqualsExpression);
    }

    /// <summary>Returns whether the comparison checks one operand against the <c>null</c> literal.</summary>
    /// <param name="binary">The comparison expression.</param>
    /// <param name="operand">The non-null operand when matched.</param>
    /// <returns><see langword="true"/> when exactly one side is the <c>null</c> literal.</returns>
    internal static bool TryGetNullComparison(BinaryExpressionSyntax binary, out ExpressionSyntax? operand)
    {
        var leftNull = binary.Left.IsKind(SyntaxKind.NullLiteralExpression);
        var rightNull = binary.Right.IsKind(SyntaxKind.NullLiteralExpression);
        if (leftNull == rightNull)
        {
            operand = null;
            return false;
        }

        operand = leftNull ? binary.Right : binary.Left;
        return true;
    }

    /// <summary>Returns the preferred null-check pattern text for a comparison kind.</summary>
    /// <param name="kind">The comparison kind.</param>
    /// <returns><c>is null</c> or <c>is not null</c>.</returns>
    internal static string PatternText(SyntaxKind kind) =>
        kind == SyntaxKind.NotEqualsExpression ? "is not null" : "is null";

    /// <summary>Reports SST1149 when a null comparison can be rewritten as an <c>is</c>-pattern.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    private static void Analyze(in SyntaxNodeAnalysisContext context)
    {
        var binary = (BinaryExpressionSyntax)context.Node;

        // 'x is null' is a C# 7 feature; the negated 'x is not null' pattern only arrived in C# 9.
        // Below the required version the suggested fix would not compile, so stay silent.
        var requiredVersion = binary.IsKind(SyntaxKind.NotEqualsExpression) ? LanguageVersion.CSharp9 : LanguageVersion.CSharp7;
        if (context.Node.SyntaxTree.Options is not CSharpParseOptions options || options.LanguageVersion < requiredVersion)
        {
            return;
        }

        if (!TryGetNullComparison(binary, out _))
        {
            return;
        }

        if (NullPatternContext.IsInExpressionTree(binary, context.SemanticModel, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(ReadabilityRules.PreferIsNullPattern, binary.GetLocation(), PatternText(binary.Kind())));
    }
}
