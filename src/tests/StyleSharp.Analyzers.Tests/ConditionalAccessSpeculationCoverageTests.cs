// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="ConditionalAccessSpeculation"/>.</summary>
public class ConditionalAccessSpeculationCoverageTests
{
    /// <summary>Verifies which expressions are reached through a conditional access.</summary>
    /// <param name="text">A conditional access whose right-hand part is inspected.</param>
    /// <param name="expected">Whether the right-hand part is reached through the conditional access.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("a?.b", true)]
    [Arguments("a?[0]", true)]
    [Arguments("a?.b.c", true)]
    [Arguments("a?.b[0].c", true)]
    [Arguments("a?.b().c", true)]
    [Arguments("a?.b!.c", true)]
    [Arguments("a?.b.c()", true)]
    public async Task ConditionalBindingIsDetectedAsync(string text, bool expected)
    {
        var access = (ConditionalAccessExpressionSyntax)SyntaxFactory.ParseExpression(text);

        await Assert.That(ConditionalAccessSpeculation.ReachedThroughConditionalAccess(access.WhenNotNull)).IsEqualTo(expected);
    }

    /// <summary>Verifies expressions with no conditional binding are not reached through a conditional access.</summary>
    /// <param name="text">The expression text.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("a.b")]
    [Arguments("a[0]")]
    [Arguments("a.b()")]
    [Arguments("a!.b")]
    [Arguments("(a).b")]
    [Arguments("(a?.b).c")]
    [Arguments("a")]
    [Arguments("1 + 2")]
    public async Task PlainExpressionIsNotConditionalAsync(string text)
    {
        var expression = SyntaxFactory.ParseExpression(text);

        await Assert.That(ConditionalAccessSpeculation.ReachedThroughConditionalAccess(expression)).IsFalse();
    }

    /// <summary>Verifies a missing expression is not reached through a conditional access.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NullExpressionIsNotConditionalAsync() =>
        await Assert.That(ConditionalAccessSpeculation.ReachedThroughConditionalAccess(null)).IsFalse();
}
