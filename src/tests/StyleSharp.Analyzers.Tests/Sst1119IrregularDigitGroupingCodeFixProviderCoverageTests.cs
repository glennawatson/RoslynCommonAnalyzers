// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic path and the prefix and suffix handling of the digit-grouping code fix.</summary>
public class Sst1119IrregularDigitGroupingCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not on a numeric literal offers no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { int x; }", "int x")]
    [Arguments("class C { string s = \"abc\"; }", "\"abc\"")]
    public Task StaleShapeOffersNoFixAsync(string source, string target) =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<Sst1119IrregularDigitGroupingCodeFixProvider>(source, "SST1119", target);

    /// <summary>Verifies literals with radix prefixes and type suffixes are regrouped evenly.</summary>
    /// <param name="literal">The irregular literal.</param>
    /// <param name="expected">The evenly grouped literal.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("1_0000L", "10_000L")]
    [Arguments("1_0000UL", "10_000UL")]
    [Arguments("1_0000u", "10_000u")]
    [Arguments("0b1_00000001", "0b1_0000_0001")]
    [Arguments("0XFFFFF_F", "0XFF_FFFF")]
    [Arguments("0xF_FFFFF", "0xFF_FFFF")]
    public async Task LiteralIsRegroupedAsync(string literal, string expected)
    {
        var source = $"class C {{ object x = {literal}; }}";
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyAsync<Sst1119IrregularDigitGroupingCodeFixProvider>(source, "SST1119", literal);
        await Assert.That(fixedText.Contains($"= {expected};", StringComparison.Ordinal)).IsTrue();
    }
}
