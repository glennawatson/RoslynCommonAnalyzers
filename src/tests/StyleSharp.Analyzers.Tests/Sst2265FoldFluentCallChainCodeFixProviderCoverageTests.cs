// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2265 code fix when the diagnostic is not on a run of fluent calls.</summary>
public class Sst2265FoldFluentCallChainCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside an expression statement, or on a statement that starts no run.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M() { N(); } void N() { } }", "N();")]
    [Arguments("class C { C A(int x) => this; void M() { this.A(1); this.A(\n#region R\n2\n#endregion\n); this.A(3); } }", "this.A(1);")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2265FoldFluentCallChainCodeFixProvider>("SST2265", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2265FoldFluentCallChainCodeFixProvider>("SST2265", source, target);
    }
}
