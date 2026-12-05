// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1216UseEqualsOverCompareCodeFixProvider"/> targets and comparison options.</summary>
public class Psh1216UseEqualsOverCompareCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not a binary expression registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonBinaryTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1216UseEqualsOverCompareCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a comparison that is not against an ordering call registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ComparisonWithoutOrderingCallIsIgnoredAsync()
    {
        const string Source = "class C { bool M(int a, int b) => a == b; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1216UseEqualsOverCompareCodeFixProvider>(Source, "a == b");
    }

    /// <summary>Verifies each way of spelling the case option maps to a StringComparison.</summary>
    /// <param name="comparison">The comparison text.</param>
    /// <param name="expected">The text the fixed document contains.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("string.Compare(a, b, true) == 0", "System.StringComparison.CurrentCultureIgnoreCase")]
    [Arguments("string.Compare(a, b, false) == 0", "System.StringComparison.CurrentCulture")]
    [Arguments("string.Compare(a, b, System.StringComparison.Ordinal) == 0", "System.StringComparison.Ordinal")]
    [Arguments("string.Compare(a, b) != 0", "!string.Equals(a, b, System.StringComparison.CurrentCulture)")]
    [Arguments("string.CompareOrdinal(a, b) == 0", "System.StringComparison.Ordinal")]
    [Arguments("a.CompareTo(b) == 0", "System.StringComparison.CurrentCulture")]
    public async Task ComparisonOptionsMapToStringComparisonAsync(string comparison, string expected)
    {
        var source = $"class C {{ bool M(string a, string b) => {comparison}; }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1216UseEqualsOverCompareCodeFixProvider>(source, comparison);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).Contains(expected);
    }
}
