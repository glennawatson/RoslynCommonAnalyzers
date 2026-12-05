// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2269 code fix when the reported expression is not a condition it can flip.</summary>
public class Sst2269ConditionalConditionParenthesesCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a conditional, on a branch rather than the condition, or on a parenthesized compound condition.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { int M(bool a) => a ? 1 : 2; }", "1")]
    [Arguments("class C { int M(bool a, bool b) => (a && b) ? 1 : 2; }", "(a && b)")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2269ConditionalConditionParenthesesCodeFixProvider>("SST2269", source, target);
}
