// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1466 code fix when the diagnostic is not on a removable case label.</summary>
public class Sst1466RemoveCaseBesideDefaultCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on a switch label, or is on the default label itself.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M(int x) { switch (x) { case 1: default: break; } } }", "default:")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1466RemoveCaseBesideDefaultCodeFixProvider>("SST1466", source, target);
}
