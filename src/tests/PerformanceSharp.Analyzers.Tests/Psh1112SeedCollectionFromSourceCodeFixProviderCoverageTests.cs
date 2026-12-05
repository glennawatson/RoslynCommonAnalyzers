// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1112SeedCollectionFromSourceCodeFixProvider"/> targets and seed styles.</summary>
public class Psh1112SeedCollectionFromSourceCodeFixProviderCoverageTests
{
    /// <summary>The seeded declaration shared by the happy-path tests.</summary>
    private const string Source = "using System.Collections.Generic; class C { void M(List<int> src) { List<int> l = new(); l.AddRange(src); } }";

    /// <summary>The AddRange call text the diagnostic span covers.</summary>
    private const string AddRangeTarget = "l.AddRange(src)";

    /// <summary>Verifies a target that is not an invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Text = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1112SeedCollectionFromSourceCodeFixProvider>(Text, Text);
    }

    /// <summary>Verifies an invocation that does not follow a seed declaration registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InvocationWithoutSeedShapeIsIgnoredAsync()
    {
        const string Text = "class C { void M() { Foo(1); } void Foo(int x) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1112SeedCollectionFromSourceCodeFixProvider>(Text, "Foo(1)");
    }

    /// <summary>Verifies the constructor style seeds through the constructor argument.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConstructorStyleSeedsThroughConstructorAsync()
    {
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1112SeedCollectionFromSourceCodeFixProvider>(Source, AddRangeTarget);
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: the whitespace left where the AddRange statement is removed; the expected text assumes the removal leaves one space.
        const string Expected = "using System.Collections.Generic; class C { void M(List<int> src) { List<int> l = new(src); } }";
        await Assert.That(results[0]).IsEqualTo(Expected);
        var batch = await StaleDiagnosticCodeFixRunner.BatchAsync<Psh1112SeedCollectionFromSourceCodeFixProvider>(Source, AddRangeTarget);
        await Assert.That(batch).IsEqualTo(Expected);
    }

    /// <summary>Verifies the collection expression property seeds with a spread element.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CollectionExpressionStyleSeedsWithSpreadAsync()
    {
        var setup = new StaleDiagnosticSetup { Properties = ImmutableDictionary<string, string?>.Empty.Add(Psh1112SeedCollectionFromSourceAnalyzer.UseCollectionExpressionKey, "true"), };
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1112SeedCollectionFromSourceCodeFixProvider>(Source, AddRangeTarget, setup);
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: the whitespace left where the AddRange statement is removed; the expected text assumes the removal leaves one space.
        const string Expected = "using System.Collections.Generic; class C { void M(List<int> src) { List<int> l = [.. src]; } }";
        await Assert.That(results[0]).IsEqualTo(Expected);
        var batch = await StaleDiagnosticCodeFixRunner.BatchAsync<Psh1112SeedCollectionFromSourceCodeFixProvider>(Source, AddRangeTarget, setup);
        await Assert.That(batch).IsEqualTo(Expected);
    }
}
