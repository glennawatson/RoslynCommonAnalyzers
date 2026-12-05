// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="AwaitExpressionRewrite"/> parenthesis decisions.</summary>
public class AwaitExpressionRewriteCoverageTests
{
    /// <summary>Verifies the receiver of a conditional access needs parentheses but the access chain does not.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConditionalAccessReceiverNeedsParenthesesAsync()
    {
        var access = (ConditionalAccessExpressionSyntax)SyntaxFactory.ParseExpression("a?.b");
        await Assert.That(AwaitExpressionRewrite.NeedsParenthesesAfterAwait(access.Expression)).IsTrue();
        await Assert.That(AwaitExpressionRewrite.NeedsParenthesesAfterAwait(access.WhenNotNull)).IsFalse();
    }

    /// <summary>Verifies the operand of a postfix operator needs parentheses.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task PostfixOperandNeedsParenthesesAsync()
    {
        var postfix = (PostfixUnaryExpressionSyntax)SyntaxFactory.ParseExpression("a!");
        await Assert.That(AwaitExpressionRewrite.NeedsParenthesesAfterAwait(postfix.Operand)).IsTrue();
    }
}
