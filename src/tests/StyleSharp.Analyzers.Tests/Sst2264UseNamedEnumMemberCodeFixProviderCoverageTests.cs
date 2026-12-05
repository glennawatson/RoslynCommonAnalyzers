// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2264 code fix when the reported cast does not name an enum member.</summary>
public class Sst2264UseNamedEnumMemberCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a cast, or on a cast that is not to an enum.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { int M(long x) => (int)x; }", "(int)x")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2264UseNamedEnumMemberCodeFixProvider>("SST2264", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2264UseNamedEnumMemberCodeFixProvider>("SST2264", source, target);
    }
}
