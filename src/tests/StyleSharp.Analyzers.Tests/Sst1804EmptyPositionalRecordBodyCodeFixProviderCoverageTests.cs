// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths of the empty-record-body code fix.</summary>
public class Sst1804EmptyPositionalRecordBodyCodeFixProviderCoverageTests
{
    /// <summary>Verifies shapes that are not an empty-bodied positional record offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { int x; }", "int x")]
    [Arguments("record R { }", "record")]
    [Arguments("record R(int A) { int x; }", "record")]
    [Arguments("record R(int A);", "record")]
    public Task StaleShapeOffersNoFixAsync(string source, string target) =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<Sst1804EmptyPositionalRecordBodyCodeFixProvider>(source, "SST1804", target);
}
