// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1494RedundantDefaultArgumentAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the caller-info, null default, initializer and lambda branches of <see cref="Sst1494RedundantDefaultArgumentAnalyzer"/> (SST1494).</summary>
public class Sst1494RedundantDefaultArgumentAnalyzerCoverageTests
{
    /// <summary>Verifies an explicit value for each kind of caller-info parameter is not reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CallerInfoParametersAreNotReportedAsync() =>
        new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net80,
            TestCode = """
                using System.Runtime.CompilerServices;

                public class C
                {
                    public void Member(int x, [CallerMemberName] string name = "")
                    {
                    }

                    public void File(int x, [CallerFilePath] string path = "")
                    {
                    }

                    public void Line(int x, [CallerLineNumber] int line = 0)
                    {
                    }

                    public void Expression(int x, [CallerArgumentExpression("x")] string text = "")
                    {
                    }

                    public void Run()
                    {
                        Member(1, "");
                        File(1, "");
                        Line(1, 0);
                        Expression(1, "");
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);

    /// <summary>Verifies a null argument for a null default is reported, and a non-constant argument is not.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NullDefaultIsReportedAndNonConstantIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public void Nullable(int x, object value = null)
                {
                }

                public void Number(int x, int value = 0)
                {
                }

                public void Run(int variable)
                {
                    Nullable(1, {|SST1494:null|});
                    Number(1, variable);
                }
            }
            """);

    /// <summary>Verifies a redundant argument to a base constructor initializer is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConstructorInitializerArgumentIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class Parent
            {
                public Parent(int value = 0)
                {
                }
            }

            public class Child : Parent
            {
                public Child()
                    : base({|SST1494:0|})
                {
                }
            }
            """);

    /// <summary>Verifies a redundant argument is reported in an ordinary lambda and kept inside an expression tree.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LambdaAndExpressionTreeAreTreatedDifferentlyAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;
            using System.Linq.Expressions;

            public class C
            {
                public int Defaulted(int x, int y = 0) => x + y;

                public Func<int> Delegate() => () => Defaulted(1, {|SST1494:0|});

                public Expression<Func<int>> Tree() => () => Defaulted(1, 0);
            }
            """);
}
