// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2201 code fix when the reported switch cannot become a switch expression.</summary>
public class Sst2201PreferSwitchExpressionCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix registers nothing for a diagnostic that is not on a switch statement.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOutsideSwitchRegistersNoFixAsync() =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2201PreferSwitchExpressionCodeFixProvider>("SST2201", "class C { }", "class C");

    /// <summary>Verifies the fix-all edit leaves a switch alone when its sections are not all returns or throws.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { void M(int x) { switch (x) { case 1: System.Console.Write(1); break; } } }", "switch (x) { case 1: System.Console.Write(1); break; }")]
    [Arguments(
        "class C { int M(int x) { switch (x) { case 1: if (x > 0) { return 1; } break; default: return 2; } return 0; } }",
        "switch (x) { case 1: if (x > 0) { return 1; } break; default: return 2; }")]
    public Task NonCandidateSwitchIsLeftAloneByFixAllAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2201PreferSwitchExpressionCodeFixProvider>("SST2201", source, target);
}
