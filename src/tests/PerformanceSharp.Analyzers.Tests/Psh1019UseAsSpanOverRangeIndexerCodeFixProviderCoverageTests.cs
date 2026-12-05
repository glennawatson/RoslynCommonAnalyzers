// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1019UseAsSpanOverRangeIndexerCodeFixProvider"/> target and binding checks.</summary>
public class Psh1019UseAsSpanOverRangeIndexerCodeFixProviderCoverageTests
{
    /// <summary>The slice method name the analyzer reports.</summary>
    private const string AsSpanMethod = "AsSpan";

    /// <summary>The range indexer text the diagnostic span covers.</summary>
    private const string RangeIndexerTarget = "a[1..]";

    /// <summary>Verifies a diagnostic outside any element access registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutElementAccessIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1019UseAsSpanOverRangeIndexerCodeFixProvider>(Source, Source, CreateSetup(AsSpanMethod));
    }

    /// <summary>Verifies an element access that is not a range indexer registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ElementAccessWithoutRangeIsIgnoredAsync()
    {
        const string Source = "class C { int M(int[] a) => a[1]; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1019UseAsSpanOverRangeIndexerCodeFixProvider>(Source, "a[1]", CreateSetup(AsSpanMethod));
    }

    /// <summary>Verifies a diagnostic that carries no slice method registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MissingSliceMethodPropertyIsIgnoredAsync()
    {
        const string Source = "using System; class C { int[] M(int[] a) => a[1..]; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1019UseAsSpanOverRangeIndexerCodeFixProvider>(Source, RangeIndexerTarget);
    }

    /// <summary>Verifies a diagnostic whose slice method value is null registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NullSliceMethodValueIsIgnoredAsync()
    {
        const string Source = "using System; class C { int[] M(int[] a) => a[1..]; }";
        var setup = new StaleDiagnosticSetup { Properties = ImmutableDictionary<string, string?>.Empty.Add(Psh1019UseAsSpanOverRangeIndexerAnalyzer.SliceMethodKey, null), };
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1019UseAsSpanOverRangeIndexerCodeFixProvider>(Source, RangeIndexerTarget, setup);
    }

    /// <summary>Verifies a slice call that does not bind anywhere registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnboundSliceCallIsIgnoredAsync()
    {
        const string Source = "using System; class D { public int[] this[Range r] => null; } class C { object M(D d) => d[1..]; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1019UseAsSpanOverRangeIndexerCodeFixProvider>(Source, "d[1..]", CreateSetup(AsSpanMethod));
    }

    /// <summary>Verifies a slice call that binds to a method outside MemoryExtensions registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SliceCallBoundToUserMethodIsIgnoredAsync()
    {
        const string Source = "using System; class D { public int[] this[Range r] => null; public int[] AsSpan(Range r) => null; } class C { object M(D d) => d[1..]; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1019UseAsSpanOverRangeIndexerCodeFixProvider>(Source, "d[1..]", CreateSetup(AsSpanMethod));
    }

    /// <summary>Verifies an array range indexer is rewritten to the AsSpan call.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ArrayRangeIndexerBecomesAsSpanAsync()
    {
        const string Source = "using System; class C { ReadOnlySpan<int> M(int[] a) => a[1..]; }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1019UseAsSpanOverRangeIndexerCodeFixProvider>(Source, RangeIndexerTarget, CreateSetup(AsSpanMethod));
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("using System; class C { ReadOnlySpan<int> M(int[] a) => a.AsSpan(1..); }");
    }

    /// <summary>Creates a setup whose diagnostic carries the slice method property.</summary>
    /// <param name="sliceMethod">The slice method name.</param>
    /// <returns>The setup.</returns>
    private static StaleDiagnosticSetup CreateSetup(string sliceMethod) => new()
    {
        Properties = ImmutableDictionary<string, string?>.Empty.Add(Psh1019UseAsSpanOverRangeIndexerAnalyzer.SliceMethodKey, sliceMethod),
    };
}
