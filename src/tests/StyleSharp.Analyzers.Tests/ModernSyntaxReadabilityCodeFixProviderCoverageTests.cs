// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the readability fix when a diagnostic no longer sits on the shape its rule reports.</summary>
public class ModernSyntaxReadabilityCodeFixProviderCoverageTests
{
    /// <summary>Verifies each rule's fix declines a diagnostic placed on a declaration instead of the reported shape.</summary>
    /// <param name="id">The diagnostic identifier.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("SST2212")]
    [Arguments("SST2213")]
    [Arguments("SST2214")]
    [Arguments("SST2215")]
    [Arguments("SST2216")]
    [Arguments("SST2217")]
    public Task DiagnosticOffTheReportedShapeIsDeclinedAsync(string id) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<ModernSyntaxReadabilityCodeFixProvider>(id, "class C { }", "class C");

    /// <summary>Verifies the declaration shapes the deconstruction and swap fixes need are checked before they are offered.</summary>
    /// <param name="id">The diagnostic identifier.</param>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("SST2214", "class C { void M(int a, int b) { var t = (a, b); } }", "var t = (a, b);")]
    [Arguments("SST2214", "class C { void M(int a, int b) { var t = (a, b); var x = t.Item1; } }", "var t = (a, b);")]
    [Arguments("SST2215", "class C { void M(int a, int b) { var t = a; a = b; } }", "var t = a;")]
    [Arguments("SST2215", "class C { void M(int a, int b) { var t = M2(); a = b; b = t; } int M2() => 1; }", "var t = M2();")]
    public Task IncompleteLocalPatternIsDeclinedAsync(string id, string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<ModernSyntaxReadabilityCodeFixProvider>(id, source, target);
}
