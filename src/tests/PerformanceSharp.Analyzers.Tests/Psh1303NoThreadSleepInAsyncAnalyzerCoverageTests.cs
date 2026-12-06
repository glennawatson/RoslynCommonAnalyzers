// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the enclosing-function walk in <see cref="Psh1303NoThreadSleepInAsyncAnalyzer"/>.</summary>
public class Psh1303NoThreadSleepInAsyncAnalyzerCoverageTests
{
    /// <summary>Verifies a node with no enclosing function is not inside an async function.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DetachedNodeIsNotInAnAsyncFunctionAsync()
    {
        var invocation = (InvocationExpressionSyntax)SyntaxFactory.ParseExpression("Thread.Sleep(1)");

        var result = Psh1303NoThreadSleepInAsyncAnalyzer.IsInAsyncFunction(invocation);

        await Assert.That(result).IsFalse();
    }

    /// <summary>Verifies the nearest enclosing function decides whether a call is in an async function.</summary>
    /// <param name="source">The member containing the call.</param>
    /// <param name="expected">Whether the nearest function is async.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("async void M() { Thread.Sleep(1); }", true)]
    [Arguments("void M() { Thread.Sleep(1); }", false)]
    [Arguments("void M() { System.Action a = async () => { Thread.Sleep(1); }; }", true)]
    [Arguments("async void M() { System.Action a = () => { Thread.Sleep(1); }; }", false)]
    [Arguments("void M() { async void Local() { Thread.Sleep(1); } }", true)]
    [Arguments("async void M() { void Local() { Thread.Sleep(1); } }", false)]
    public async Task NearestEnclosingFunctionDecidesAsync(string source, bool expected)
    {
        var root = SyntaxFactory.ParseCompilationUnit($"class C {{ {source} }}");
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

        var result = Psh1303NoThreadSleepInAsyncAnalyzer.IsInAsyncFunction(invocation!);

        await Assert.That(result).IsEqualTo(expected);
    }

    /// <summary>Verifies a compilation missing either the thread or the task type is not told to await a delay.</summary>
    /// <param name="frameworkTypes">The framework stand-ins the compilation declares.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("")]
    [Arguments("namespace System.Threading { public class Thread { public static void Sleep(int milliseconds) { } } }")]
    public async Task CompilationWithoutThreadOrTaskIsCleanAsync(string frameworkTypes)
    {
        var source = $"{frameworkTypes}\nclass C {{ async void M() {{ System.Threading.Thread.Sleep(1); }} }}";
        var diagnostics = await ReferencelessCompilationAnalysis.GetAnalyzerDiagnosticsAsync(new Psh1303NoThreadSleepInAsyncAnalyzer(), source);
        await Assert.That(diagnostics).IsEmpty();
    }
}
