// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths of the overload-grouping code fix.</summary>
public class Sst1218OverloadsGroupedCodeFixProviderCoverageTests
{
    /// <summary>Verifies diagnostics that no longer sit on a separated overload offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { void M() { } void N() { } }", "void M()")]
    [Arguments("class C { void M() { } void M(int a) { } void N() { } }", "void M(int a)")]
    [Arguments("class C { int x; }", "int x")]
    public Task OverloadNotSeparatedOffersNoFixAsync(string source, string target) =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<Sst1218OverloadsGroupedCodeFixProvider>(source, "SST1218", target);

    /// <summary>Verifies a separated overload is moved beside its family when the diagnostic is applied in batch mode.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task SeparatedOverloadIsGroupedAsync()
    {
        const string Source = "class C { void M() { } void N() { } void M(int a) { } }";
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyAsync<Sst1218OverloadsGroupedCodeFixProvider>(Source, "SST1218", "void M(int a)");
        await Assert.That(fixedText.IndexOf("void M(int a)", StringComparison.Ordinal)).IsLessThan(fixedText.IndexOf("void N()", StringComparison.Ordinal));
    }
}
