// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2266 code fix when the local cannot be folded into its one use.</summary>
public class Sst2266InlineSingleUseLocalCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a local declaration, or on a local that cannot be inlined.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M() { int x; } }", "int x;")]
    [Arguments("class C { int M() { int a = 1, b = 2; return a + b; } }", "int a = 1, b = 2;")]
    [Arguments("class C { int M() { int x = 1; return 2; } }", "int x = 1;")]
    [Arguments("class C { int M() { int x = M(); return x; } }", "int x = M();")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2266InlineSingleUseLocalCodeFixProvider>("SST2266", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2266InlineSingleUseLocalCodeFixProvider>("SST2266", source, target);
    }
}
