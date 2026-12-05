// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2267 code fix when the nearest statement is not an infinite loop.</summary>
public class Sst2267InfiniteLoopStyleCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside any statement, or on a statement that is not an infinite loop.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M() { N(); } void N() { } }", "N();")]
    [Arguments("class C { void M() { for (var i = 0; i < 1; i++) { } } }", "for (var i = 0; i < 1; i++) { }")]
    [Arguments("class C { void M(bool b) { while (b) { } } }", "while (b) { }")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2267InfiniteLoopStyleCodeFixProvider>("SST2267", source, target);
}
