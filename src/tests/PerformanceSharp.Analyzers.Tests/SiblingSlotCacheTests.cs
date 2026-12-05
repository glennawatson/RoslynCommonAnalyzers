// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Tests the per-compilation sibling overload verdict cache and its key comparer.</summary>
public class SiblingSlotCacheTests
{
    /// <summary>The number of distinct keys the cache test looks up, and so the number of factory calls.</summary>
    private const int ExpectedComputations = 2;

    /// <summary>The source declaring the methods and types the keys are built from.</summary>
    private const string Source =
        """
        #nullable enable
        class C
        {
            void Use(string a) { }
            void Other(string a) { }
            string? Field;
            string Plain = "";
        }
        """;

    /// <summary>Verifies a verdict is computed once per key and reused, and that a different key computes again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VerdictIsComputedOncePerKeyAsync()
    {
        var type = CreateType();
        var use = (IMethodSymbol)type.GetMembers("Use")[0];
        var other = (IMethodSymbol)type.GetMembers("Other")[0];
        var cache = new SiblingSlotCache();
        var calls = new StrongBox<int>();

        var first = cache.GetOrAdd(new(use, 0, null), static (_, counter) => Count(counter, verdict: true), calls);
        var second = cache.GetOrAdd(new(use, 0, null), static (_, counter) => Count(counter, verdict: false), calls);
        var third = cache.GetOrAdd(new(other, 0, null), static (_, counter) => Count(counter, verdict: false), calls);

        await Assert.That(first).IsTrue();
        await Assert.That(second).IsTrue();
        await Assert.That(third).IsFalse();
        await Assert.That(calls.Value).IsEqualTo(ExpectedComputations);
    }

    /// <summary>Verifies publishing into a filled slot returns the table already there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PublishKeepsTheFirstTableAsync()
    {
        ConcurrentDictionary<SiblingSlot, bool>? slot = null;
        var first = new ConcurrentDictionary<SiblingSlot, bool>(SiblingSlotComparer.Instance);
        var second = new ConcurrentDictionary<SiblingSlot, bool>(SiblingSlotComparer.Instance);

        var published = SiblingSlotCache.Publish(ref slot, first);
        var lost = SiblingSlotCache.Publish(ref slot, second);

        await Assert.That(published).IsSameReferenceAs(first);
        await Assert.That(lost).IsSameReferenceAs(first);
        await Assert.That(slot).IsSameReferenceAs(first);
    }

    /// <summary>Verifies keys compare by symbol identity, ignoring nullable annotation, and by index.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeysCompareBySymbolIdentityAsync()
    {
        var type = CreateType();
        var use = (IMethodSymbol)type.GetMembers("Use")[0];
        var annotated = ((IFieldSymbol)type.GetMembers("Field")[0]).Type;
        var plain = ((IFieldSymbol)type.GetMembers("Plain")[0]).Type;
        var comparer = SiblingSlotComparer.Instance;

        await Assert.That(comparer.Equals(new(use, 0, annotated), new(use, 0, plain))).IsTrue();
        await Assert.That(comparer.GetHashCode(new(use, 0, annotated))).IsEqualTo(comparer.GetHashCode(new(use, 0, plain)));
        await Assert.That(comparer.Equals(new(use, 0, null), new(use, 0, null))).IsTrue();
        await Assert.That(comparer.GetHashCode(new(use, 0, null))).IsEqualTo(comparer.GetHashCode(new(use, 0, null)));
        await Assert.That(comparer.Equals(new(use, 0, plain), new(use, 1, plain))).IsFalse();
        await Assert.That(comparer.Equals(new(use, 0, plain), new(use, 0, null))).IsFalse();
    }

    /// <summary>Counts a factory call and returns the verdict it was given.</summary>
    /// <param name="counter">The call counter.</param>
    /// <param name="verdict">The verdict to return.</param>
    /// <returns>The verdict.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Count(StrongBox<int> counter, bool verdict)
    {
        counter.Value++;
        return verdict;
    }

    /// <summary>Compiles the source and returns its type.</summary>
    /// <returns>The declared type.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static INamedTypeSymbol CreateType() =>
        CSharpCompilation.Create(nameof(SiblingSlotCacheTests), [CSharpSyntaxTree.ParseText(Source)], [RuntimeMetadataReferences.CoreLibrary])
            .GetTypeByMetadataName("C")!;
}
