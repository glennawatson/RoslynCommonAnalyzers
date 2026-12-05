// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Caches, per compilation, whether a method group has a sibling overload that accepts a value at one slot. Scanning
/// the group allocates the member array on every call, and the same consumer (<c>WriteLine</c>, <c>Append</c>,
/// <c>Parse</c>) is usually hit many times in one compilation.
/// </summary>
internal sealed class SiblingSlotCache
{
    /// <summary>The verdicts, created on first demand so a compilation that never asks pays nothing.</summary>
    private ConcurrentDictionary<SiblingSlot, bool>? _verdicts;

    /// <summary>Publishes a table into an empty slot, or returns the table another caller published first.</summary>
    /// <param name="slot">The slot to publish into.</param>
    /// <param name="created">The table this caller built.</param>
    /// <returns>The table now in the slot.</returns>
    internal static ConcurrentDictionary<SiblingSlot, bool> Publish(ref ConcurrentDictionary<SiblingSlot, bool>? slot, ConcurrentDictionary<SiblingSlot, bool> created) =>
        Interlocked.CompareExchange(ref slot, created, null) ?? created;

    /// <summary>Returns the cached verdict for a slot, computing it on a miss.</summary>
    /// <typeparam name="TArg">The factory state type.</typeparam>
    /// <param name="slot">The slot to look up.</param>
    /// <param name="compute">A non-capturing factory computing the verdict; a duplicate call under a race is harmless.</param>
    /// <param name="argument">The state passed to the factory.</param>
    /// <returns>Whether a sibling overload accepts the value at the slot.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool GetOrAdd<TArg>(SiblingSlot slot, Func<SiblingSlot, TArg, bool> compute, TArg argument) =>
        (Volatile.Read(ref _verdicts) ?? Create()).GetOrAdd(slot, compute, argument);

    /// <summary>Creates the verdict table; a race publishes one table and drops the other.</summary>
    /// <returns>The published table.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private ConcurrentDictionary<SiblingSlot, bool> Create() =>
        Publish(ref _verdicts, new(concurrencyLevel: 1, capacity: 31, SiblingSlotComparer.Instance));
}
