// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2284 code fix when the diagnostic is not on a step-by-one assignment.</summary>
public class Sst2284UseIncrementOperatorCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside an assignment, or on a compound assignment that is not an addition or subtraction.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M(int i) { i *= 2; } }", "i *= 2")]
    [Arguments("class C { void M(int i) { i = 2; } }", "i = 2")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2284UseIncrementOperatorCodeFixProvider>("SST2284", source, target);
}
