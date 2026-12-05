// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2285 code fix when the diagnostic is not on a null check that folds.</summary>
public class Sst2285FoldNullCheckIntoConditionalAccessCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a conjunction, on a disjunction, or on a conjunction with no null check.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { bool M(bool a, bool b) => a || b; }", "a || b")]
    [Arguments("class C { bool M(bool a, bool b) => a && b; }", "a && b")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2285FoldNullCheckIntoConditionalAccessCodeFixProvider>("SST2285", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2285FoldNullCheckIntoConditionalAccessCodeFixProvider>("SST2285", source, target);
    }
}
