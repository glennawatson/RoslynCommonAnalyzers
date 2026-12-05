// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths of the self-assignment code fix.</summary>
public class SelfAssignmentCodeFixProviderCoverageTests
{
    /// <summary>Verifies shapes that are not a self-assignment statement offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { int x; }", "int x")]
    [Arguments("class C { int M(int x) { return x = x; } }", "x = x")]
    public Task StaleShapeOffersNoFixAsync(string source, string target) => StaleDiagnosticCodeFixHarness.AssertNoFixAsync<SelfAssignmentCodeFixProvider>(source, "SST1182", target);
}
