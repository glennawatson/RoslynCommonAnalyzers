// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1207SpecifyStringComparisonCodeFixProvider"/> targets.</summary>
public class Psh1207SpecifyStringComparisonCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutInvocationIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1207SpecifyStringComparisonCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation gains the ordinal comparison argument.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InvocationGainsOrdinalArgumentAsync()
    {
        const string Source = "class C { bool M(string s) => s.StartsWith(\"a\"); }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1207SpecifyStringComparisonCodeFixProvider>(Source, "s.StartsWith(\"a\")");
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { bool M(string s) => s.StartsWith(\"a\", System.StringComparison.Ordinal); }");
    }
}
