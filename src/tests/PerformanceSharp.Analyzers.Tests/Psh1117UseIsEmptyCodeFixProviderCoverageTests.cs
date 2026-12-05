// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1117UseIsEmptyCodeFixProvider"/> targets and comparison directions.</summary>
public class Psh1117UseIsEmptyCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not a binary expression registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonBinaryTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1117UseIsEmptyCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a comparison that does not read Count or Length registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ComparisonWithoutCountIsIgnoredAsync()
    {
        const string Source = "class C { bool M(int a, int b) => a == b; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1117UseIsEmptyCodeFixProvider>(Source, "a == b");
    }

    /// <summary>Verifies emptiness and non-emptiness comparisons become IsEmpty reads.</summary>
    /// <param name="comparison">The comparison text.</param>
    /// <param name="expected">The text the fixed document contains.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("xs.Count == 0", "=> xs.IsEmpty;")]
    [Arguments("xs.Count > 0", "=> !xs.IsEmpty;")]
    public async Task EmptinessComparisonBecomesIsEmptyAsync(string comparison, string expected)
    {
        var source = $"class C {{ bool M(System.Collections.Concurrent.ConcurrentQueue<int> xs) => {comparison}; }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1117UseIsEmptyCodeFixProvider>(source, comparison);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo($"class C {{ bool M(System.Collections.Concurrent.ConcurrentQueue<int> xs) {expected} }}");
    }
}
