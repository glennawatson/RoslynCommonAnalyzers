// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Operations;

namespace StyleSharp.Analyzers;

/// <summary>Use TimeSpan.Zero for a zero duration (SST2292).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2292TimeSpanZeroAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptors the analyzer can report.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(ModernSyntaxRules.UseTimeSpanZero);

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
            || context.SemanticModel.GetOperation(invocation, context.CancellationToken) is not IInvocationOperation operation
            || operation.Arguments is not [var argument]
            || !IsZeroConstant(argument.Value.ConstantValue)
            || operation.TargetMethod is not { IsStatic: true, ContainingType: { Name: nameof(TimeSpan) } timeSpan }
            || !NamespaceChain.IsTopLevel(timeSpan.ContainingNamespace, nameof(System))
            || !HasPublicStaticZeroField(timeSpan))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(ModernSyntaxRules.UseTimeSpanZero, invocation.GetLocation()));
    }

    /// <summary>Returns whether a compile-time constant has a zero numeric value.</summary>
    /// <param name="constant">The argument's constant value.</param>
    /// <returns><see langword="true"/> for an integer or floating-point zero.</returns>
    private static bool IsZeroConstant(Optional<object?> constant) =>
        constant.HasValue && constant.Value is 0 or 0L or 0D;

    /// <summary>Returns whether the resolved <c>TimeSpan</c> type exposes a public static <c>Zero</c> field.</summary>
    /// <param name="timeSpan">The resolved <c>System.TimeSpan</c> type.</param>
    /// <returns><see langword="true"/> when <c>TimeSpan.Zero</c> is available.</returns>
    private static bool HasPublicStaticZeroField(INamedTypeSymbol timeSpan) =>
        timeSpan.GetMembers("Zero") is [IFieldSymbol { IsStatic: true, DeclaredAccessibility: Accessibility.Public }];

    /// <summary>Matches the written names of TimeSpan factories that take a duration in a single unit.</summary>
    /// <param name="expression">The invoked expression.</param>
    /// <returns>True when the name identifies a candidate call.</returns>
    private static bool IsUnitFactory(ExpressionSyntax expression)
    {
        // Keep each arm group below 7 entries so the compiler emits direct equality checks without hash buckets.
        var name = SyntaxNames.GetMemberName(expression);
        return name is "FromDays" or "FromHours" or "FromMinutes" or "FromSeconds"
            || name is "FromMilliseconds" or "FromMicroseconds" or "FromTicks";
    }
}
