// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>Format invariant interpolation with string.Create (PSH1228).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Psh1228InvariantInterpolatedStringAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The diagnostic for this rule.</summary>
    private static readonly DiagnosticDescriptor Rule = DescriptorFactory.CreateInfo(
        "PSH1228",
        "Format invariant interpolation with string.Create",
        "Use string.Create with CultureInfo.InvariantCulture for this interpolation",
        "Strings",
        "The string.Create interpolated string handler avoids constructing a FormattableString and its argument array.");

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
            static compilation => new LazyCompilationValue<bool>(compilation, HasInvariantHandler, runOnce: true),
            Analyze,
            SyntaxKind.InvocationExpression);
    }

    /// <summary>Reports direct invariant interpolation when the handler preserves the format.</summary>
    /// <param name="context">The invocation to inspect.</param>
    /// <param name="hasInvariantHandler">The target's formatting API availability.</param>
    private static void Analyze(in SyntaxNodeAnalysisContext context, LazyCompilationValue<bool> hasInvariantHandler)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;
        if (SyntaxNames.GetMemberName(invocation.Expression) != "Invariant"
            || invocation.ArgumentList.Arguments is not [{ Expression: InterpolatedStringExpressionSyntax interpolation }]
            || !LanguageVersions.IsAtLeast(invocation, LanguageVersion.CSharp10)
            || context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol is not IMethodSymbol
            {
                IsStatic: true,
                ContainingType:
                {
                    Name: nameof(FormattableString),
                    ContainingNamespace: { Name: nameof(System), ContainingNamespace.IsGlobalNamespace: true },
                },
            }
            || !hasInvariantHandler.Get()
            || SpanRewriteGuard.IsInsideExpressionTree(invocation, context.SemanticModel, context.CancellationToken)
            || !HasOnlyBuiltInArguments(context.SemanticModel, interpolation, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule, invocation.GetLocation()));
    }

    /// <summary>Checks for the framework's provider-aware string handler and invariant culture.</summary>
    /// <param name="compilation">The analyzed compilation.</param>
    /// <returns>True when the recommended call can be made.</returns>
    private static bool HasInvariantHandler(Compilation compilation)
    {
        if (compilation.GetTypeByMetadataName("System.Globalization.CultureInfo") is not { } culture
            || culture.GetMembers("InvariantCulture") is not [IPropertySymbol { IsStatic: true, DeclaredAccessibility: Accessibility.Public }])
        {
            return false;
        }

        var text = compilation.GetSpecialType(SpecialType.System_String);
        var formatProvider = compilation.GetTypeByMetadataName("System.IFormatProvider");
        var handler = compilation.GetTypeByMetadataName("System.Runtime.CompilerServices.DefaultInterpolatedStringHandler");
        if (formatProvider is null || handler is null)
        {
            return false;
        }

        foreach (var member in text.GetMembers("Create"))
        {
            if (member is IMethodSymbol
                {
                    IsStatic: true,
                    DeclaredAccessibility: Accessibility.Public,
                    Parameters: [var provider, { RefKind: RefKind.Ref } interpolation],
                }
                && SymbolEqualityComparer.Default.Equals(provider.Type, formatProvider)
                && SymbolEqualityComparer.Default.Equals(interpolation.Type, handler))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks for at least one hole and excludes values with custom formatting behavior.</summary>
    /// <param name="model">The semantic model for the interpolation.</param>
    /// <param name="interpolation">The string being formatted.</param>
    /// <param name="cancellationToken">A token that cancels binding.</param>
    /// <returns>True when each argument uses built-in formatting.</returns>
    private static bool HasOnlyBuiltInArguments(
        SemanticModel model,
        InterpolatedStringExpressionSyntax interpolation,
        CancellationToken cancellationToken)
    {
        var hasArgument = false;
        foreach (var content in interpolation.Contents)
        {
            if (content is not InterpolationSyntax argument)
            {
                continue;
            }

            if (!UsesBuiltInFormatting(model.GetTypeInfo(argument.Expression, cancellationToken).Type))
            {
                return false;
            }

            hasArgument = true;
        }

        return hasArgument;
    }

    /// <summary>Identifies types with equivalent composite and handler formatting.</summary>
    /// <param name="type">The formatted argument's type.</param>
    /// <returns>True for the supported primitive and enum types.</returns>
    private static bool UsesBuiltInFormatting(ITypeSymbol? type) =>
        type is { TypeKind: TypeKind.Enum }
        || type?.SpecialType is SpecialType.System_String or SpecialType.System_Char or SpecialType.System_Boolean
            or SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Decimal
        || IsIntegral(type?.SpecialType);

    /// <summary>Identifies the built-in fixed-width integer types.</summary>
    /// <param name="type">The argument's special type.</param>
    /// <returns>True for the signed or unsigned integer types from 8 to 64 bits.</returns>
    private static bool IsIntegral(SpecialType? type) =>
        type is SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16
            or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64;
}
