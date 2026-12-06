// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Reports a large readonly struct passed by value where an <c>in</c> reference would copy less
/// (PSH1007). The size threshold defaults to 32 estimated bytes and is configured with
/// <c>performancesharp.PSH1007.in_parameter_minimum_size</c>.
/// </summary>
/// <remarks>
/// <para>
/// The rule is deliberately hard to trigger, because most "pass this by <c>in</c>" advice is wrong. A
/// struct of 16 bytes or less rides in registers, so an <c>in</c> makes the caller spill it to the stack
/// and pass a pointer instead — strictly worse. Calling a non-readonly member on a struct passed by
/// readonly reference can make a defensive copy (PSH1003). The SIMD types are excluded outright:
/// the entire BCL vector surface, up to the 64-byte <c>Matrix4x4</c>, passes them by value.
/// </para>
/// <para>
/// The signature must also be one the author can actually change to <c>in</c> without breaking the build.
/// An override or interface implementation must match its base, an iterator and an async method cannot
/// take <c>in</c> at all, a captured parameter cannot become a reference, and neither can one the body
/// assigns. Each of those is a compiler error, so reporting them would be advice that does not compile.
/// </para>
/// <para>
/// Ordered so the clean path stays syntactic. A parameter that already has a modifier, or whose type is
/// spelled with a built-in keyword, is rejected on syntax alone — which is nearly every parameter in a
/// codebase. Only a parameter that survives that is bound, and only one whose type is a large readonly
/// struct pays for the size estimate and the body walk.
/// </para>
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Psh1007PassLargeReadonlyStructByInAnalyzer : DiagnosticAnalyzer
{
    /// <summary>How the struct's name is written into the message.</summary>
    /// <remarks>
    /// Deliberately not <c>ToMinimalDisplayString</c>. Minimal qualification has to ask the semantic model
    /// what names are in scope at the parameter's position, and an EventPipe trace put that one call at half
    /// of this analyzer's total CPU on a violating corpus. The name and its type arguments are all the
    /// message needs, and this format produces them without binding anything.
    /// </remarks>
    private static readonly SymbolDisplayFormat TypeNameFormat = new(
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
        miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes);

    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(AllocationRules.PassLargeReadonlyStructByIn);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(OnCompilationStart);
    }

    /// <summary>Defers the per-compilation caches until a candidate parameter needs them.</summary>
    /// <param name="context">The compilation start context.</param>
    /// <remarks>
    /// Whether a method is ever converted to a delegate is a whole-compilation fact — the conversion can
    /// sit in any file. Answering it from a compilation-end action would make the diagnostic non-local,
    /// and Roslyn refuses a code fix for one of those, so the question is asked on demand instead and only
    /// by a parameter that has already cleared every cheaper gate.
    /// </remarks>
    private static void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        // Publish one cache owner so concurrent candidates share the mutable caches and delegate scan.
        var caches = new LazyCompilationValue<ParameterCaches>(context.Compilation, static current => new ParameterCaches(current), runOnce: true);

        context.RegisterSyntaxNodeAction(
            nodeContext => AnalyzeParameter(nodeContext, caches),
            SyntaxKind.Parameter);
    }

    /// <summary>Reports one by-value parameter that would copy less as an <c>in</c> reference.</summary>
    /// <param name="context">The syntax node context.</param>
    /// <param name="caches">The deferred per-compilation caches.</param>
    private static void AnalyzeParameter(
        in SyntaxNodeAnalysisContext context,
        LazyCompilationValue<ParameterCaches> caches)
    {
        var parameter = (ParameterSyntax)context.Node;

        // 'in', 'ref', 'out', 'params', 'this' and 'scoped' all mean this is not a plain by-value
        // parameter. A built-in type keyword names something that is never a large struct.
        if (parameter.Modifiers.Count > 0 || parameter.Type is null or PredefinedTypeSyntax)
        {
            return;
        }

        if (GetChangeableContainer(parameter) is not { } container)
        {
            return;
        }

        if (context.SemanticModel.GetDeclaredSymbol(parameter, context.CancellationToken) is not { Type: INamedTypeSymbol type } symbol
            || !IsLargeReadonlyStruct(type))
        {
            return;
        }

        var resolved = caches.Get();
        var size = GetReportableSize(context, container, symbol, type, resolved);
        if (size == StructSizeEstimator.Unknown
            || resolved.DelegateTargets.Contains(symbol.ContainingSymbol.OriginalDefinition, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(DiagnosticHelper.Create(
            AllocationRules.PassLargeReadonlyStructByIn,
            parameter.Identifier.GetLocation(),
            parameter.Identifier.ValueText,
            type.ToDisplayString(TypeNameFormat),
            size.ToString(CultureInfo.InvariantCulture)));
    }

    /// <summary>Gets the size to report, or <see cref="StructSizeEstimator.Unknown"/> when nothing should be.</summary>
    /// <param name="context">The syntax node context.</param>
    /// <param name="container">The containing declaration.</param>
    /// <param name="symbol">The parameter symbol.</param>
    /// <param name="type">The parameter's struct type.</param>
    /// <param name="caches">The per-compilation caches.</param>
    /// <returns>The estimated size, or <see cref="StructSizeEstimator.Unknown"/>.</returns>
    /// <remarks>
    /// The gates run cheapest first: an excluded type costs a name compare, the size a cached estimate, and
    /// only a parameter that clears both pays for the interface walk and the body scan.
    /// </remarks>
    private static int GetReportableSize(
        in SyntaxNodeAnalysisContext context,
        SyntaxNode container,
        IParameterSymbol symbol,
        INamedTypeSymbol type,
        ParameterCaches caches)
    {
        var options = TreeOptionsCache.GetOrRead(caches.OptionsByTree, context, InParameterOptions.Read);
        if (InParameterOptions.IsExcluded(type, options.ExcludedTypes))
        {
            return StructSizeEstimator.Unknown;
        }

        var size = StructSizeEstimator.Estimate(type, caches.SizeByType);
        if (size == StructSizeEstimator.Unknown || size < options.MinimumSize)
        {
            return StructSizeEstimator.Unknown;
        }

        if (!options.IncludePublicApi && SymbolVisibility.IsExternallyVisible(symbol.ContainingSymbol))
        {
            return StructSizeEstimator.Unknown;
        }

        return IsSignatureChangeable(symbol, caches) && CanBodyTakeReadonlyReference(container, symbol, context)
            ? size
            : StructSizeEstimator.Unknown;
    }

    /// <summary>Gets the declaration whose parameter list could be changed, if there is one.</summary>
    /// <param name="parameter">The parameter.</param>
    /// <returns>The containing declaration, or <see langword="null"/> when it may not be changed.</returns>
    /// <remarks>
    /// A lambda and an anonymous method take their shape from the delegate they are assigned to, and a
    /// delegate declaration's own shape is its identity. A primary constructor's parameter cannot be
    /// <c>in</c> and still be read from an instance member (CS9109), which is the whole point of one.
    /// Operators are left alone because changing them is a binary break for no measurable gain, and an
    /// indexer's parameters stay by value because they belong to its property signature.
    /// </remarks>
    private static SyntaxNode? GetChangeableContainer(ParameterSyntax parameter)
    {
        // A parameter always sits in a parameter list (or is a simple lambda's lone parameter), so both parents exist.
        var container = parameter.Parent!.Parent;
        return container switch
        {
            MethodDeclarationSyntax or ConstructorDeclarationSyntax or LocalFunctionStatementSyntax
                when !IsFixedShape(container) => container,
            _ => null,
        };
    }

    /// <summary>Returns whether a declaration's shape is dictated by something other than itself.</summary>
    /// <param name="container">The containing declaration.</param>
    /// <returns><see langword="true"/> when the parameter list may not be changed.</returns>
    /// <remarks>
    /// <c>async</c> cannot take <c>in</c> (CS1988). An <c>override</c> or an interface implementation must
    /// keep its base signature. A <c>virtual</c> or <c>abstract</c> member is a contract any assembly may
    /// derive from. A <c>partial</c> member must match its other half, and an <c>extern</c> one matches a
    /// native API. An interface's members are all implicitly virtual, so the whole interface is left alone.
    /// </remarks>
    private static bool IsFixedShape(SyntaxNode container)
    {
        var modifiers = GetModifiers(container);
        for (var i = 0; i < modifiers.Count; i++)
        {
            if (modifiers[i].Kind() is SyntaxKind.AsyncKeyword
                or SyntaxKind.OverrideKeyword
                or SyntaxKind.VirtualKeyword
                or SyntaxKind.AbstractKeyword
                or SyntaxKind.PartialKeyword
                or SyntaxKind.ExternKeyword)
            {
                return true;
            }
        }

        return HasExplicitInterfaceSpecifier(container) || container.Parent is InterfaceDeclarationSyntax;
    }

    /// <summary>Gets a declaration's modifiers.</summary>
    /// <param name="container">The containing declaration.</param>
    /// <returns>The modifier list.</returns>
    /// <remarks>GetChangeableContainer only yields members and local functions.</remarks>
    private static SyntaxTokenList GetModifiers(SyntaxNode container) =>
        container is LocalFunctionStatementSyntax local ? local.Modifiers : ((MemberDeclarationSyntax)container).Modifiers;

    /// <summary>Returns whether a declaration explicitly implements an interface member.</summary>
    /// <param name="container">The containing declaration.</param>
    /// <returns><see langword="true"/> when an interface dictates the signature.</returns>
    private static bool HasExplicitInterfaceSpecifier(SyntaxNode container) =>
        container is MethodDeclarationSyntax { ExplicitInterfaceSpecifier: not null };

    /// <summary>Returns whether the type is a readonly struct that could benefit from an <c>in</c>.</summary>
    /// <param name="type">The parameter's type.</param>
    /// <returns><see langword="true"/> when the type is a candidate on its shape alone.</returns>
    /// <remarks>
    /// A ref struct is stack-only and is itself already a reference to somewhere else; wrapping it in
    /// another reference costs an indirection and can break a caller's ref-safety. Non-readonly member
    /// calls can make defensive copies (PSH1003), so the rule only suggests <c>in</c> for readonly structs.
    /// </remarks>
    private static bool IsLargeReadonlyStruct(INamedTypeSymbol type) =>
        type is { TypeKind: TypeKind.Struct, SpecialType: SpecialType.None, IsReadOnly: true, IsRefLikeType: false };

    /// <summary>Returns whether the declaring member's signature is free of an inherited contract.</summary>
    /// <param name="parameter">The parameter symbol.</param>
    /// <param name="caches">The per-compilation caches.</param>
    /// <returns><see langword="true"/> when nothing outside the member fixes its shape.</returns>
    /// <remarks>
    /// An attribute's constructor is excluded because every use of the attribute would stop compiling
    /// (CS8358), which the constructor's own declaration gives no hint of.
    /// </remarks>
    private static bool IsSignatureChangeable(IParameterSymbol parameter, ParameterCaches caches)
    {
        // GetChangeableContainer admits only methods, constructors and local functions, all of them method symbols.
        var method = (IMethodSymbol)parameter.ContainingSymbol;
        return !TypeRelations.IsSignatureBoundByContract(method) && !HasUnmanagedCallersOnlyAttribute(method, caches);
    }

    /// <summary>Returns whether a method is a native callback whose signature the runtime fixes.</summary>
    /// <param name="method">The declaring method.</param>
    /// <param name="caches">The per-compilation caches.</param>
    /// <returns><see langword="true"/> when the method carries <c>[UnmanagedCallersOnly]</c>.</returns>
    private static bool HasUnmanagedCallersOnlyAttribute(IMethodSymbol method, ParameterCaches caches)
    {
        var attributes = method.GetAttributes();
        if (attributes.IsEmpty)
        {
            return false;
        }

        return caches.GetUnmanagedCallersOnlyAttribute() is { } marker && SymbolFacts.HasAttribute(attributes, marker);
    }

    /// <summary>Returns whether the member's body would still compile with an <c>in</c> parameter.</summary>
    /// <param name="container">The containing declaration.</param>
    /// <param name="parameter">The parameter symbol.</param>
    /// <param name="context">The syntax node context.</param>
    /// <returns><see langword="true"/> when the body neither captures nor writes the parameter.</returns>
    private static bool CanBodyTakeReadonlyReference(SyntaxNode container, IParameterSymbol parameter, in SyntaxNodeAnalysisContext context)
    {
        var body = GetBody(container);
        return InParameterBodyScan.CanBecomeReadonlyReference(body, parameter, context.SemanticModel, context.CancellationToken);
    }

    /// <summary>Gets the node holding a declaration's executable body.</summary>
    /// <param name="container">The containing declaration.</param>
    /// <returns>The body, or <see langword="null"/> when the declaration has none.</returns>
    /// <remarks>GetChangeableContainer only yields methods, constructors and local functions.</remarks>
    private static SyntaxNode? GetBody(SyntaxNode container) => container switch
    {
        MethodDeclarationSyntax method => (SyntaxNode?)method.Body ?? method.ExpressionBody,
        ConstructorDeclarationSyntax constructor => (SyntaxNode?)constructor.Body ?? constructor.ExpressionBody,
        _ => (SyntaxNode?)((LocalFunctionStatementSyntax)container).Body ?? ((LocalFunctionStatementSyntax)container).ExpressionBody,
    };

    /// <summary>Owns the caches allocated only after a parameter is bound to a candidate struct.</summary>
    /// <param name="compilation">The compilation whose parameters are analyzed.</param>
    private sealed class ParameterCaches(Compilation compilation)
    {
        /// <summary>The initial entry capacity of the per-compilation dictionaries.</summary>
        private const int InitialCacheCapacity = 31;

        /// <summary>The number of independent writers supported by the small per-compilation caches.</summary>
        private const int CacheConcurrencyLevel = 4;

        /// <summary>The cached native-callback marker, including a missing-type result.</summary>
        private INamedTypeSymbol?[]? _unmanagedCallersOnly;

        /// <summary>Gets the per-tree settings cache.</summary>
        public ConcurrentDictionary<SyntaxTree, InParameterOptions> OptionsByTree { get; } = new(CacheConcurrencyLevel, InitialCacheCapacity);

        /// <summary>Gets the per-compilation struct-size cache.</summary>
        public ConcurrentDictionary<ITypeSymbol, int> SizeByType { get; } = new(CacheConcurrencyLevel, InitialCacheCapacity, SymbolEqualityComparer.Default);

        /// <summary>Gets the methods the compilation converts to delegates.</summary>
        public MethodGroupTargets DelegateTargets { get; } = new(compilation);

        /// <summary>Gets the native-callback marker, resolving it on first demand.</summary>
        /// <returns>The marker definition, or null when unavailable.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public INamedTypeSymbol? GetUnmanagedCallersOnlyAttribute() =>
            (_unmanagedCallersOnly ??= [compilation.GetTypeByMetadataName("System.Runtime.InteropServices.UnmanagedCallersOnlyAttribute")])[0];
    }
}
