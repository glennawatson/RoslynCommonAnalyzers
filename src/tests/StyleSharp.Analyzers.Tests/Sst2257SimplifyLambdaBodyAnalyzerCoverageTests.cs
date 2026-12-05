// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2257SimplifyLambdaBodyAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the lambda forms handled by <see cref="Sst2257SimplifyLambdaBodyAnalyzer"/> (SST2257).</summary>
public class Sst2257SimplifyLambdaBodyAnalyzerCoverageTests
{
    /// <summary>Verifies a parenthesized lambda with a single return is reported and a bare return or two statements are not.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ParenthesizedLambdaBodiesAreClassifiedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public Func<int, int, int> Single() => (a, b) {|SST2257:=>|} { return a + b; };

                public Action<int> Bare() => (a) => { return; };

                public Func<int, int> Two() => (a) =>
                {
                    var b = a;
                    return b;
                };
            }
            """);
}
