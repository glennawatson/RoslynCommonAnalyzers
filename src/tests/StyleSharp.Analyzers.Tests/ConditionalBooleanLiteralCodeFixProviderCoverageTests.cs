// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic and negation paths of the conditional-boolean-literal code fix.</summary>
public class ConditionalBooleanLiteralCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not on a conditional offers no fix.</summary>
    /// <returns>The assertion task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOnAnotherNodeOffersNoFixAsync() =>
        StaleDiagnosticCodeFixHarness.AssertNoFixAsync<ConditionalBooleanLiteralCodeFixProvider>("class C { int x; }", "SST1196", "int x");

    /// <summary>Verifies each condition shape is negated with the right grouping.</summary>
    /// <param name="conditional">The conditional expression.</param>
    /// <param name="expected">The expected replacement expression.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("a ? true : false", "a")]
    [Arguments("a ? false : true", "!a")]
    [Arguments("!a ? false : true", "a")]
    [Arguments("this.a ? false : true", "!this.a")]
    [Arguments("N() ? false : true", "!N()")]
    [Arguments("(a) ? false : true", "!(a)")]
    [Arguments("a == b ? false : true", "!(a == b)")]
    public async Task ConditionIsNegatedAsync(string conditional, string expected)
    {
        var source = $"class C {{ bool a; bool N() => a; bool M(bool b) => {conditional}; }}";
        var fixedText = await StaleDiagnosticCodeFixHarness.ApplyAsync<ConditionalBooleanLiteralCodeFixProvider>(source, "SST1196", conditional);
        await Assert.That(fixedText.Contains($"=> {expected};", StringComparison.Ordinal)).IsTrue();
    }
}
