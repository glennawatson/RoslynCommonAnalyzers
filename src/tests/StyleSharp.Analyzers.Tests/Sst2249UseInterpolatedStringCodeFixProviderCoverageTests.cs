// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2249 code fix when the reported expression is not a convertible format or concatenation.</summary>
public class Sst2249UseInterpolatedStringCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic on a declaration, a plain call, or an arithmetic addition.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void N() { M(); } void M() { } }", "M()")]
    [Arguments("class C { int M(int a) => a + 1; }", "a + 1")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2249UseInterpolatedStringCodeFixProvider>("SST2249", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2249UseInterpolatedStringCodeFixProvider>("SST2249", source, target);
    }
}
