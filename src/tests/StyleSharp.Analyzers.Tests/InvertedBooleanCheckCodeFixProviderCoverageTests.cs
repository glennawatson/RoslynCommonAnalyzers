// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths of the inverted-boolean-check code fix.</summary>
public class InvertedBooleanCheckCodeFixProviderCoverageTests
{
    /// <summary>Verifies shapes that are not a negated comparison offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { bool M(bool a) => a; }", "a;")]
    [Arguments("class C { bool M(bool a) => !a; }", "!a")]
    [Arguments("class C { bool M(bool a, bool b) => !(a && b); }", "!(a && b)")]
    public Task StaleShapeOffersNoFixAsync(string source, string target) => StaleDiagnosticCodeFixHarness.AssertNoFixAsync<InvertedBooleanCheckCodeFixProvider>(source, "SST1192", target);
}
