// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2446 code fix against ReadAsync calls whose result is not discarded after ConfigureAwait.</summary>
public class Sst2446DiscardedStreamReadCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2446";

    /// <summary>Checks the fix ignores calls that are not an awaited, configured, discarded read.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { void G() { } void M() { [|G()|]; } }")]
    [Arguments("class C { async System.Threading.Tasks.Task M(System.IO.Stream s, byte[] b) { var n = await [|s.ReadAsync(b, 0, 1)|].ConfigureAwait(false); } }")]
    [Arguments("class C { async System.Threading.Tasks.Task M(System.IO.Stream s, byte[] b) { await [|s.ReadAsync(b, 0, 1)|]; } }")]
    [Arguments("class C { void M(System.IO.Stream s, byte[] b) { _ = [|s.ReadAsync(b, 0, 1)|].ConfigureAwait(false); } }")]
    public Task UnrelatedCallIsIgnoredAsync(string markedSource) => StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2446DiscardedStreamReadCodeFixProvider>(markedSource, DiagnosticId);
}
