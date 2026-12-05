// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyForOverWhile = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2287UseForOverWhileAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the step and counter-write shapes recognised by <c>WhileLoopCounter</c> through SST2287.</summary>
public class WhileLoopCounterCoverageTests
{
    /// <summary>Verifies a body whose last statement does not step the counter is left alone.</summary>
    /// <param name="last">The last statement of the loop body.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("Foo();")]
    [Arguments("if (n > 0) { Foo(); }")]
    [Arguments("i *= 2;")]
    [Arguments("n++;")]
    [Arguments("i += i;")]
    [Arguments("this.Field++;")]
    [Arguments("i = 5;")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NonSteppingLastStatementIsCleanAsync(string last) =>
        VerifyForOverWhile.VerifyAnalyzerAsync(
            $$"""
            class C
            {
                public int Field;

                void Foo() { }

                void M(int n)
                {
                    int i = 0;
                    while (i < n)
                    {
                        Foo();
                        {{last}}
                    }
                }
            }
            """);

    /// <summary>Verifies the decrement, prefix and subtract-assignment steps are all recognised.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EveryStepFormIsReportedAsync() => VerifyForOverWhile.VerifyAnalyzerAsync(
            """
            class C
            {
                void Foo() { }

                void M(int n)
                {
                    int i = 10;
                    {|SST2287:while (i > 0)|}
                    {
                        Foo();
                        i--;
                    }

                    int j = 0;
                    {|SST2287:while (j < n)|}
                    {
                        Foo();
                        ++j;
                    }

                    int k = 10;
                    {|SST2287:while (k > 0)|}
                    {
                        Foo();
                        k -= 1;
                    }
                }
            }
            """);

    /// <summary>Verifies a tuple assignment that does not touch the counter does not block the fold.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnrelatedTupleAssignmentIsReportedAsync() => VerifyForOverWhile.VerifyAnalyzerAsync(
            """
            class C
            {
                public int A;
                public int B;

                void M(int n)
                {
                    int i = 0;
                    {|SST2287:while (i < n)|}
                    {
                        (A, B) = (1, 2);
                        i++;
                    }
                }
            }
            """);

    /// <summary>Verifies a loop preceded by unrelated statements still finds its declaration.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LoopAfterOtherStatementsIsReportedAsync() => VerifyForOverWhile.VerifyAnalyzerAsync(
            """
            class C
            {
                void Foo() { }

                void M(int n)
                {
                    Foo();
                    int i = 0;
                    {|SST2287:while (i < n)|}
                    {
                        Foo();
                        i++;
                    }
                }
            }
            """);

    /// <summary>Verifies a loop that is the first statement of its block has no declaration above it.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LoopAsFirstStatementIsCleanAsync() => VerifyForOverWhile.VerifyAnalyzerAsync(
            """
            class C
            {
                void Foo() { }

                void M(int n)
                {
                    while (n < 3)
                    {
                        Foo();
                        n++;
                    }
                }
            }
            """);
}
