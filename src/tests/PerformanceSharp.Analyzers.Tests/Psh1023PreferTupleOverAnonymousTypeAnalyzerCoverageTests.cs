// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1023PreferTupleOverAnonymousTypeAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the language, framework and member-shape gates in <see cref="Psh1023PreferTupleOverAnonymousTypeAnalyzer"/>.</summary>
public class Psh1023PreferTupleOverAnonymousTypeAnalyzerCoverageTests
{
    /// <summary>Verifies an anonymous type whose unnamed member is not a simple name is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnnamedMemberThatIsNotASimpleNameIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public static int Compute() => 1;

                public int M()
                {
                    var pair = new { First = 1, {|CS0746:Compute()|} };
                    return pair.First;
                }
            }
            """);

    /// <summary>Verifies a project parsed before C# 7 has no tuples to suggest.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task PreCSharp7ProjectIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       public class C
                       {
                           public int M()
                           {
                               var pair = new { First = 1, Second = 2 };
                               return pair.First;
                           }
                       }
                       """,
        };
        test.SolutionTransforms.Add(static (solution, projectId) =>
            solution.WithProjectParseOptions(projectId, new CSharpParseOptions(LanguageVersion.CSharp6)));

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a framework without <c>ValueTuple</c> is not told to use tuples.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FrameworkWithoutValueTupleIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net462,
            TestCode = """
                       public class C
                       {
                           public int M()
                           {
                               var pair = new { First = 1, Second = 2 };
                               return pair.First;
                           }
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
