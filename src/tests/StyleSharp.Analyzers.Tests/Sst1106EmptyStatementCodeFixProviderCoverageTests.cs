// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic and top-level paths of the empty-statement code fix.</summary>
public class Sst1106EmptyStatementCodeFixProviderCoverageTests
{
    /// <summary>Verifies empty statements that are the body of another statement, and other nodes, offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { void M(bool a) { while (a) ; } }", ";")]
    [Arguments("class C { int x; }", "int x")]
    public Task StaleShapeOffersNoFixAsync(string source, string target) => StaleDiagnosticCodeFixHarness.AssertNoFixAsync<Sst1106EmptyStatementCodeFixProvider>(source, "SST1106", target);

    /// <summary>Verifies a top-level empty statement is removed together with its wrapper.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task TopLevelEmptyStatementIsRemovedAsync()
    {
        const string Source = ";\nclass C { }";
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyAsync<Sst1106EmptyStatementCodeFixProvider>(Source, "SST1106", ";");
        await Assert.That(fixedText.Contains(';', StringComparison.Ordinal)).IsFalse();
    }
}
