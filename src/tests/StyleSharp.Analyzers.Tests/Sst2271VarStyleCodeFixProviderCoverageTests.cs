// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2271 code fix when the reported type cannot be spelled out or is not a type.</summary>
public class Sst2271VarStyleCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on a type, and a var whose inferred type has no name.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M() { var x = new { A = 1 }; } }", "var")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2271VarStyleCodeFixProvider>("SST2271", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2271VarStyleCodeFixProvider>("SST2271", source, target);
    }
}
