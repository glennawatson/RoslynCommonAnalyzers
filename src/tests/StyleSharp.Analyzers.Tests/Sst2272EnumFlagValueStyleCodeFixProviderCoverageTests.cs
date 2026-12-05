// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2272 code fix when the diagnostic carries no replacement or is not on an enum member value.</summary>
public class Sst2272EnumFlagValueStyleCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic with no replacement text, outside an enum member, or on a member without a value.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("enum E { A = 1 }", "A = 1")]
    [Arguments("enum E { A }", "A")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2272EnumFlagValueStyleCodeFixProvider>("SST2272", source, target);

    /// <summary>Verifies the fix declines a diagnostic that carries replacement text but sits outside any enum member.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ReplacementOutsideEnumMemberIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixWithPropertiesAsync<Sst2272EnumFlagValueStyleCodeFixProvider>(
            "SST2272",
            "class C { }",
            "class C",
            Sst2272EnumFlagValueStyleAnalyzer.ReplacementKey,
            "1 << 2");
}
