// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the parameter modifiers <see cref="CancellationTokenScope"/> accepts.</summary>
public class CancellationTokenScopeCoverageTests
{
    /// <summary>Verifies a token parameter is found only when it can be handed to another call by value.</summary>
    /// <param name="parameter">The parameter declaration of the enclosing method.</param>
    /// <param name="expected">Whether the parameter should be found.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("CancellationToken token", true)]
    [Arguments("System.Threading.CancellationToken token", true)]
    [Arguments("in CancellationToken token", false)]
    [Arguments("ref CancellationToken token", false)]
    [Arguments("out CancellationToken token", false)]
    [Arguments("scoped CancellationToken token", true)]
    [Arguments("int token", false)]
    [Arguments("CancellationToken? token", false)]
    public async Task OnlyByValueTokenParametersAreFoundAsync(string parameter, bool expected)
    {
        var root = SyntaxFactory.ParseCompilationUnit($"class C {{ void M({parameter}) {{ Work(); }} }}");
        InvocationExpressionSyntax? invocation = null;
        foreach (var node in root.DescendantNodes())
        {
            if (node is not InvocationExpressionSyntax found)
            {
                continue;
            }

            invocation = found;
            break;
        }

        await Assert.That(invocation).IsNotNull();

        var result = CancellationTokenScope.TryFindInScope(invocation!);

        await Assert.That(result is not null).IsEqualTo(expected);
    }

    /// <summary>Verifies a node with no enclosing member cannot use the instance.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DetachedNodeCannotUseTheInstanceAsync()
    {
        var invocation = SyntaxFactory.ParseExpression("Work()");

        var result = CancellationTokenScope.CanUseInstance(invocation, canCaptureInstance: true);

        await Assert.That(result).IsFalse();
    }
}
