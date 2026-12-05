// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2248 code fix when the diagnostic is not on a mergeable comparison.</summary>
public class Sst2248UseComparisonPatternCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on a binary expression, or on one that merges no comparisons.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { bool M(int x, int y) => x == y; }", "x == y")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2248UseComparisonPatternCodeFixProvider>("SST2248", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2248UseComparisonPatternCodeFixProvider>("SST2248", source, target);
    }
}
