// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>
/// Reports modern C# readability opportunities that need only narrow semantic checks after a
/// syntax-first shape match (SST2212-SST2217).
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ModernSyntaxReadabilityAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The numeric C# 7 language-version value.</summary>
    private const LanguageVersion CSharp7 = LanguageVersion.CSharp7;

    /// <summary>The numeric C# 7.1 language-version value, the first with inferred tuple element names.</summary>
    private const LanguageVersion CSharp71 = LanguageVersion.CSharp7_1;

    /// <summary>The first C# version that permits a type-only pattern outside a direct type test.</summary>
    private const LanguageVersion CSharp9 = LanguageVersion.CSharp9;

    /// <summary>The numeric C# 11 language-version value.</summary>
    private const LanguageVersion CSharp11 = LanguageVersion.CSharp11;

    /// <summary>Diagnostic properties for UTF-8 span replacements.</summary>
    private static readonly ImmutableDictionary<string, string?> Utf8SpanProperties =
        ImmutableDictionary<string, string?>.Empty.Add(
            ModernSyntaxReadabilityAnalysis.Utf8TargetKey,
            ModernSyntaxReadabilityAnalysis.Utf8SpanTarget);

    /// <summary>Diagnostic properties for UTF-8 array replacements.</summary>
    private static readonly ImmutableDictionary<string, string?> Utf8ArrayProperties =
        ImmutableDictionary<string, string?>.Empty.Add(
            ModernSyntaxReadabilityAnalysis.Utf8TargetKey,
            ModernSyntaxReadabilityAnalysis.Utf8ArrayTarget);

    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(
        ModernSyntaxRules.UseUtf8StringLiteral,
        ModernSyntaxRules.RemoveUnnecessaryDiscard,
        ModernSyntaxRules.UseDeconstruction,
        ModernSyntaxRules.UseTupleSwap,
        ModernSyntaxRules.UseInferredTupleElementName,
        ModernSyntaxRules.UseHashCodeCombine);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        CompilationStateRegistration.RegisterSyntaxNodeAction(
            context,
            static compilation => new LazyCompilationValue<Utf8LiteralSupport>(compilation, Utf8LiteralSupport.Resolve),
            AnalyzeInvocation,
            SyntaxKind.InvocationExpression);
        context.RegisterSyntaxNodeAction(AnalyzeDeclarationPattern, SyntaxKind.DeclarationPattern);
        CompilationStateRegistration.RegisterSyntaxNodeAction(
            context,
            static compilation => new LazyMetadataType(compilation, ModernSyntaxReadabilityAnalysis.SwapTupleMetadataName),
            AnalyzeLocalDeclaration,
            SyntaxKind.LocalDeclarationStatement);
        context.RegisterSyntaxNodeAction(AnalyzeTupleArgument, SyntaxKind.Argument);
        context.RegisterSyntaxNodeAction(AnalyzeHashReturn, SyntaxKind.ReturnStatement, SyntaxKind.ArrowExpressionClause);
    }

    /// <summary>Reports UTF-8 encoding calls over string literals.</summary>
    /// <param name="context">The syntax node context.</param>
    /// <param name="support">Whether the target project can compile a UTF-8 literal.</param>
    private static void AnalyzeInvocation(in SyntaxNodeAnalysisContext context, LazyCompilationValue<Utf8LiteralSupport> support)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;
        if (!LanguageVersions.IsAtLeast(invocation, CSharp11)
            || invocation.ArgumentList.Arguments.Count != 1
            || invocation.ArgumentList.Arguments[0].Expression is not LiteralExpressionSyntax literal
            || !literal.IsKind(SyntaxKind.StringLiteralExpression)
            || !ModernSyntaxReadabilityAnalysis.IsEncodingUtf8GetBytes(invocation, context.SemanticModel, context.CancellationToken)
            || !ModernSyntaxReadabilityAnalysis.TryGetUtf8Target(invocation, context.SemanticModel, context.CancellationToken, out var target)
            || !support.Get().CanUse(target))
        {
            return;
        }

        ReportUtf8(context, invocation, target);
    }

    /// <summary>Reports discard designations in declaration patterns where the type pattern is enough.</summary>
    /// <param name="context">The syntax node context.</param>
    private static void AnalyzeDeclarationPattern(SyntaxNodeAnalysisContext context)
    {
        var pattern = (DeclarationPatternSyntax)context.Node;
        if (!LanguageVersions.IsAtLeast(pattern, CSharp7)
            || (pattern.Parent is not IsPatternExpressionSyntax && !LanguageVersions.IsAtLeast(pattern, CSharp9))
            || IsVarPatternType(pattern.Type)
            || !IsDiscardDesignation(pattern.Designation)
            || TypeNameIsShadowed(context, pattern.Type))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(ModernSyntaxRules.RemoveUnnecessaryDiscard, pattern.GetLocation()));
    }

    /// <summary>Returns whether something other than a type answers to the pattern's type name here.</summary>
    /// <param name="context">The syntax node context.</param>
    /// <param name="type">The pattern's type syntax.</param>
    /// <returns><see langword="true"/> when dropping the designation would rebind the name.</returns>
    /// <remarks>
    /// A declaration pattern's name is always a type; a constant pattern's is looked up as a value first.
    /// So <c>o is not A _</c> and <c>o is not A</c> are different tests wherever a member is also called
    /// <c>A</c>: with a constant in scope the second compares against that constant, and with a
    /// non-constant member it does not compile at all. Only a bare identifier can be captured this way —
    /// a keyword, a qualified name, or a generic name cannot name a value — so the lookup runs for
    /// nothing else, and only once the pattern already looks reportable.
    /// </remarks>
    private static bool TypeNameIsShadowed(in SyntaxNodeAnalysisContext context, TypeSyntax type)
    {
        if (type is not IdentifierNameSyntax identifier)
        {
            return false;
        }

        var candidates = context.SemanticModel.LookupSymbols(identifier.SpanStart, name: identifier.Identifier.ValueText);
        for (var i = 0; i < candidates.Length; i++)
        {
            if (candidates[i] is not ITypeSymbol)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Reports tuple deconstruction and local-swap opportunities.</summary>
    /// <param name="context">The syntax node context.</param>
    /// <param name="swapTuple">The two-element tuple definition in the project's references.</param>
    private static void AnalyzeLocalDeclaration(in SyntaxNodeAnalysisContext context, LazyMetadataType swapTuple)
    {
        var local = (LocalDeclarationStatementSyntax)context.Node;
        if (!LanguageVersions.IsAtLeast(local, CSharp7))
        {
            return;
        }

        if (ModernSyntaxReadabilityAnalysis.TryGetDeconstructionCandidate(local, context.SemanticModel, context.CancellationToken, out _))
        {
            context.ReportDiagnostic(Diagnostic.Create(ModernSyntaxRules.UseDeconstruction, local.GetLocation()));
            return;
        }

        if (!ModernSyntaxReadabilityAnalysis.TryGetTupleSwapCandidate(local, context.SemanticModel, context.CancellationToken, out _, out _)
            || swapTuple.Get() is not { TypeKind: TypeKind.Struct })
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(ModernSyntaxRules.UseTupleSwap, local.GetLocation()));
    }

    /// <summary>Reports tuple arguments whose explicit name repeats the compiler-inferred name.</summary>
    /// <param name="context">The syntax node context.</param>
    private static void AnalyzeTupleArgument(SyntaxNodeAnalysisContext context)
    {
        var argument = (ArgumentSyntax)context.Node;
        if (!LanguageVersions.IsAtLeast(argument, CSharp71)
            || argument.Parent is not TupleExpressionSyntax
            || !ModernSyntaxReadabilityAnalysis.TryGetInferredTupleElementName(argument, out _))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(ModernSyntaxRules.UseInferredTupleElementName, argument.GetLocation()));
    }

    /// <summary>Reports narrow manual hash-code expressions inside <c>GetHashCode</c>.</summary>
    /// <param name="context">The syntax node context.</param>
    private static void AnalyzeHashReturn(SyntaxNodeAnalysisContext context)
    {
        if (!TryGetReturnedExpression(context.Node, out var expression)
            || !ModernSyntaxReadabilityAnalysis.IsGetHashCodeBody(expression, context.SemanticModel, context.CancellationToken)
            || !ModernSyntaxReadabilityAnalysis.HasSafeHashCodeCombineInputs(expression, context.SemanticModel, context.CancellationToken)
            || !ModernSyntaxReadabilityCapabilities.Create(context.Compilation).HasHashCodeCombine)
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(ModernSyntaxRules.UseHashCodeCombine, expression.GetLocation()));
    }

    /// <summary>Reports a UTF-8 literal diagnostic with the target kind recorded for the code fix.</summary>
    /// <param name="context">The syntax node context.</param>
    /// <param name="expression">The expression to report.</param>
    /// <param name="target">The UTF-8 target kind.</param>
    private static void ReportUtf8(in SyntaxNodeAnalysisContext context, ExpressionSyntax expression, string target)
    {
        var properties = target == ModernSyntaxReadabilityAnalysis.Utf8ArrayTarget ? Utf8ArrayProperties : Utf8SpanProperties;
        context.ReportDiagnostic(Diagnostic.Create(ModernSyntaxRules.UseUtf8StringLiteral, expression.GetLocation(), properties));
    }

    /// <summary>Extracts the expression returned by a return statement or expression-bodied member.</summary>
    /// <param name="node">The candidate node.</param>
    /// <param name="expression">The returned expression.</param>
    /// <returns><see langword="true"/> when an expression was found.</returns>
    private static bool TryGetReturnedExpression(SyntaxNode node, out ExpressionSyntax expression)
    {
        switch (node)
        {
            case ReturnStatementSyntax { Expression: { } returnExpression }:
                {
                    expression = returnExpression;
                    return true;
                }

            case ArrowExpressionClauseSyntax { Expression: { } arrowExpression }:
                {
                    expression = arrowExpression;
                    return true;
                }

            default:
                {
                    expression = null!;
                    return false;
                }
        }
    }

    /// <summary>Returns whether a declaration pattern uses a discard designation.</summary>
    /// <param name="designation">The candidate designation.</param>
    /// <returns><see langword="true"/> when the declaration binds no useful local.</returns>
    private static bool IsDiscardDesignation(VariableDesignationSyntax designation) =>
        designation is DiscardDesignationSyntax
            or SingleVariableDesignationSyntax { Identifier.ValueText: "_" };

    /// <summary>Returns whether a declaration pattern is the broad <c>var _</c> shape.</summary>
    /// <param name="type">The pattern type.</param>
    /// <returns><see langword="true"/> when the pattern is a var pattern.</returns>
    private static bool IsVarPatternType(TypeSyntax type) =>
        type is IdentifierNameSyntax { Identifier.ValueText: "var" };

    /// <summary>Records the span APIs used by UTF-8 literal replacements.</summary>
    /// <param name="HasSpan">Whether the target can represent the literal.</param>
    /// <param name="HasToArray">Whether the target can turn the resulting span into an array.</param>
    private readonly record struct Utf8LiteralSupport(bool HasSpan, bool HasToArray)
    {
        /// <summary>Resolves UTF-8 support from the target project's references.</summary>
        /// <param name="compilation">The target compilation.</param>
        /// <returns>The available UTF-8 literal features.</returns>
        internal static Utf8LiteralSupport Resolve(Compilation compilation)
        {
            if (compilation.GetTypeByMetadataName("System.ReadOnlySpan`1") is not { } span)
            {
                return default;
            }

            var members = span.GetMembers("ToArray");
            for (var i = 0; i < members.Length; i++)
            {
                if (members[i] is IMethodSymbol
                    {
                        IsStatic: false,
                        Arity: 0,
                        Parameters.Length: 0,
                        ReturnType: IArrayTypeSymbol { ElementType: ITypeParameterSymbol },
                    } method && compilation.IsSymbolAccessibleWithin(method, compilation.Assembly))
                {
                    return new(true, true);
                }
            }

            return new(true, false);
        }

        /// <summary>Checks whether the literal and any required copy are supported.</summary>
        /// <param name="target">The replacement result, a span or array.</param>
        /// <returns>Whether the project has the required APIs.</returns>
        internal bool CanUse(string target) =>
            HasSpan && (target != ModernSyntaxReadabilityAnalysis.Utf8ArrayTarget || HasToArray);
    }

    /// <summary>Capability flags resolved for a reportable hash-code candidate.</summary>
    /// <param name="HasHashCodeCombine">Whether <c>System.HashCode.Combine</c> is available.</param>
    private readonly record struct ModernSyntaxReadabilityCapabilities(bool HasHashCodeCombine)
    {
        /// <summary>Resolves modern syntax readability capabilities from the compilation.</summary>
        /// <param name="compilation">The compilation to inspect.</param>
        /// <returns>The capability set.</returns>
        public static ModernSyntaxReadabilityCapabilities Create(Compilation compilation) =>
            new(HasStaticHashCodeCombine(compilation.GetTypeByMetadataName("System.HashCode")));

        /// <summary>Returns whether a <c>System.HashCode</c> type exposes a static <c>Combine</c> method.</summary>
        /// <param name="type">The resolved type.</param>
        /// <returns><see langword="true"/> when a combine helper exists.</returns>
        private static bool HasStaticHashCodeCombine(INamedTypeSymbol? type)
        {
            if (type is null)
            {
                return false;
            }

            var members = type.GetMembers("Combine");
            for (var i = 0; i < members.Length; i++)
            {
                if (members[i] is IMethodSymbol
                    {
                        IsStatic: true,
                        Parameters.Length: >= ModernSyntaxReadabilityAnalysis.HashCodeCombineMinInputs
                            and <= ModernSyntaxReadabilityAnalysis.HashCodeCombineMaxInputs
                    })
                {
                    return true;
                }
            }

            return false;
        }
    }
}
