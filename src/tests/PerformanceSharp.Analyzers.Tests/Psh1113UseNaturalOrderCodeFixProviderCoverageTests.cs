// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1113UseNaturalOrderCodeFixProvider"/> targets and argument shapes.</summary>
public class Psh1113UseNaturalOrderCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutInvocationIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1113UseNaturalOrderCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a sort with a selector that is not the identity registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonIdentitySelectorIsIgnoredAsync()
    {
        const string Source = "class C { object M(string[] xs) => xs.OrderBy(x => x.Length); }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1113UseNaturalOrderCodeFixProvider>(Source, "xs.OrderBy(x => x.Length)");
    }

    /// <summary>Verifies each identity sort shape becomes the natural order call and keeps a comparer.</summary>
    /// <param name="call">The sort call.</param>
    /// <param name="expected">The text the fixed document contains.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("xs.OrderBy(x => x)", "xs.Order()")]
    [Arguments("xs.OrderByDescending(x => x)", "xs.OrderDescending()")]
    [Arguments("xs.OrderBy(x => x, System.StringComparer.Ordinal)", "xs.Order(System.StringComparer.Ordinal)")]
    public async Task IdentitySortBecomesNaturalOrderAsync(string call, string expected)
    {
        var source = $"class C {{ object M(string[] xs) => {call}; }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1113UseNaturalOrderCodeFixProvider>(source, call);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo($"class C {{ object M(string[] xs) => {expected}; }}");
    }
}
