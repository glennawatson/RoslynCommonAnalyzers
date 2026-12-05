// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths of the default-section code fix.</summary>
public class Sst1219DefaultSectionLastCodeFixProviderCoverageTests
{
    /// <summary>Verifies diagnostics outside a movable switch section offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { int x; }", "int x")]
    [Arguments("class C { void M(int x) { switch (x) { case 1: break; default: break; } } }", "default:")]
    [Arguments("class C { void M(int x) { switch (x) { default: break;\n#if A\ncase 1: break;\n#endif\n } } }", "default:")]
    public Task UnmovableSectionOffersNoFixAsync(string source, string target) =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<Sst1219DefaultSectionLastCodeFixProvider>(source, "SST1219", target);
}
