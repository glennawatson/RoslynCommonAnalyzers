// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1425PrimaryConstructorParameterMutationAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the parameter binding checks of <see cref="Sst1425PrimaryConstructorParameterMutationAnalyzer"/> (SST1425).</summary>
public class Sst1425PrimaryConstructorParameterMutationAnalyzerCoverageTests
{
    /// <summary>Verifies mutating a method parameter that shadows a primary-constructor parameter is clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ShadowingMethodParameterMutationIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C(int x)
            {
                public int Read() => x;

                public void M(int x)
                {
                    Func<int, int> lambda = x => x = 3;
                    _ = lambda(x);
                    x++;
                    x = 2;
                }
            }

            public struct S(int x)
            {
                public void M()
                {
                    {|SST1425:x|} = 2;
                }
            }
            """);

    /// <summary>Verifies mutating a record primary-constructor parameter is not reported by this rule.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RecordParameterMutationIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public record R(int X)
            {
                public int X { get; set; } = X;

                public void M()
                {
                    X = 2;
                }
            }
            """);

    /// <summary>Verifies a mutation of a primary-constructor parameter is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PrimaryConstructorParameterMutationIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C(int x)
            {
                public void M()
                {
                    {|SST1425:x|}++;
                }
            }
            """);
}
