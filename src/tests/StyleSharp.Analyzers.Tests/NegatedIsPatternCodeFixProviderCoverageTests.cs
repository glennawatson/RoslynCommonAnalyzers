// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths of the negated-is code fix.</summary>
public class NegatedIsPatternCodeFixProviderCoverageTests
{
    /// <summary>Verifies diagnostics on shapes other than a negated type test offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { bool M(bool a) => !a; }", "!a")]
    [Arguments("class C { bool M(object a) => !(a is null); }", "!(a is null)")]
    [Arguments("class C { bool M(object a) => a is string; }", "a is string")]
    public Task StaleNegationOffersNoFixAsync(string source, string target) => StaleDiagnosticCodeFixHarness.AssertNoFixAsync<NegatedIsPatternCodeFixProvider>(source, "SST2006", target);
}
