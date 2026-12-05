// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic and qualified-name paths of the nullable-shorthand code fix.</summary>
public class Sst1125UseNullableShorthandCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not on a nullable generic name offers no fix.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOnAnotherNodeOffersNoFixAsync() =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<Sst1125UseNullableShorthandCodeFixProvider>("class C { int x; }", "SST1125", "int x");

    /// <summary>Verifies a qualified <c>System.Nullable&lt;T&gt;</c> is rewritten to the shorthand.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task QualifiedNullableUsesShorthandAsync()
    {
        const string Source = "class C { System.Nullable<int> x; }";
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyAsync<Sst1125UseNullableShorthandCodeFixProvider>(Source, "SST1125", "System.Nullable<int>");
        await Assert.That(fixedText.Contains("int? x;", StringComparison.Ordinal)).IsTrue();
    }
}
