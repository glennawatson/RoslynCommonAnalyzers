// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2254 code fix when the target-typed creation has no type name to write.</summary>
public class Sst2254ExplicitObjectCreationTypeCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on a target-typed creation, or on one whose type cannot be named.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { Missing M = new(); }", "new()")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2254ExplicitObjectCreationTypeCodeFixProvider>("SST2254", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2254ExplicitObjectCreationTypeCodeFixProvider>("SST2254", source, target);
    }
}
