// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the guard shapes <see cref="CompletionGuard"/> recognizes.</summary>
public class CompletionGuardCoverageTests
{
    /// <summary>Verifies which statement shapes prove the task is complete before a <c>Wait</c> call.</summary>
    /// <param name="body">The statements of a method, holding exactly one <c>Wait</c> call.</param>
    /// <param name="expected">Whether the wait is provably non-blocking.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("if (t.IsCompleted) { t.Wait(); }", true)]
    [Arguments("if ((t.IsCompleted)) t.Wait();", true)]
    [Arguments("if (t.IsCompletedSuccessfully) { t.Wait(); }", true)]
    [Arguments("if (!t.IsCompleted) { } else { t.Wait(); }", true)]
    [Arguments("if (t.IsCompleted) { } else { t.Wait(); }", false)]
    [Arguments("_ = t.IsCompleted ? t.Wait() : 0;", true)]
    [Arguments("_ = !t.IsCompleted ? 0 : t.Wait();", true)]
    [Arguments("_ = t.IsCompleted && t.Wait();", true)]
    [Arguments("_ = !t.IsCompleted || t.Wait();", true)]
    [Arguments("_ = t.IsCompleted || t.Wait();", false)]
    [Arguments("_ = other && t.IsCompleted && t.Wait();", true)]
    [Arguments("_ = x + t.Wait();", false)]
    [Arguments("_ = t.Wait() && t.IsCompleted;", false)]
    [Arguments("_ = t.Wait() ? 1 : 2;", false)]
    [Arguments("if (t.Wait()) { }", false)]
    [Arguments("if (!t.IsCompleted) { return; } t.Wait();", true)]
    [Arguments("if (!t.IsCompleted) return; t.Wait();", true)]
    [Arguments("if (!t.IsCompleted) { throw e; } t.Wait();", true)]
    [Arguments("while (true) { if (!t.IsCompleted) continue; t.Wait(); }", true)]
    [Arguments("while (true) { if (!t.IsCompleted) { break; } t.Wait(); }", true)]
    [Arguments("if (!t.IsCompleted) { } t.Wait();", false)]
    [Arguments("if (!t.IsCompleted) { Log(); } t.Wait();", false)]
    [Arguments("if (!t.IsCompleted) { return; } else { Log(); } t.Wait();", false)]
    [Arguments("await t; t.Wait();", true)]
    [Arguments("var r = await t; t.Wait();", true)]
    [Arguments("await t.ConfigureAwait(false); t.Wait();", true)]
    [Arguments("await other; t.Wait();", false)]
    [Arguments("var a = 1, b = 2; t.Wait();", false)]
    [Arguments("var a = Make(); t.Wait();", false)]
    [Arguments("Log(); t.Wait();", false)]
    [Arguments("if (u.IsCompleted) { t.Wait(); }", false)]
    [Arguments("if (t.Status == 0) { t.Wait(); }", false)]
    [Arguments("if (Check(t.IsCompleted)) { t.Wait(); }", false)]
    [Arguments("if (t.IsCompleted) { Action a = () => t.Wait(); }", false)]
    [Arguments("if (t.IsCompleted) { void Local() { t.Wait(); } }", false)]
    [Arguments("if (this.t.IsCompleted) { this.t.Wait(); }", true)]
    [Arguments("if (a.b.IsCompleted) { a.b.Wait(); }", true)]
    [Arguments("if (this.IsCompleted) { this.Wait(); }", true)]
    [Arguments("if (Load().IsCompleted) { Load().Wait(); }", false)]
    [Arguments("if (a[0].IsCompleted) { a[0].Wait(); }", false)]
    [Arguments("if (a?.b.IsCompleted) { a?.b.Wait(); }", false)]
    [Arguments("t.Wait();", false)]
    public async Task GuardShapesAreRecognizedAsync(string body, bool expected)
    {
        var root = SyntaxFactory.ParseCompilationUnit($"class C {{ async void M() {{ {body} }} }}");
        InvocationExpressionSyntax? wait = null;
        foreach (var node in root.DescendantNodes())
        {
            if (node is not InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Wait" } })
            {
                continue;
            }

            wait = (InvocationExpressionSyntax)node;
            break;
        }

        await Assert.That(wait).IsNotNull();

        var target = ((MemberAccessExpressionSyntax)wait!.Expression).Expression;

        await Assert.That(CompletionGuard.IsProvablyComplete(wait, target)).IsEqualTo(expected);
    }
}
