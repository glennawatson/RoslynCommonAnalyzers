// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic and multi-type paths of the redundant-base-type code fix.</summary>
public class RedundantInheritanceListCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not on a base type offers no fix.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOnAnotherNodeOffersNoFixAsync() =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<RedundantInheritanceListCodeFixProvider>("class C { int x; }", "SST1200", "int x");

    /// <summary>Verifies the reported base type is dropped from a list that names several.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task FirstOfSeveralBaseTypesIsRemovedAsync()
    {
        const string Source = "interface I { } class C : object, I { }";
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyAsync<RedundantInheritanceListCodeFixProvider>(Source, "SST1200", "object");
        await Assert.That(fixedText.Contains("C : I", StringComparison.Ordinal)).IsTrue();
    }
}
