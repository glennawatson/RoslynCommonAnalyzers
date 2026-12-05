// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyIsNot = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2008IsNotPatternAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for parenthesized patterns in <see cref="Sst2008IsNotPatternAnalyzer"/>.</summary>
public class Sst2008IsNotPatternAnalyzerCoverageTests
{
    /// <summary>Verifies a negated parenthesized type pattern is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ParenthesizedTypePatternIsReportedAsync() => VerifyIsNot.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public bool M(object o) => {|SST2008:!(o is (string))|};
            }
            """);

    /// <summary>Verifies a negated parenthesized <c>var</c> pattern is left alone because it accepts every value.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ParenthesizedVarPatternIsCleanAsync() => VerifyIsNot.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public bool M(object o) => !(o is (var _));
            }
            """);
}
