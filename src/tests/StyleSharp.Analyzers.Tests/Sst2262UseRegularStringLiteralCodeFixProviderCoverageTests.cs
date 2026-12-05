// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2262 code fix when the reported literal is not a plain raw string.</summary>
public class Sst2262UseRegularStringLiteralCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a literal, or on a literal that is not a single-line raw string.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { string s = \"x\"; }", "\"x\"")]
    [Arguments("class C { int n = 1; }", "1")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2262UseRegularStringLiteralCodeFixProvider>("SST2262", source, target);
}
