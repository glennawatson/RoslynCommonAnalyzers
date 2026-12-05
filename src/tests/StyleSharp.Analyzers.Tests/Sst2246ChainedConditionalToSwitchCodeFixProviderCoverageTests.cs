// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2246 code fix when the diagnostic is not on the head of a conditional chain.</summary>
public class Sst2246ChainedConditionalToSwitchCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix registers nothing for a diagnostic that is not on a conditional, or on a conditional that heads no chain.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { int M(int x) => x == 1 ? 1 : 2; }", "x == 1 ? 1 : 2")]
    public Task StaleDiagnosticRegistersNoFixAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2246ChainedConditionalToSwitchCodeFixProvider>("SST2246", source, target);

    /// <summary>Verifies the fix-all edit leaves a diagnostic that is not on a conditional alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BatchEditLeavesNonConditionalAloneAsync() =>
        Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2246ChainedConditionalToSwitchCodeFixProvider>("SST2246", "class C { }", "class C");
}
