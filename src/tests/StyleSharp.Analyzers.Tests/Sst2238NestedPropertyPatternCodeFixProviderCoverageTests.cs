// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2238 code fix when the reported subpattern cannot be flattened.</summary>
public class Sst2238NestedPropertyPatternCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on a flattenable nested property pattern.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { bool M(object x) => x is { A: { B: 1, C: 2 } }; }", "A: { B: 1, C: 2 }")]
    [Arguments("class C { bool M(object x) => x is { A: { B: 1 } y }; }", "A: { B: 1 } y")]
    [Arguments("class C { bool M(object x) => x is { A: 1 }; }", "A: 1")]
    [Arguments("class C { bool M(object x) => x is { A: D { B: 1 } }; }", "A: D { B: 1 }")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2238NestedPropertyPatternCodeFixProvider>("SST2238", source, target);
}
