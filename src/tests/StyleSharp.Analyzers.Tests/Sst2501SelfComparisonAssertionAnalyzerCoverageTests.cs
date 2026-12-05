// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using VerifySelfComparison = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2501SelfComparisonAssertionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the operand shapes treated as unstable by <see cref="Sst2501SelfComparisonAssertionAnalyzer"/>.</summary>
public class Sst2501SelfComparisonAssertionAnalyzerCoverageTests
{
    /// <summary>Minimal xUnit <c>Assert</c> and <c>[Fact]</c> stubs appended to a test source so it compiles in isolation.</summary>
    private const string XUnitStub = """

                                     namespace Xunit
                                     {
                                         using System;
                                         public sealed class FactAttribute : Attribute { }
                                         public static class Assert
                                         {
                                             public static void Equal<T>(T expected, T actual) { }
                                         }
                                     }
                                     """;

    /// <summary>Verifies a side-effect-free prefix operator is still a self comparison.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PrefixMinusSelfComparisonIsReportedAsync() => RunAsync(
            $$"""
            using Xunit;

            public class Tests
            {
                [Fact]
                public void M(int x)
                {
                    {|SST2501:Assert.Equal(-x, -x)|};
                }
            }
            {{XUnitStub}}
            """);

    /// <summary>Verifies operands that mutate state, or capture a closure, are not treated as a self comparison.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task VolatileOperandsAreCleanAsync() => RunAsync(
            $$"""
            using System;
            using System.Linq;
            using Xunit;

            public class Tests
            {
                [Fact]
                public void M(int x, int[] a)
                {
                    Assert.Equal(++x, ++x);
                    Assert.Equal(--x, --x);
                    Assert.Equal(x++, x++);
                    Assert.Equal(x--, x--);
                    Assert.Equal((Func<int>)(() => 1), (Func<int>)(() => 1));
                    Assert.Equal((Func<int>)delegate { return 1; }, (Func<int>)delegate { return 1; });
                    Assert.Equal(from i in a select i, from i in a select i);
                }
            }
            {{XUnitStub}}
            """);

    /// <summary>Runs the analyzer against the .NET 9 reference set.</summary>
    /// <param name="source">The source with any diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifySelfComparison.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
