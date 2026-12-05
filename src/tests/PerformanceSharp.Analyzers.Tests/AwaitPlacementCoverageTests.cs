// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="AwaitPlacement"/> on nodes with no enclosing member.</summary>
public class AwaitPlacementCoverageTests
{
    /// <summary>Verifies a detached expression with no ancestors is a legal place for await.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DetachedExpressionIsLegalAsync()
    {
        var expression = SyntaxFactory.ParseExpression("a");
        await Assert.That(AwaitPlacement.IsLegalAt(expression)).IsTrue();
    }
}
