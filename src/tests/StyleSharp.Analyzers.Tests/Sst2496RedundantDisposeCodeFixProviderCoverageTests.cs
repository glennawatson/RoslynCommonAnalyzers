// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2496 code fix against diagnostics that are not a standalone disposal call.</summary>
public class Sst2496RedundantDisposeCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2496";

    /// <summary>Checks the fix ignores diagnostics outside a call and calls that are not whole statements.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { int Count() => 0; int M(C a) { return [|a.Count()|]; } }")]
    public Task CallThatIsNotAStatementIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2496RedundantDisposeCodeFixProvider>(markedSource, DiagnosticId);
}
