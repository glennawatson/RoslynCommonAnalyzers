// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2268 code fix when the creation has arguments or is not a creation.</summary>
public class Sst2268ObjectCreationParenthesesCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a creation, or on a creation that passes arguments.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { System.Text.StringBuilder S = new System.Text.StringBuilder(1); }", "new System.Text.StringBuilder(1)")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2268ObjectCreationParenthesesCodeFixProvider>("SST2268", source, target);
}
