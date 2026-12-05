// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2283 code fix when the if statement is not a null guard that can fold.</summary>
public class Sst2283FoldGuardIntoAssignedValueCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside an if statement, or on an if statement that guards nothing foldable.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M(object o) { if (o == null) { } } }", "if (o == null) { }")]
    [Arguments("class C { void M(object o) { if (o == null) { M(o); } } }", "if (o == null) { M(o); }")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2283FoldGuardIntoAssignedValueCodeFixProvider>("SST2283", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2283FoldGuardIntoAssignedValueCodeFixProvider>("SST2283", source, target);
    }
}
