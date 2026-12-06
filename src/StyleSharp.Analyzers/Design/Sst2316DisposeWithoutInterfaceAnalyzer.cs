// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers;

/// <summary>
/// Reports a type that declares a public <c>Dispose()</c> or <c>DisposeAsync()</c> but does not
/// implement the matching interface (SST2316). Cleanup that only exists as a method, with no
/// <c>IDisposable</c>/<c>IAsyncDisposable</c> to reach it, is never run by the owners that dispose
/// through the interface — DI containers, service scopes, composite disposers — so the resource is held
/// for the life of the process.
/// </summary>
/// <remarks>
/// <para>
/// The exemptions are the rule. A <c>ref struct</c> is never reported: its <c>using</c> binds to a
/// pattern <c>Dispose()</c> by duck-typing, and it may not have been allowed an interface at all. A
/// duck-typed enumerator, with <c>MoveNext()</c> and <c>Current</c>, is disposed by <c>foreach</c>
/// through the pattern. An explicit interface implementation, and a <c>Dispose()</c> inherited from a
/// base that already implements <c>IDisposable</c>, both leave the type implementing the interface, so
/// they never match.
/// </para>
/// <para>
/// The prepass is a name lookup: a type that declares no member named <c>Dispose</c> or
/// <c>DisposeAsync</c> — almost every type — exits before anything else runs. The async half is silent
/// where the framework has no <c>IAsyncDisposable</c>.
/// </para>
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2316DisposeWithoutInterfaceAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The diagnostic property key naming the interface a code fix should add.</summary>
    internal const string InterfaceKey = "Interface";

    /// <summary>The synchronous disposal method name.</summary>
    private const string DisposeName = "Dispose";

    /// <summary>The asynchronous disposal method name.</summary>
    private const string DisposeAsyncName = "DisposeAsync";

    /// <summary>The asynchronous disposal interface name.</summary>
    private const string AsyncDisposableName = "IAsyncDisposable";

    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(DesignRules.DisposeWithoutInterface);

    /// <summary>The properties telling the code fix to add <c>IDisposable</c>, built once.</summary>
    private static readonly ImmutableDictionary<string, string?> SyncFixProperties =
        ImmutableDictionary<string, string?>.Empty.Add(InterfaceKey, nameof(IDisposable));

    /// <summary>The properties telling the code fix to add <c>IAsyncDisposable</c>, built once.</summary>
    private static readonly ImmutableDictionary<string, string?> AsyncFixProperties =
        ImmutableDictionary<string, string?>.Empty.Add(InterfaceKey, AsyncDisposableName);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterSymbolAction(static symbolContext => Analyze(symbolContext), SymbolKind.NamedType);
    }

    /// <summary>Analyzes one named type for an orphaned disposal method.</summary>
    /// <param name="context">The symbol analysis context.</param>
    private static void Analyze(in SymbolAnalysisContext context)
    {
        var type = (INamedTypeSymbol)context.Symbol;

        // A ref struct disposes by pattern, and only a class or struct can own the mistake this reports.
        if (type.IsRefLikeType || type.TypeKind is not (TypeKind.Class or TypeKind.Struct))
        {
            return;
        }

        var disposeMembers = type.GetMembers(DisposeName);
        var disposeAsyncMembers = type.GetMembers(DisposeAsyncName);
        if (disposeMembers.IsEmpty && disposeAsyncMembers.IsEmpty)
        {
            return;
        }

        ReportOrphan(context, type, disposeMembers, disposeAsyncMembers);
    }

    /// <summary>Reports the orphaned disposal method, preferring the synchronous one.</summary>
    /// <param name="context">The symbol analysis context.</param>
    /// <param name="type">The type being analyzed.</param>
    /// <param name="disposeMembers">The members named <c>Dispose</c>.</param>
    /// <param name="disposeAsyncMembers">The members named <c>DisposeAsync</c>.</param>
    private static void ReportOrphan(
        in SymbolAnalysisContext context,
        INamedTypeSymbol type,
        ImmutableArray<ISymbol> disposeMembers,
        ImmutableArray<ISymbol> disposeAsyncMembers)
    {
        var dispose = FindSyncDisposeMethod(disposeMembers);
        var disposeAsync = FindAsyncDisposeMethod(disposeAsyncMembers);
        if ((dispose is null && disposeAsync is null) || DisposableTypes.Create(context.Compilation) is not { } types)
        {
            return;
        }

        if (dispose is null || types.ImplementsSyncDisposable(type))
        {
            ReportAsyncOrphan(context, type, disposeAsync, types);
            return;
        }

        // foreach disposes a duck-typed enumerator by pattern, so its Dispose needs no interface.
        if (IsDuckTypedEnumerator(type))
        {
            return;
        }

        Report(context, dispose, type, DisposeName, nameof(IDisposable), SyncFixProperties);
    }

    /// <summary>Reports an orphaned <c>DisposeAsync</c> when the type does not implement <c>IAsyncDisposable</c>.</summary>
    /// <param name="context">The symbol analysis context.</param>
    /// <param name="type">The type being analyzed.</param>
    /// <param name="disposeAsync">The public <c>DisposeAsync</c> method, if any.</param>
    /// <param name="types">The resolved disposal interfaces.</param>
    private static void ReportAsyncOrphan(in SymbolAnalysisContext context, INamedTypeSymbol type, IMethodSymbol? disposeAsync, in DisposableTypes types)
    {
        if (types.AsyncDisposable is null
            || disposeAsync is null
            || types.ImplementsAsyncDisposable(type)
            || IsDuckTypedEnumerator(type))
        {
            return;
        }

        // A DisposeAsync returning Task is still the orphaned cleanup method, but IAsyncDisposable needs ValueTask,
        // so adding the interface alone would not compile (CS0738) and no fix is offered.
        Report(
            context,
            disposeAsync,
            type,
            DisposeAsyncName,
            AsyncDisposableName,
            IsNonGenericValueTask(disposeAsync.ReturnType) ? AsyncFixProperties : ImmutableDictionary<string, string?>.Empty);
    }

    /// <summary>Returns whether a return type is <c>System.Threading.Tasks.ValueTask</c>.</summary>
    /// <param name="type">The method's return type.</param>
    /// <returns><see langword="true"/> for the non-generic <c>ValueTask</c>.</returns>
    private static bool IsNonGenericValueTask(ITypeSymbol type) =>
        type is INamedTypeSymbol
        {
            Name: "ValueTask",
            Arity: 0,
            ContainingNamespace:
            {
                Name: "Tasks",
                ContainingNamespace: { Name: "Threading", ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true } },
            },
        };

    /// <summary>Finds a public parameterless <c>void Dispose()</c> declared on the type.</summary>
    /// <param name="members">The members named <c>Dispose</c>.</param>
    /// <returns>The matching method, or <see langword="null"/>.</returns>
    private static IMethodSymbol? FindSyncDisposeMethod(ImmutableArray<ISymbol> members)
    {
        for (var i = 0; i < members.Length; i++)
        {
            if (members[i] is IMethodSymbol { Parameters.Length: 0, IsStatic: false, ReturnsVoid: true, DeclaredAccessibility: Accessibility.Public } method)
            {
                return method;
            }
        }

        return null;
    }

    /// <summary>Finds a public parameterless task-returning <c>DisposeAsync()</c> declared on the type.</summary>
    /// <param name="members">The members named <c>DisposeAsync</c>.</param>
    /// <returns>The matching method, or <see langword="null"/>.</returns>
    private static IMethodSymbol? FindAsyncDisposeMethod(ImmutableArray<ISymbol> members)
    {
        for (var i = 0; i < members.Length; i++)
        {
            if (members[i] is IMethodSymbol { Parameters.Length: 0, IsStatic: false, ReturnsVoid: false, DeclaredAccessibility: Accessibility.Public } method)
            {
                return method;
            }
        }

        return null;
    }

    /// <summary>Returns whether the type has the duck-typed enumerator shape <c>foreach</c> disposes by pattern.</summary>
    /// <param name="type">The type to inspect.</param>
    /// <returns><see langword="true"/> when the type has both a public <c>MoveNext()</c> and a public <c>Current</c>.</returns>
    private static bool IsDuckTypedEnumerator(INamedTypeSymbol type) =>
        HasPublicMoveNext(type) && HasPublicCurrent(type);

    /// <summary>Returns whether the type declares a public parameterless <c>bool MoveNext()</c>.</summary>
    /// <param name="type">The type to inspect.</param>
    /// <returns><see langword="true"/> when such a method exists.</returns>
    private static bool HasPublicMoveNext(INamedTypeSymbol type)
    {
        var members = type.GetMembers("MoveNext");
        for (var i = 0; i < members.Length; i++)
        {
            if (members[i] is IMethodSymbol { Parameters.Length: 0, DeclaredAccessibility: Accessibility.Public } method
                && method.ReturnType.SpecialType == SpecialType.System_Boolean)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether the type declares a public <c>Current</c> property.</summary>
    /// <param name="type">The type to inspect.</param>
    /// <returns><see langword="true"/> when such a property exists.</returns>
    private static bool HasPublicCurrent(INamedTypeSymbol type)
    {
        var members = type.GetMembers("Current");
        for (var i = 0; i < members.Length; i++)
        {
            if (members[i] is IPropertySymbol { DeclaredAccessibility: Accessibility.Public })
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Reports SST2316 at the orphaned disposal method.</summary>
    /// <param name="context">The symbol analysis context.</param>
    /// <param name="method">The disposal method.</param>
    /// <param name="type">The declaring type.</param>
    /// <param name="methodName">The disposal method name.</param>
    /// <param name="interfaceName">The interface the method should sign up to.</param>
    /// <param name="properties">The interface for the code fix to add, or no properties when adding the interface alone would not compile.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Report(
        in SymbolAnalysisContext context,
        IMethodSymbol method,
        INamedTypeSymbol type,
        string methodName,
        string interfaceName,
        ImmutableDictionary<string, string?> properties) =>
        // The method is a member of a type declared in source, so it has a source location.
        context.ReportDiagnostic(Diagnostic.Create(DesignRules.DisposeWithoutInterface, method.Locations[0], properties, type.Name, methodName, interfaceName));
}
