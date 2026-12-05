// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2258 code fix when the creation is not a redundant delegate wrapper.</summary>
public class Sst2258RemoveRedundantDelegateCreationCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside an object creation, or on a creation that is not a delegate wrapper.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { object O = new object(); }", "new object()")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2258RemoveRedundantDelegateCreationCodeFixProvider>("SST2258", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2258RemoveRedundantDelegateCreationCodeFixProvider>("SST2258", source, target);
    }
}
