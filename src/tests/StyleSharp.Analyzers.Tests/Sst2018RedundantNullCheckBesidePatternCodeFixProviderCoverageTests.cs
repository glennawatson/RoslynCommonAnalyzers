// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic and pattern-arm paths of the redundant-null-check code fix.</summary>
public class Sst2018RedundantNullCheckBesidePatternCodeFixProviderCoverageTests
{
    /// <summary>Verifies diagnostics on shapes the fix cannot rewrite offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { bool M(object o) => o != null; }", "o != null")]
    [Arguments("class C { bool M(object o) => o is null; }", "o is null")]
    [Arguments("class C { bool M(object o) => o is {} and not null; }", "o is {} and not null")]
    [Arguments("class C { bool M(object o) => o is null or string; }", "o is null or string")]
    [Arguments("class C { int x; }", "int x")]
    public Task StaleShapeOffersNoFixAsync(string source, string target) =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<Sst2018RedundantNullCheckBesidePatternCodeFixProvider>(source, "SST2018", target);

    /// <summary>Verifies the redundant operand is dropped from a logical expression or an and-pattern.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <param name="expected">The expected rewritten text.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("class C { bool M(object o, bool b) => b && b; }", "b && b", "=> b;")]
    [Arguments("class C { bool M(object o, bool b) => b || b; }", "b || b", "=> b;")]
    [Arguments("class C { bool M(object o) => o is {} and string; }", "o is {} and string", "o is string;")]
    [Arguments("class C { bool M(object o) => o is string and {}; }", "o is string and {}", "o is string;")]
    [Arguments("class C { bool M(object o) => o is {} and string s; }", "o is {} and string s", "o is string s;")]
    public async Task RedundantOperandIsDroppedAsync(string source, string target, string expected)
    {
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyAsync<Sst2018RedundantNullCheckBesidePatternCodeFixProvider>(source, "SST2018", target);
        await Assert.That(fixedText.Contains(expected, StringComparison.Ordinal)).IsTrue();
    }
}
