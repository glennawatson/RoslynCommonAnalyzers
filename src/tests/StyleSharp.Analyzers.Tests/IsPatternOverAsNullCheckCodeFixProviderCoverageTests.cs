// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths of the as-null-check code fix.</summary>
public class IsPatternOverAsNullCheckCodeFixProviderCoverageTests
{
    /// <summary>Verifies a comparison that no longer has an as operand, and a node that is not a comparison, offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { bool M(object a, object b) => a != b; }", "a != b")]
    [Arguments("class C { bool M(object a) => a != null; }", "a != null")]
    [Arguments("class C { bool M(object a) => a is null; }", "a is null")]
    public Task StaleComparisonOffersNoFixAsync(string source, string target) =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<IsPatternOverAsNullCheckCodeFixProvider>(source, "SST2005", target);
}
