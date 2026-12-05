// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1412UseSharedRandomCodeFixProvider"/> targets.</summary>
public class Psh1412UseSharedRandomCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an object creation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonCreationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1412UseSharedRandomCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a seeded creation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SeededCreationIsIgnoredAsync()
    {
        const string Source = "class C { object M() => new System.Random(1); }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1412UseSharedRandomCodeFixProvider>(Source, "new System.Random(1)");
    }

    /// <summary>Verifies a parameterless creation is replaced by Random.Shared.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ParameterlessCreationBecomesSharedAsync()
    {
        const string Source = "class C { object M() => new System.Random(); }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1412UseSharedRandomCodeFixProvider>(Source, "new System.Random()");
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).Contains("Random.Shared");
    }
}
