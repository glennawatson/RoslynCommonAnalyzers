// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2256 code fix when the reported call is not a static extension call.</summary>
public class Sst2256UseInstanceExtensionInvocationCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside an invocation, or on an ordinary call.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void N() { M(); } void M() { } }", "M()")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2256UseInstanceExtensionInvocationCodeFixProvider>("SST2256", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2256UseInstanceExtensionInvocationCodeFixProvider>("SST2256", source, target);
    }
}
