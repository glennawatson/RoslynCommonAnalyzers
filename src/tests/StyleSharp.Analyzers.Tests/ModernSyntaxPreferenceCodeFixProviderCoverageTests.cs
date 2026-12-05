// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the lambda and accessor preference fix when the reported shape cannot be simplified.</summary>
public class ModernSyntaxPreferenceCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a lambda diagnostic that is not on a lambda with explicit parameter types.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { System.Func<int> F = () => 1; }", "() => 1")]
    [Arguments("class C { System.Func<int, int> F = (x) => x; }", "(x) => x")]
    public Task StaleLambdaDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<ModernSyntaxPreferenceCodeFixProvider>("SST2218", source, target);

    /// <summary>Verifies the fix declines an accessor diagnostic that is not on a single-expression accessor.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { int P { get { M(); return 1; } } void M() { } }", "get")]
    [Arguments("class C { int P { get => 1; } }", "get")]
    [Arguments("class C { int P { get { throw null; } } }", "get")]
    public Task StaleAccessorDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<ModernSyntaxPreferenceCodeFixProvider>("SST2219", source, target);
}
