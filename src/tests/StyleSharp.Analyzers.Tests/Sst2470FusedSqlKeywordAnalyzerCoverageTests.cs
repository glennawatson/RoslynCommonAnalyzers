// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyFusedSql = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2470FusedSqlKeywordAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2470 strong keyword boundary scan.</summary>
public class Sst2470FusedSqlKeywordAnalyzerCoverageTests
{
    /// <summary>Checks a strong keyword embedded in a longer word is skipped before a bounded one is found.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EmbeddedKeywordThenBoundedKeywordIsReportedAsync() =>
        VerifyFusedSql.VerifyAnalyzerAsync("""
            class C
            {
                string M() => {|SST2470:"selecting name FROM t WHERE id" + "AND x = 1"|};
            }
            """);

    /// <summary>Checks a left literal whose only keyword is glued to a word on its left is not treated as SQL.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LeftBoundaryFailureIsCleanAsync() =>
        VerifyFusedSql.VerifyAnalyzerAsync("""
            class C
            {
                string M() => "xSELECT name" + "OR y";
            }
            """);

    /// <summary>Checks a left literal whose only keyword is glued to a word on its right is not treated as SQL.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RightBoundaryFailureIsCleanAsync() =>
        VerifyFusedSql.VerifyAnalyzerAsync("""
            class C
            {
                string M() => "SELECTED name" + "OR y";
            }
            """);

    /// <summary>Checks a trailing seam keyword that follows a word character is not a keyword.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TrailingKeywordInsideWordIsCleanAsync() =>
        VerifyFusedSql.VerifyAnalyzerAsync("""
            class C
            {
                string M() => "SELECT a FROM t, nonOR" + "x";
            }
            """);

    /// <summary>Checks a trailing seam keyword at the very start of the left literal is reported with the right word.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TrailingKeywordEndingTheLeftLiteralIsReportedAsync() =>
        VerifyFusedSql.VerifyAnalyzerAsync("""
            class C
            {
                string M() => {|SST2470:"SELECT a FROM" + "t"|};
                string BareKeyword() => {|SST2470:"WHERE" + "x"|};
                string DigitBoundary() => "SELECT1 a" + "OR b";
                string UnderscoreBoundary() => "SELECT_ a" + "OR b";
                string PunctuationBoundary() => {|SST2470:"SELECT! FROM" + "t"|};
            }
            """);
}
