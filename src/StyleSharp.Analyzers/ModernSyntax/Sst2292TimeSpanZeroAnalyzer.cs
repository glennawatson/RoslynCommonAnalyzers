// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Operations;

namespace StyleSharp.Analyzers;

/// <summary>Use TimeSpan.Zero for a zero duration (SST2292).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2292TimeSpanZeroAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The diagnostic for this rule.</summary>
    private static readonly DiagnosticDescriptor Rule = DescriptorFactory.CreateInfo(
        "SST2292",
        "Use TimeSpan.Zero for a zero duration",
        "Use TimeSpan.Zero for a zero duration",
        "ModernSyntax",
        "A TimeSpan factory with a single zero argument produces the same duration regardless of the unit.");

    /// <summary>The descriptors the analyzer can report.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(Rule);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.InvocationExpression);
    }

    /// <summary>Reports unit-based factories that return a zero duration.</summary>
    /// <param name="context">The invocation to analyze.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;
        if (invocation.ArgumentList.Arguments.Count != 1
            || !IsUnitFactory(invocation.Expression)
            || context.SemanticModel.GetOperation(invocation, context.CancellationToken) is not IInvocationOperation
            {
                Arguments: [{ Value.ConstantValue: { HasValue: true, Value: 0 or 0L or 0D } }],
                TargetMethod:
                {
                    IsStatic: true,
                    Parameters.Length: 1,
                    ContainingType:
                    {
                        Name: nameof(TimeSpan),
                        ContainingNamespace: { Name: nameof(System), ContainingNamespace.IsGlobalNamespace: true },
                    } timeSpan,
                },
            }
            || timeSpan.GetMembers("Zero") is not [IFieldSymbol { IsStatic: true, DeclaredAccessibility: Accessibility.Public }])
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule, invocation.GetLocation()));
    }

    /// <summary>Matches the written names of TimeSpan factories that take a duration in a single unit.</summary>
    /// <param name="expression">The invoked expression.</param>
    /// <returns>True when the name identifies a candidate call.</returns>
    private static bool IsUnitFactory(ExpressionSyntax expression) =>
        SyntaxNames.GetMemberName(expression) is "FromDays" or "FromHours" or "FromMinutes" or "FromSeconds" or "FromMilliseconds" or "FromMicroseconds" or "FromTicks";
}
