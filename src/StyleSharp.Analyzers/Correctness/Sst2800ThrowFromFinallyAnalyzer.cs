// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Keep exceptions from escaping cleanup (SST2800).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2800ThrowFromFinallyAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The diagnostic for this rule.</summary>
    private static readonly DiagnosticDescriptor Rule = DescriptorFactory.Create(
        "SST2800",
        "Keep exceptions from escaping cleanup",
        "Throwing from this finally block can replace the exception already in flight",
        "Correctness",
        "A throw that escapes a finally block can replace the exception that triggered cleanup.");

    /// <summary>The descriptors the analyzer can report.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(Rule);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.ThrowStatement, SyntaxKind.ThrowExpression);
    }

    /// <summary>Reports a throw that can escape a finally clause.</summary>
    /// <param name="context">The throw under analysis.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var node = context.Node;
        for (var ancestor = node.Parent; ancestor is not null; ancestor = ancestor.Parent)
        {
            if (ancestor is FinallyClauseSyntax)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rule, node.GetFirstToken().GetLocation()));
                return;
            }

            // A deferred body executes separately, and a nested try may handle the exception.
            if (ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or MemberDeclarationSyntax
                || (ancestor is TryStatementSyntax { Catches.Count: > 0 } nestedTry && nestedTry.Block.Span.Contains(node.Span)))
            {
                return;
            }
        }
    }
}
