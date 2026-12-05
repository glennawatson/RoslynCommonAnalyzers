// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic and empty-string paths of the redundant-interpolated-string code fix.</summary>
public class RedundantInterpolatedStringCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not on an interpolated string offers no fix.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOnAnotherNodeOffersNoFixAsync() =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<RedundantInterpolatedStringCodeFixProvider>("class C { int x; }", "SST1180", "int x");

    /// <summary>Verifies an empty interpolated string becomes an empty regular string.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task EmptyInterpolatedStringBecomesEmptyLiteralAsync()
    {
        const string Source = "class C { string S = $\"\"; }";
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyAsync<RedundantInterpolatedStringCodeFixProvider>(Source, "SST1180", "$\"\"");
        await Assert.That(fixedText).IsEqualTo("class C { string S = \"\"; }");
    }
}
