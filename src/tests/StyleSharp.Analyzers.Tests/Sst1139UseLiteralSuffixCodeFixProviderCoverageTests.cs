// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths of the literal-suffix code fix.</summary>
public class Sst1139UseLiteralSuffixCodeFixProviderCoverageTests
{
    /// <summary>Verifies shapes that are not a cast of a literal offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { int x; }", "int x")]
    [Arguments("class C { long M(int x) => (long)x; }", "(long)x")]
    public Task StaleShapeOffersNoFixAsync(string source, string target) =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<Sst1139UseLiteralSuffixCodeFixProvider>(source, "SST1139", target);
}
