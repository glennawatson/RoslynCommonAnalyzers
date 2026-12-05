// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2247 code fix when the diagnostic no longer sits on a run of member copies.</summary>
public class Sst2247MemberCopyDeconstructionCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a local declaration, or on a local that starts no run.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M() { int x = 1; } }", "int x = 1;")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2247MemberCopyDeconstructionCodeFixProvider>("SST2247", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2247MemberCopyDeconstructionCodeFixProvider>("SST2247", source, target);
    }
}
