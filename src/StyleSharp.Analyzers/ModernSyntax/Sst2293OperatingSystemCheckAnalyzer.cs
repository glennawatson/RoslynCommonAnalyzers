// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Use the direct operating-system check (SST2293).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2293OperatingSystemCheckAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The diagnostic for this rule.</summary>
    private static readonly DiagnosticDescriptor Rule = DescriptorFactory.CreateInfo(
        "SST2293",
        "Use the direct operating-system check",
        "Use OperatingSystem.{0}() for this platform check",
        "ModernSyntax",
        "OperatingSystem exposes named checks for Windows, Linux, macOS, and FreeBSD.");

    /// <summary>The descriptors the analyzer can report.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(Rule);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        CompilationStateRegistration.RegisterSyntaxNodeAction(
            context,
            static compilation => new LazyCompilationValue<INamedTypeSymbol?>(
                compilation,
                static current => current.GetTypeByMetadataName("System.OperatingSystem"),
                runOnce: true),
            Analyze,
            SyntaxKind.InvocationExpression);
    }

    /// <summary>Reports a named platform check with a corresponding framework method.</summary>
    /// <param name="context">The invocation to analyze.</param>
    /// <param name="operatingSystem">The framework type resolved on first use.</param>
    private static void Analyze(in SyntaxNodeAnalysisContext context, LazyCompilationValue<INamedTypeSymbol?> operatingSystem)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;
        if (SyntaxNames.GetMemberName(invocation.Expression) != "IsOSPlatform"
            || invocation.ArgumentList.Arguments is not [{ Expression: MemberAccessExpressionSyntax platform }]
            || Replacement(platform.Name.Identifier.ValueText) is not { } replacement
            || !IsFrameworkCheck(context, invocation, platform)
            || operatingSystem.Get() is not { } platformType)
        {
            return;
        }

        foreach (var member in platformType.GetMembers(replacement))
        {
            if (member is not IMethodSymbol { IsStatic: true, DeclaredAccessibility: Accessibility.Public, Parameters.Length: 0, ReturnType.SpecialType: SpecialType.System_Boolean })
            {
                continue;
            }

            context.ReportDiagnostic(Diagnostic.Create(Rule, invocation.GetLocation(), replacement));
            return;
        }
    }

    /// <summary>Checks that the call and its platform constant bind to the framework.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="invocation">The platform check.</param>
    /// <param name="platform">The written platform argument.</param>
    /// <returns>True when both symbols are the framework members.</returns>
    private static bool IsFrameworkCheck(in SyntaxNodeAnalysisContext context, InvocationExpressionSyntax invocation, MemberAccessExpressionSyntax platform) =>
        context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol is IMethodSymbol { IsStatic: true } method
        && IsInteropType(method.ContainingType, "RuntimeInformation")
        && context.SemanticModel.GetSymbolInfo(platform, context.CancellationToken).Symbol is IPropertySymbol { IsStatic: true } property
        && IsInteropType(property.ContainingType, "OSPlatform");

    /// <summary>Maps the supported, named OSPlatform properties to the matching checks.</summary>
    /// <param name="platform">The framework platform property name.</param>
    /// <returns>The replacement method name, or null when there is no direct check.</returns>
    private static string? Replacement(string platform) => platform switch
    {
        "Windows" => "IsWindows",
        "Linux" => "IsLinux",
        "OSX" => "IsMacOS",
        "FreeBSD" => "IsFreeBSD",
        _ => null,
    };

    /// <summary>Identifies a named type from the runtime interop namespace.</summary>
    /// <param name="type">The containing type of the bound call or property.</param>
    /// <param name="name">The framework type's name.</param>
    /// <returns>True for the specified framework interop type.</returns>
    private static bool IsInteropType(ITypeSymbol type, string name) => type.Name == name
        && type is
        {
            ContainingType: null,
            ContainingNamespace:
            {
                Name: "InteropServices",
                ContainingNamespace: { Name: "Runtime", ContainingNamespace: { Name: nameof(System), ContainingNamespace.IsGlobalNamespace: true } },
            },
        };
}
