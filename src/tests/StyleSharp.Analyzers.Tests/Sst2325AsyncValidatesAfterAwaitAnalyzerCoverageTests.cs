// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

using VerifyAfterAwait = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2325AsyncValidatesAfterAwaitAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2325 name resolution of throw helpers and exception types.</summary>
public class Sst2325AsyncValidatesAfterAwaitAnalyzerCoverageTests
{
    /// <summary>Checks a namespace-qualified throw helper after an await is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task QualifiedThrowHelperIsReportedAsync() =>
        RunAsync("""
            using System.Threading.Tasks;

            class C
            {
                async Task M(string value)
                {
                    await Task.Delay(1);
                    {|SST2325:System.ArgumentNullException.ThrowIfNull(value)|};
                }
            }
            """);

    /// <summary>Checks a generic exception type and a call-result receiver are not argument guards.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnnamedGuardShapesAreCleanAsync() =>
        RunAsync("""
            using System;
            using System.Threading.Tasks;

            class Boxed<T> : Exception
            {
            }

            class Checker
            {
                public void ThrowIfBad(string value)
                {
                }

                public static void ThrowIfMissing(string value)
                {
                }
            }

            static class ArgumentGuard
            {
                public static void ThrowIfMissing(string value)
                {
                }
            }

            class C
            {
                async Task M(string value)
                {
                    await Task.Delay(1);
                    if (value == null)
                    {
                        throw new Boxed<int>();
                    }

                    if (value.Length == 0)
                    {
                        throw new InvalidOperationException();
                    }

                    Make().ThrowIfBad(value);
                    Checker.ThrowIfMissing(value);
                    ArgumentGuard.ThrowIfMissing(value);
                }

                static Checker Make() => new Checker();
            }
            """);

    /// <summary>Checks that a two-way branch and an ordinary assignment are not argument guards.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TwoWayBranchAndAssignmentAreCleanAsync() =>
        RunAsync("""
            using System;
            using System.Threading.Tasks;

            class C
            {
                async Task M(string value)
                {
                    await Task.Delay(1);
                    if (value.Length > 10)
                    {
                        throw new ArgumentException(nameof(value));
                    }
                    else
                    {
                        Console.WriteLine(value);
                    }

                    _ = value.Length;
                }
            }
            """);

    /// <summary>Runs the verifier against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyAfterAwait.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, };

        await test.RunAsync(CancellationToken.None);
    }
}
