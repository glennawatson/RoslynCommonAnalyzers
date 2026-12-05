// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic and parenthesising paths of the merge-nested-if code fix.</summary>
public class Sst2013MergeNestedIfCodeFixProviderCoverageTests
{
    /// <summary>The identifier of the rule the code fix handles.</summary>
    private const string RuleId = "SST2013";

    /// <summary>Verifies a diagnostic that is not on an if statement offers no fix.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOnAnotherNodeOffersNoFixAsync() => StaleDiagnosticCodeFixHarness.AssertNoFixAsync<Sst2013MergeNestedIfCodeFixProvider>("class C { int x; }", RuleId, "int x");

    /// <summary>Verifies a condition that binds looser than the conjunction is parenthesised when merged.</summary>
    /// <param name="outerCondition">The outer if condition.</param>
    /// <param name="expected">The expected merged condition text.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("a ? b : c", "(a ? b : c) && b")]
    [Arguments("a = c", "(a = c) && b")]
    [Arguments("n ?? c", "(n ?? c) && b")]
    [Arguments("a || c", "(a || c) && b")]
    public async Task LooseOperandIsParenthesisedAsync(string outerCondition, string expected)
    {
        var source = $"class C {{ void M(bool a, bool b, bool c, bool? n) {{ if ({outerCondition}) {{ if (b) {{ M(a, b, c, n); }} }} }} }}";
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyAsync<Sst2013MergeNestedIfCodeFixProvider>(source, RuleId, "if (");
        await Assert.That(fixedText.Contains(expected, StringComparison.Ordinal)).IsTrue();
    }

    /// <summary>Verifies a switch expression condition is parenthesised when merged.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task SwitchExpressionOperandIsParenthesisedAsync()
    {
        const string Source = "class C { void M(bool a, bool b) { if (a switch { _ => true }) { if (b) { M(a, b); } } } }";
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyAsync<Sst2013MergeNestedIfCodeFixProvider>(Source, RuleId, "if (");
        await Assert.That(fixedText.Contains("(a switch { _ => true }) && b", StringComparison.Ordinal)).IsTrue();
    }

    /// <summary>Verifies the inner condition is also parenthesised, and a conjunction inner condition is folded left.</summary>
    /// <param name="innerCondition">The inner if condition.</param>
    /// <param name="expected">The expected merged condition text.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("c || b", "a && (c || b)")]
    [Arguments("c && b", "a && c && b")]
    public async Task InnerConditionIsJoinedAsync(string innerCondition, string expected)
    {
        var source = $"class C {{ void M(bool a, bool b, bool c) {{ if (a) {{ if ({innerCondition}) {{ M(a, b, c); }} }} }} }}";
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyAsync<Sst2013MergeNestedIfCodeFixProvider>(source, RuleId, "if (a)");
        await Assert.That(fixedText.Contains(expected, StringComparison.Ordinal)).IsTrue();
    }
}
