// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2245 code fix when the reported loop is not a condition-only for loop.</summary>
public class Sst2245UseWhileOverForCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside any for loop, or on a loop with an initializer and incrementor.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M() { for (int i = 0; i < 1; i++) { } } }", "for (int i = 0; i < 1; i++) { }")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2245UseWhileOverForCodeFixProvider>("SST2245", source, target);
}
