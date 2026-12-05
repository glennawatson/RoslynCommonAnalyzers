// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths of the compound-assignment code fix.</summary>
public class UseCompoundAssignmentCodeFixProviderCoverageTests
{
    /// <summary>Verifies shapes that are not an assignment of a mappable binary expression offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { int x; }", "int x")]
    [Arguments("class C { void M(int x, int y) { x = y; } }", "x = y")]
    [Arguments("class C { void M(bool b, int x, int y) { b = x == y; } }", "b = x == y")]
    public Task StaleShapeOffersNoFixAsync(string source, string target) => StaleDiagnosticCodeFixHarness.AssertNoFixAsync<UseCompoundAssignmentCodeFixProvider>(source, "SST1197", target);
}
