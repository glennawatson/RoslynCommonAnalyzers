// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2261 code fix when the reported disjunction is not an exclusive-or.</summary>
public class Sst2261UseExclusiveOrCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a disjunction, or on a disjunction that is not an exclusive-or.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { bool M(bool a, bool b) => a || b; }", "a || b")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2261UseExclusiveOrCodeFixProvider>("SST2261", source, target);
}
