// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the guard pairings of PSH1105 and PSH1115 and the min/max choices of PSH1118.</summary>
public class CollectionFixPairingCoverageBatch01Tests
{
    /// <summary>Verifies PSH1118 picks the right replacement for each sort and terminal pairing.</summary>
    /// <param name="chain">The sort-then-take-one chain.</param>
    /// <param name="expected">The replacement call.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("xs.OrderBy(x => x).First()", "xs.Min()")]
    [Arguments("xs.OrderBy(x => x).Last()", "xs.Max()")]
    [Arguments("xs.OrderByDescending(x => x).First()", "xs.Max()")]
    [Arguments("xs.OrderByDescending(x => x).Last()", "xs.Min()")]
    [Arguments("xs.OrderBy(x => -x).First()", "xs.MinBy(x => -x)")]
    [Arguments("xs.OrderBy(x => -x).Last()", "xs.MaxBy(x => -x)")]
    [Arguments("xs.OrderByDescending(x => -x).First()", "xs.MaxBy(x => -x)")]
    [Arguments("xs.OrderByDescending(x => -x).Last()", "xs.MinBy(x => -x)")]
    public async Task ExtremeChainIsReplacedAsync(string chain, string expected)
    {
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1118TakeExtremeWithoutSortingCodeFixProvider>(CreateLinqSource(chain), chain);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo(CreateLinqSource(expected));
    }

    /// <summary>Verifies PSH1105 rewrites a negated ContainsKey guard around Add to TryAdd.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NegatedContainsKeyWithAddBecomesTryAddAsync()
    {
        const string Guard = "if (!d.ContainsKey(k)) { d.Add(k, v); }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1105AvoidDoubleLookupCodeFixProvider>(CreateDictionarySource(Guard), Guard);
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: the whitespace left where the if statement is replaced by its body statement.
        await Assert.That(results[0]).IsEqualTo(CreateDictionarySource("d.TryAdd(k, v);"));
    }

    /// <summary>Verifies PSH1105 drops a ContainsKey guard around Remove and keeps the Remove call.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ContainsKeyWithRemoveDropsGuardAsync()
    {
        const string Guard = "if (d.ContainsKey(k)) { d.Remove(k); }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1105AvoidDoubleLookupCodeFixProvider>(CreateDictionarySource(Guard), Guard);
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: the whitespace left where the if statement is replaced by its body statement.
        await Assert.That(results[0]).IsEqualTo(CreateDictionarySource("d.Remove(k);"));
    }

    /// <summary>Verifies PSH1115 rewrites a negated ContainsKey guard around an indexer store to TryAdd.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NegatedContainsKeyWithIndexerStoreBecomesTryAddAsync()
    {
        const string Guard = "if (!d.ContainsKey(k)) { d[k] = v; }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1115SingleProbeInsertCodeFixProvider>(CreateDictionarySource(Guard), Guard);
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: the whitespace left where the if statement is replaced by the TryAdd statement.
        await Assert.That(results[0]).IsEqualTo(CreateDictionarySource("d.TryAdd(k, v);"));
    }

    /// <summary>Builds a document whose method body holds one LINQ expression over an int array.</summary>
    /// <param name="expression">The expression text.</param>
    /// <returns>The document text.</returns>
    private static string CreateLinqSource(string expression) =>
        $"using System.Linq; class C {{ object M(int[] xs) => {expression}; }}";

    /// <summary>Builds a document whose method body holds one statement over a dictionary.</summary>
    /// <param name="statement">The statement text.</param>
    /// <returns>The document text.</returns>
    private static string CreateDictionarySource(string statement) =>
        $"using System.Collections.Generic; class C {{ void M(Dictionary<string, int> d, string k, int v) {{ {statement} }} }}";
}
