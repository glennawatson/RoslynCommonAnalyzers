// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Reports a non-public class that nothing in the compilation derives from and that is not
/// <c>sealed</c> (PSH1411). A call on an unsealed class goes through a virtual dispatch unless the
/// JIT can prove no override exists; <c>sealed</c> states that up front, so its members devirtualize
/// and inline. Configured with <c>performancesharp.PSH1411.include_public</c>.
/// </summary>
/// <remarks>
/// <para>
/// <b>The report is a symbol diagnostic, not a compilation one.</b> Roslyn categorizes every
/// diagnostic reported from a compilation end action as non-local: it cannot be recomputed for a
/// single document, so it never reaches a code fix. The rule therefore reports each class from the
/// symbol action that visits it, and answers "does anything derive from this?" out of an index of the
/// whole compilation that is built once, on first demand.
/// </para>
/// <para>
/// <b>The blocked set is built once, not per type.</b> Asking that question by walking every class for
/// every candidate would be quadratic. Instead the first candidate to ask forces a single pass that
/// records every source type's base type and every type a type parameter is constrained to; every
/// candidate after it is a hash lookup. A compilation with no candidate at all — every class already
/// sealed, static, abstract, a record, or externally visible — never builds the index, so it pays a
/// handful of flag reads per type and nothing else.
/// </para>
/// <para>
/// <b>Sealing has to still compile.</b> Three things stop it. A type another assembly can derive from
/// — so <c>public</c> and <c>protected</c> classes are off by default, and <c>internal</c> ones are
/// skipped outright when the assembly has an <c>[InternalsVisibleTo]</c>, because a friend assembly's
/// subclasses are invisible from here. A type named as a generic constraint, because a sealed class is
/// not a valid constraint (CS0701). And a class declaring a new <c>virtual</c> member (CS0549) or a
/// new <c>protected</c> one (CS0628), neither of which a sealed class may have.
/// </para>
/// <para>
/// Generated code is analyzed but never reported in: a source generator's partial class deriving from
/// an internal type is exactly the derivation that must not be missed.
/// </para>
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Psh1411SealNonDerivedTypeAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The reachability of a <c>private</c> type: only the containing type can see it.</summary>
    private const int PrivateReach = 0;

    /// <summary>The reachability of a <c>private protected</c> type: subclasses inside this assembly.</summary>
    private const int ProtectedAndInternalReach = 1;

    /// <summary>The reachability of an <c>internal</c> type: anything inside this assembly.</summary>
    private const int InternalReach = 2;

    /// <summary>The reachability of a <c>protected</c> type: subclasses in any assembly.</summary>
    private const int ProtectedReach = 3;

    /// <summary>The reachability of a <c>protected internal</c> type: this assembly, plus subclasses anywhere.</summary>
    private const int ProtectedOrInternalReach = 4;

    /// <summary>The reachability of a <c>public</c> type, and of any accessibility the rule does not know: anything, anywhere.</summary>
    private const int PublicReach = 5;

    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(ApiSelectionRules.SealNonDerivedType);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();

        // Generated code is analyzed so a generated subclass still counts as a derivation, but the
        // driver keeps suppressing diagnostics whose location is in generated code.
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze);
        context.RegisterCompilationStartAction(OnCompilationStart);
    }

    /// <summary>Sets up the per-compilation index, then judges every named type against it.</summary>
    /// <param name="context">The compilation start context.</param>
    private static void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        var index = new SealCandidateIndex(context.Compilation);
        context.RegisterSymbolAction(symbolContext => AnalyzeNamedType(symbolContext, index), SymbolKind.NamedType);
    }

    /// <summary>Reports one class when nothing in the compilation derives from or constrains to it.</summary>
    /// <param name="context">The symbol analysis context.</param>
    /// <param name="index">The per-compilation index.</param>
    private static void AnalyzeNamedType(in SymbolAnalysisContext context, SealCandidateIndex index)
    {
        var symbol = (INamedTypeSymbol)context.Symbol;

        // Cheapest first: the shape is a handful of flag reads, the declarations one syntax pass, the
        // accessibility a short walk up the containers, and only a class that survives all three ever
        // forces the whole-compilation index to be built.
        if (!IsSealableShape(symbol)
            || SealRejectingMembers.Read(symbol, context.CancellationToken) is not SealDeclarations.Sealable
            || !IsReportableAccessibility(symbol, context, index)
            || index.IsBlocked(symbol, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(DiagnosticHelper.Create(
            ApiSelectionRules.SealNonDerivedType,
            symbol.Locations[0],
            symbol.Name));
    }

    /// <summary>Returns whether a type is a class that could carry the <c>sealed</c> modifier at all.</summary>
    /// <param name="symbol">The declared type.</param>
    /// <returns><see langword="true"/> when only the derived set stands between it and being sealed.</returns>
    /// <remarks>
    /// A record has its own sealing rule (SST1800). A static class is already sealed and abstract in
    /// metadata, and an abstract class exists to be derived from.
    /// </remarks>
    private static bool IsSealableShape(INamedTypeSymbol symbol) =>
        symbol is
        {
            TypeKind: TypeKind.Class,
            IsSealed: false,
            IsStatic: false,
            IsAbstract: false,
            IsRecord: false,
            IsImplicitlyDeclared: false,
        };

    /// <summary>Returns whether a class is one this compilation can see every possible subclass of.</summary>
    /// <param name="symbol">The declared type.</param>
    /// <param name="context">The symbol analysis context.</param>
    /// <param name="index">The per-compilation index.</param>
    /// <returns><see langword="true"/> when sealing it cannot break an assembly this build cannot see.</returns>
    private static bool IsReportableAccessibility(INamedTypeSymbol symbol, in SymbolAnalysisContext context, SealCandidateIndex index)
    {
        // A file-local type is invisible outside its own file, whatever its declared accessibility says
        // and whatever friend assemblies exist.
        if (symbol.IsFileLocal)
        {
            return true;
        }

        switch (GetEffectiveAccessibility(symbol))
        {
            case Accessibility.Private:
            {
                return true;
            }

            case Accessibility.Internal or Accessibility.ProtectedAndInternal:
            {
                return !index.AssemblyExposesInternals();
            }

            default:
            {
                return index.GetOptions(symbol, context).IncludePublic;
            }
        }
    }

    /// <summary>Gets the accessibility a type really has, once its containers are taken into account.</summary>
    /// <param name="symbol">The declared type.</param>
    /// <returns>The most restrictive accessibility on the path from the type to the namespace.</returns>
    /// <remarks>
    /// A <c>public</c> class nested in an <c>internal</c> one is not reachable from outside the
    /// assembly, so it is an internal type for this rule's purposes.
    /// </remarks>
    private static Accessibility GetEffectiveAccessibility(INamedTypeSymbol symbol)
    {
        var effective = Accessibility.Public;
        for (INamedTypeSymbol? current = symbol; current is not null; current = current.ContainingType)
        {
            var declared = current.DeclaredAccessibility;
            if (Rank(declared) < Rank(effective))
            {
                effective = declared;
            }
        }

        return effective;
    }

    /// <summary>Orders accessibilities from least to most reachable.</summary>
    /// <param name="accessibility">The declared accessibility.</param>
    /// <returns>The rank, where a lower number is less reachable.</returns>
    /// <remarks>
    /// An accessibility the rule does not know is ranked as the most reachable, so it lands in the
    /// opt-in bucket rather than being mistaken for something private.
    /// </remarks>
    private static int Rank(Accessibility accessibility) => accessibility switch
    {
        Accessibility.Private => PrivateReach,
        Accessibility.ProtectedAndInternal => ProtectedAndInternalReach,
        Accessibility.Internal => InternalReach,
        Accessibility.Protected => ProtectedReach,
        Accessibility.ProtectedOrInternal => ProtectedOrInternalReach,
        _ => PublicReach,
    };

    /// <summary>The per-compilation state the symbol action judges each class against.</summary>
    /// <param name="compilation">The compilation being analyzed.</param>
    private sealed class SealCandidateIndex(Compilation compilation)
    {
        /// <summary>The simple name of the attribute that lets another assembly see internal types.</summary>
        private const string InternalsVisibleToAttributeName = "InternalsVisibleToAttribute";

        /// <summary>The compilation being analyzed.</summary>
        private readonly Compilation _compilation = compilation;

        /// <summary>The classes the compilation derives from or constrains to, built on first demand.</summary>
        private readonly SealBlockedTypeIndex _blocked = new(compilation);

        /// <summary>The per-tree settings cache, created when the first candidate class needs its settings.</summary>
        private ConcurrentDictionary<SyntaxTree, SealNonDerivedTypeOptions>? _optionsByTree;

        /// <summary>The cached friend-assembly check, or null until an internal candidate needs it.</summary>
        private bool[]? _assemblyExposesInternals;

        /// <summary>Returns whether the assembly exposes its internals, resolving on first demand.</summary>
        /// <returns>True when a friend assembly can see internal types.</returns>
        public bool AssemblyExposesInternals()
        {
            var resolved = _assemblyExposesInternals ??= [HasInternalsVisibleTo(_compilation.Assembly)];
            return resolved[0];
        }

        /// <summary>Returns whether something derives from, or constrains to, a class.</summary>
        /// <param name="type">The class definition.</param>
        /// <param name="cancellationToken">A token that cancels the build.</param>
        /// <returns><see langword="true"/> when the class may not be sealed.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsBlocked(INamedTypeSymbol type, CancellationToken cancellationToken) =>
            _blocked.IsBlocked(type, cancellationToken);

        /// <summary>Reads the settings for a class's tree, parsing each tree's options at most once.</summary>
        /// <param name="symbol">The declared type.</param>
        /// <param name="context">The symbol analysis context.</param>
        /// <returns>The resolved settings.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SealNonDerivedTypeOptions GetOptions(INamedTypeSymbol symbol, in SymbolAnalysisContext context) =>
            // Symbol actions only run for types declared in source, whose first location is in a syntax tree.
            TreeOptionsCache.GetOrRead(Volatile.Read(ref _optionsByTree) ?? CreateOptionsCache(), symbol.Locations[0].SourceTree!, context.Options, SealNonDerivedTypeOptions.Read);

        /// <summary>Returns whether the assembly lets another assembly see its internal types.</summary>
        /// <param name="assembly">The compilation's assembly.</param>
        /// <returns><see langword="true"/> when an <c>[InternalsVisibleTo]</c> is present.</returns>
        /// <remarks>
        /// Matched by name rather than by resolving the attribute type, so a compilation without the
        /// attribute pays nothing to find that out. A friend assembly may derive from an internal class,
        /// and that subclass is not in this compilation, so no internal class can be judged underived once
        /// one of these exists.
        /// </remarks>
        private static bool HasInternalsVisibleTo(IAssemblySymbol assembly)
        {
            var attributes = assembly.GetAttributes();
            for (var i = 0; i < attributes.Length; i++)
            {
                if (attributes[i].AttributeClass is { Name: InternalsVisibleToAttributeName })
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Creates the per-tree settings cache, keeping the first one published by a racing callback.</summary>
        /// <returns>The published cache.</returns>
        [MethodImpl(MethodImplOptions.NoInlining)]
        private ConcurrentDictionary<SyntaxTree, SealNonDerivedTypeOptions> CreateOptionsCache()
        {
            var created = new ConcurrentDictionary<SyntaxTree, SealNonDerivedTypeOptions>(concurrencyLevel: 4, capacity: 31);
            return Interlocked.CompareExchange(ref _optionsByTree, created, null) ?? created;
        }
    }
}
