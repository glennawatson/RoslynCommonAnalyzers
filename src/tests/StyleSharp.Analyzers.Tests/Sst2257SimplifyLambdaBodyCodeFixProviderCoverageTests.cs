// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2257 code fix when the lambda body is not a lone return.</summary>
public class Sst2257SimplifyLambdaBodyCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a lambda, or on a lambda whose block is not a single return.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { System.Func<int> F = () => { G(); return 1; }; static void G() { } }", "() => { G(); return 1; }")]
    [Arguments("class C { System.Action F = () => { }; }", "() => { }")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2257SimplifyLambdaBodyCodeFixProvider>("SST2257", source, target);
}
