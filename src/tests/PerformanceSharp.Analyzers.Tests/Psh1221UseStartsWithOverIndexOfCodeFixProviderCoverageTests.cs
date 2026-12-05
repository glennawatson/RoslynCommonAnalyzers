// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1221UseStartsWithOverIndexOfCodeFixProvider"/> targets and overload matching.</summary>
public class Psh1221UseStartsWithOverIndexOfCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not a binary expression registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonBinaryTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1221UseStartsWithOverIndexOfCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a comparison that does not test an IndexOf result registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ComparisonWithoutIndexOfIsIgnoredAsync()
    {
        const string Source = "class C { bool M(int a, int b) => a == b; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1221UseStartsWithOverIndexOfCodeFixProvider>(Source, "a == b");
    }

    /// <summary>Verifies an IndexOf declared outside string registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task IndexOfOnOtherTypeIsIgnoredAsync()
    {
        const string Source = "class D { public int IndexOf(string v) => 0; } class C { bool M(D d) => d.IndexOf(\"a\") == 0; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1221UseStartsWithOverIndexOfCodeFixProvider>(Source, "d.IndexOf(\"a\") == 0");
    }

    /// <summary>Verifies IndexOf shapes without an identical StartsWith overload never register more than one fix.</summary>
    /// <param name="comparison">The comparison text.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("s.IndexOf(value: \"a\") == 0")]
    [Arguments("s.IndexOf(\"a\", 0, 1) == 0")]
    public async Task UnusualIndexOfShapesRegisterAtMostOneFixAsync(string comparison)
    {
        var source = $"class C {{ bool M(string s) => {comparison}; }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1221UseStartsWithOverIndexOfCodeFixProvider>(source, comparison);
        await Assert.That(results.Count).IsLessThanOrEqualTo(1);
    }
}
