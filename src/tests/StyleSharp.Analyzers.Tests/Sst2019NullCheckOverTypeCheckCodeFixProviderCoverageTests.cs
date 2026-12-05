// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic and rewrite paths of the null-check-over-type-check code fix.</summary>
public class Sst2019NullCheckOverTypeCheckCodeFixProviderCoverageTests
{
    /// <summary>Verifies diagnostics on shapes that are not a type test offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { bool M(object o) => o != null; }", "o != null")]
    [Arguments("class C { bool M(object o) => o as string == null; }", "o as string")]
    [Arguments("class C { int x; }", "int x")]
    public Task StaleShapeOffersNoFixAsync(string source, string target) =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<Sst2019NullCheckOverTypeCheckCodeFixProvider>(source, "SST2019", target);

    /// <summary>Verifies a type test and an is-pattern are both rewritten to a null pattern.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <param name="expected">The expected rewritten text.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("class C { bool M(object o) => o is object; }", "o is object", "o is not null")]
    [Arguments("class C { bool M(object o) => o is not object; }", "o is not object", "o is null")]
    public async Task TypeTestIsRewrittenAsync(string source, string target, string expected)
    {
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyFormattedAsync<Sst2019NullCheckOverTypeCheckCodeFixProvider>(source, "SST2019", target);
        await Assert.That(fixedText.Contains(expected, StringComparison.Ordinal)).IsTrue();
    }
}
