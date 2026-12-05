// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2250 code fix when the declaration has no assignment to join.</summary>
public class Sst2250JoinDeclarationAndAssignmentCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a local declaration, or on a declaration with nothing to join.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M() { int x; } }", "int x;")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2250JoinDeclarationAndAssignmentCodeFixProvider>("SST2250", source, target);
}
