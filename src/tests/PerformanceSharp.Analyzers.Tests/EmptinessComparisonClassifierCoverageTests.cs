// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the comparisons <see cref="EmptinessComparisonClassifier"/> declines to classify.</summary>
public class EmptinessComparisonClassifierCoverageTests
{
    /// <summary>Verifies a comparison that does not test for emptiness is not classified, whichever side the count is on.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnrecognizedComparisonsAreNotClassifiedAsync()
    {
        var countOnLeft = (BinaryExpressionSyntax)SyntaxFactory.ParseExpression("xs.Count() == 1");
        var countOnRight = (BinaryExpressionSyntax)SyntaxFactory.ParseExpression("1 == xs.Count()");
        var noLiteral = (BinaryExpressionSyntax)SyntaxFactory.ParseExpression("xs.Count() > other");
        var noCount = (BinaryExpressionSyntax)SyntaxFactory.ParseExpression("xs.Count() > 0");

        var left = EmptinessComparisonClassifier.Classify(countOnLeft, (InvocationExpressionSyntax)countOnLeft.Left, null);
        var right = EmptinessComparisonClassifier.Classify(countOnRight, null, (InvocationExpressionSyntax)countOnRight.Right);
        var none = EmptinessComparisonClassifier.Classify(noLiteral, (InvocationExpressionSyntax)noLiteral.Left, null);
        var neither = EmptinessComparisonClassifier.Classify<InvocationExpressionSyntax>(noCount, null, null);

        await Assert.That(left.HasValue).IsFalse();
        await Assert.That(right.HasValue).IsFalse();
        await Assert.That(none.HasValue).IsFalse();
        await Assert.That(neither.HasValue).IsFalse();
    }
}
