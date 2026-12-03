// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Pass the available TimeProvider to Task.Delay (SST2804).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2804ForwardTimeProviderToDelayAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The diagnostic for this rule.</summary>
    private static readonly DiagnosticDescriptor Rule = DescriptorFactory.CreateInfo(
        "SST2804",
        "Pass the available TimeProvider to Task.Delay",
        "Pass the method's TimeProvider to Task.Delay",
        "Correctness",
        "The method receives a clock but Task.Delay still waits on real time.");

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

    /// <summary>Reports a time-provider-aware method that schedules a real-time delay.</summary>
    /// <param name="context">The invocation to check.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;
        if (SyntaxNames.GetMemberName(invocation.Expression) != nameof(Task.Delay)
            || invocation.ArgumentList.Arguments is not ([_] or [_, _])
            || context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol is not IMethodSymbol method
            || !IsRealTimeDelay(method)
            || context.SemanticModel.GetEnclosingSymbol(invocation.SpanStart, context.CancellationToken) is not IMethodSymbol enclosingMethod)
        {
            return;
        }

        var provider = FindOneProvider(enclosingMethod.Parameters);
        if (provider is not null && HasProviderOverload(method, provider))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, invocation.GetLocation()));
        }
    }

    /// <summary>Matches the TimeSpan-based Delay overloads that have no time provider.</summary>
    /// <param name="method">The bound method.</param>
    /// <returns>True when the overload schedules a delay using the system clock.</returns>
    private static bool IsRealTimeDelay(IMethodSymbol method) =>
        method.IsStatic
        && TaskNamespaceTypes.IsNamed(method.ContainingType, nameof(Task))
        && method.Parameters is [_] or [_, { Type.Name: nameof(CancellationToken) }]
        && IsSystemType(method.Parameters[0].Type, nameof(TimeSpan));

    /// <summary>Identifies the sole available time provider in the enclosing signature.</summary>
    /// <param name="parameters">The enclosing method or lambda's parameters.</param>
    /// <returns>The provider type, or null when there is no unambiguous candidate.</returns>
    private static ITypeSymbol? FindOneProvider(ImmutableArray<IParameterSymbol> parameters)
    {
        ITypeSymbol? provider = null;
        foreach (var parameter in parameters)
        {
            if (parameter is { RefKind: RefKind.Out } or { NullableAnnotation: NullableAnnotation.Annotated }
                || !IsSystemType(parameter.Type, "TimeProvider"))
            {
                continue;
            }

            if (provider is not null)
            {
                return null;
            }

            provider = parameter.Type;
        }

        return provider;
    }

    /// <summary>Checks that adding the provider preserves the original parameter types.</summary>
    /// <param name="method">The original Delay overload.</param>
    /// <param name="provider">The provider type available at the call site.</param>
    /// <returns>True when the corresponding overload is available.</returns>
    private static bool HasProviderOverload(IMethodSymbol method, ITypeSymbol provider)
    {
        var comparer = SymbolEqualityComparer.Default;
        var original = method.Parameters;
        foreach (var member in method.ContainingType.GetMembers(method.Name))
        {
            if (member is IMethodSymbol { IsStatic: true, DeclaredAccessibility: Accessibility.Public } overload
                && overload.Parameters.Length == original.Length + 1
                && comparer.Equals(overload.Parameters[0].Type, original[0].Type)
                && comparer.Equals(overload.Parameters[1].Type, provider)
                && (original.Length == 1 || comparer.Equals(overload.Parameters[2].Type, original[1].Type)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks a type's name in the root System namespace.</summary>
    /// <param name="type">The type to check.</param>
    /// <param name="name">The required type name.</param>
    /// <returns>True for the specified System type.</returns>
    private static bool IsSystemType(ITypeSymbol type, string name) => type.Name == name
        && type is { ContainingType: null, ContainingNamespace: { Name: nameof(System), ContainingNamespace.IsGlobalNamespace: true } };
}
