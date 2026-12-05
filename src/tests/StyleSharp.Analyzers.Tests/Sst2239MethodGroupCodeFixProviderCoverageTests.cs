// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2239 code fix when the diagnostic is not on a lambda that only calls a method.</summary>
public class Sst2239MethodGroupCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on a lambda, or on a lambda whose body is not a call.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { System.Func<int, int> F = x => x; }", "x => x")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2239MethodGroupCodeFixProvider>("SST2239", source, target);
}
