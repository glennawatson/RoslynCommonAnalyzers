// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Compares <see cref="SiblingSlot"/> keys by symbol identity. The record's own equality compares the public symbol
/// wrappers by reference, and the compiler hands out a new wrapper for an annotated type on every lookup.
/// </summary>
internal sealed class SiblingSlotComparer : IEqualityComparer<SiblingSlot>
{
    /// <summary>The shared instance.</summary>
    internal static readonly SiblingSlotComparer Instance = new();

    /// <summary>The multiplier that mixes the parts of the hash.</summary>
    private const int HashMultiplier = 31;

    /// <summary>Initializes a new instance of the <see cref="SiblingSlotComparer"/> class.</summary>
    private SiblingSlotComparer()
    {
    }

    /// <inheritdoc/>
    public bool Equals(SiblingSlot x, SiblingSlot y) =>
        x.Index == y.Index
            && SymbolEqualityComparer.Default.Equals(x.Method, y.Method)
            && SymbolEqualityComparer.Default.Equals(x.ValueType, y.ValueType);

    /// <inheritdoc/>
    public int GetHashCode(SiblingSlot obj)
    {
        unchecked
        {
            var hash = (SymbolEqualityComparer.Default.GetHashCode(obj.Method) * HashMultiplier) + obj.Index;
            return obj.ValueType is null ? hash : (hash * HashMultiplier) + SymbolEqualityComparer.Default.GetHashCode(obj.ValueType);
        }
    }
}
