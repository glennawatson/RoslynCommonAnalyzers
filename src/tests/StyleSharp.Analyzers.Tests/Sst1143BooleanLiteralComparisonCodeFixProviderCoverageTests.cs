// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers literal placement, operator and negation grouping in the boolean-literal-comparison code fix.</summary>
public class Sst1143BooleanLiteralComparisonCodeFixProviderCoverageTests
{
    /// <summary>Verifies the comparison is simplified whichever side holds the literal.</summary>
    /// <param name="comparison">The comparison text.</param>
    /// <param name="expected">The expected simplified text.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("true == x", "x")]
    [Arguments("false == x", "!x")]
    [Arguments("x == true", "x")]
    [Arguments("x == false", "!x")]
    [Arguments("x != true", "!x")]
    [Arguments("x != false", "x")]
    [Arguments("true != x", "!x")]
    [Arguments("a + b == false", "!(a + b)")]
    [Arguments("(a + b) == false", "!(a + b)")]
    [Arguments("this.x == false", "!this.x")]
    public async Task ComparisonIsSimplifiedAsync(string comparison, string expected)
    {
        var binary = (BinaryExpressionSyntax)SyntaxFactory.ParseExpression(comparison);
        var simplified = Sst1143BooleanLiteralComparisonCodeFixProvider.Simplify(binary);
        await Assert.That(simplified.ToString()).IsEqualTo(expected);
    }
}
