// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2282 code fix when the diagnostic is not on a ReferenceEquals null test.</summary>
public class Sst2282ReferenceEqualsNullPatternCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a call, or on a call that is not a ReferenceEquals null test.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M() { N(); } void N() { } }", "N()")]
    [Arguments("class C { bool M(object o) => object.ReferenceEquals(o, o); }", "object.ReferenceEquals(o, o)")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2282ReferenceEqualsNullPatternCodeFixProvider>("SST2282", source, target);

    /// <summary>Verifies a non-primary operand is wrapped in parentheses before <c>is null</c>.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonPrimaryOperandIsParenthesizedAsync() =>
        CSharpCodeFixVerifier<Sst2282ReferenceEqualsNullPatternAnalyzer, Sst2282ReferenceEqualsNullPatternCodeFixProvider>.VerifyCodeFixAsync(
            "class C { bool M(string a, string b) => {|SST2282:object.ReferenceEquals(a ?? b, null)|}; }",
            "class C { bool M(string a, string b) => (a ?? b) is null; }");
}
