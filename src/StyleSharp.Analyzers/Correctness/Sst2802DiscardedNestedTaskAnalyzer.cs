// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Observe both tasks from an asynchronous StartNew call (SST2802).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2802DiscardedNestedTaskAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The diagnostic for this rule.</summary>
    private static readonly DiagnosticDescriptor Rule = DescriptorFactory.Create(
        "SST2802",
        "Observe both tasks from an asynchronous StartNew call",
        "This await discards the inner task returned by StartNew",
        "Correctness",
        "Awaiting TaskFactory.StartNew once can leave the asynchronous operation and its exceptions unobserved.");

    /// <summary>The descriptors the analyzer can report.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(Rule);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.AwaitExpression);
    }

    /// <summary>Reports a standalone await that keeps only the outer task.</summary>
    /// <param name="context">The await expression to check.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var awaitExpression = (AwaitExpressionSyntax)context.Node;
        if (awaitExpression.Parent is not ExpressionStatementSyntax
            || ExpressionShapes.WalkDownParentheses(awaitExpression.Expression) is not InvocationExpressionSyntax invocation
            || SyntaxNames.GetMemberName(invocation.Expression) != "StartNew"
            || context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol is not IMethodSymbol
            {
                ReturnType: INamedTypeSymbol { TypeArguments: [INamedTypeSymbol inner] } outer,
            } method
            || !TaskNamespaceTypes.IsNamed(method.ContainingType, nameof(TaskFactory))
            || !TaskNamespaceTypes.IsNamed(outer, nameof(Task))
            || !TaskNamespaceTypes.IsNamed(inner, nameof(Task)))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule, invocation.GetLocation()));
    }
}
