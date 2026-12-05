// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1480 code fix when the reported creation is not a discarded statement.</summary>
public class Sst1480ExceptionNeverThrownCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a creation that is assigned, and a diagnostic that is not on a creation.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M() { var e = new System.Exception(); } }", "new System.Exception()")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1480ExceptionNeverThrownCodeFixProvider>("SST1480", source, target);
}
