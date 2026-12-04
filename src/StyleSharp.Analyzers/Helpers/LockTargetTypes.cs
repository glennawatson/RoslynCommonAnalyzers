// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Resolves framework types used by the lock-target rules on first use.</summary>
/// <param name="compilation">The compilation being analyzed.</param>
internal sealed class LockTargetTypes(Compilation compilation)
{
    /// <summary>The reflection type slot.</summary>
    private const int ReflectionTypeSlot = 0;

    /// <summary>The lazy initializer slot.</summary>
    private const int LazyInitializerSlot = 1;

    /// <summary>The volatile access slot.</summary>
    private const int VolatileSlot = 2;

    /// <summary>Metadata names in slot order.</summary>
    private static readonly string[] MetadataNames = ["System.Type", "System.Threading.LazyInitializer", "System.Threading.Volatile"];

    /// <summary>The types used by the rules, cached separately.</summary>
    private readonly LazyMetadataTypeSlots _types = new(compilation, MetadataNames);

    /// <summary>Gets the base type for reflection objects with weak lock identity.</summary>
    internal INamedTypeSymbol? ReflectionType => _types.Get(ReflectionTypeSlot);

    /// <summary>Gets the type that publishes the lock with a null-only update.</summary>
    internal INamedTypeSymbol? LazyInitializer => _types.Get(LazyInitializerSlot);

    /// <summary>Gets the type that provides the read-only ref access.</summary>
    internal INamedTypeSymbol? Volatile => _types.Get(VolatileSlot);
}
