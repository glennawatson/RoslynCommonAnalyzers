// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1001UseArrayEmptyCodeFixProvider"/> targets and titles.</summary>
public class Psh1001UseArrayEmptyCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any array creation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutArrayCreationIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1001UseArrayEmptyCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies the collection expression property selects the empty collection expression.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CollectionExpressionPropertySelectsEmptyCollectionExpressionAsync()
    {
        const string Source = "class C { int[] F = new int[0]; }";
        var setup = new StaleDiagnosticSetup { Properties = ImmutableDictionary<string, string?>.Empty.Add(Psh1001UseArrayEmptyAnalyzer.UseCollectionExpressionKey, "true"), };
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1001UseArrayEmptyCodeFixProvider>(Source, "new int[0]", setup);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { int[] F = []; }");
    }

    /// <summary>Verifies the default shape selects the Array.Empty invocation.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DefaultPropertiesSelectArrayEmptyAsync()
    {
        const string Source = "class C { int[] F = new int[0]; }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1001UseArrayEmptyCodeFixProvider>(Source, "new int[0]");
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { int[] F = System.Array.Empty<int>(); }");
    }

    /// <summary>Verifies a jagged creation keeps the inner rank specifiers in the generic argument.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task JaggedCreationKeepsInnerRankAsync()
    {
        const string Source = "class C { int[][] F = new int[0][]; }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1001UseArrayEmptyCodeFixProvider>(Source, "new int[0][]");
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { int[][] F = System.Array.Empty<int[]>(); }");
    }
}
