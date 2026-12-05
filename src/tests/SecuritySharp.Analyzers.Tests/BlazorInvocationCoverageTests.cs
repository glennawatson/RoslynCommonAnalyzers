// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="BlazorInvocation"/>.</summary>
public class BlazorInvocationCoverageTests
{
    /// <summary>The parameter every lookup asks for.</summary>
    private const string ParameterName = "second";

    /// <summary>Verifies the argument lookup honours names before positions.</summary>
    /// <param name="call">The invocation text.</param>
    /// <param name="position">The parameter's position.</param>
    /// <param name="expected">The expected argument text, or an empty string when none is identified.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("M(1, 2)", 1, "2")]
    [Arguments("M(1, second: 2)", 1, "2")]
    [Arguments("M(second: 2, first: 1)", 1, "2")]
    [Arguments("M(first: 1, 2)", 1, "")]
    [Arguments("M(1, other: 2)", 1, "")]
    [Arguments("M(1)", 1, "")]
    [Arguments("M()", 0, "")]
    public async Task ArgumentLookupHonoursNamesBeforePositionAsync(string call, int position, string expected)
    {
        var invocation = (InvocationExpressionSyntax)SyntaxFactory.ParseExpression(call);

        var argument = BlazorInvocation.GetArgument(invocation.ArgumentList, ParameterName, position);

        await Assert.That(argument?.ToString() ?? string.Empty).IsEqualTo(expected);
    }
}
