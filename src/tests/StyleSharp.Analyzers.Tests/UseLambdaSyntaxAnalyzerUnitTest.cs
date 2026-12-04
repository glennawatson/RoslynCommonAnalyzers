// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using VerifyLambdaSyntax = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    StyleSharp.Analyzers.Sst1130UseLambdaSyntaxAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Unit tests for the use-lambda-syntax rule (SST1130).</summary>
public class UseLambdaSyntaxAnalyzerUnitTest
{
    /// <summary>Verifies C# 2 code is not asked to use a lambda.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AnonymousMethodInCSharp2IsCleanAsync()
    {
        var test = new VerifyLambdaSyntax.Test
        {
            TestCode = """
                public delegate int Selector();

                public class C
                {
                    public Selector Create() { return delegate { return 1; }; }
                }
                """,
        };
        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var options = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, options.WithLanguageVersion(LanguageVersion.CSharp2));
        });
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies an anonymous delegate is reported (SST1130).</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AnonymousDelegateReportedAsync() =>
        VerifyLambdaSyntax.VerifyAnalyzerAsync(
            """
            using System;

            internal class C
            {
                private static Action<int> M() => {|SST1130:delegate|} (int x) { _ = x; };
            }
            """);

    /// <summary>Verifies a lambda expression is not flagged.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LambdaIsCleanAsync() =>
        VerifyLambdaSyntax.VerifyAnalyzerAsync(
            """
            using System;

            internal class C
            {
                private static Action<int> M() => x => { _ = x; };
            }
            """);
}
