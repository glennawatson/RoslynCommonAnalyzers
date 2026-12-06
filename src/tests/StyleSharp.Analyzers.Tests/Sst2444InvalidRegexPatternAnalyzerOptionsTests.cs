// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests how SST2444 picks the regex options it validates a pattern with.</summary>
public class Sst2444InvalidRegexPatternAnalyzerOptionsTests
{
    /// <summary>The <c>RegexOptions.IgnoreCase</c> value.</summary>
    private const int IgnoreCase = 0x0001;

    /// <summary>The <c>RegexOptions.Compiled</c> value.</summary>
    private const int Compiled = 0x0008;

    /// <summary>The <c>RegexOptions.NonBacktracking</c> value.</summary>
    private const int NonBacktracking = 0x0400;

    /// <summary>A bit no regex option uses, which the engine rejects.</summary>
    private const int UnknownOption = 0x10000;

    /// <summary>Verifies the compiled option is dropped and the non-backtracking option kept on a host that supports it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SupportingHostKeepsNonBacktrackingAsync() =>
        await Assert.That(Sst2444InvalidRegexPatternAnalyzer.EffectiveOptions(IgnoreCase | Compiled | NonBacktracking, hostSupportsNonBacktracking: true))
            .IsEqualTo(IgnoreCase | NonBacktracking);

    /// <summary>Verifies the non-backtracking option is dropped on a host without that engine.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OlderHostDropsNonBacktrackingAsync() =>
        await Assert.That(Sst2444InvalidRegexPatternAnalyzer.EffectiveOptions(IgnoreCase | Compiled | NonBacktracking, hostSupportsNonBacktracking: false))
            .IsEqualTo(IgnoreCase);

    /// <summary>Verifies an options value the engine does not know is reported as not accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownOptionIsNotAcceptedAsync() =>
        await Assert.That(Sst2444InvalidRegexPatternAnalyzer.AcceptsOptions(UnknownOption)).IsFalse();

    /// <summary>Verifies a known options value is accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KnownOptionIsAcceptedAsync() =>
        await Assert.That(Sst2444InvalidRegexPatternAnalyzer.AcceptsOptions(IgnoreCase)).IsTrue();
}
