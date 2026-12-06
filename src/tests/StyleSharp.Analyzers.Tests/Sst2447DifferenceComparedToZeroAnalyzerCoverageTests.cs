// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;

using VerifyDifference = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2447DifferenceComparedToZeroAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2447 operator rewriting and operand type filtering.</summary>
public class Sst2447DifferenceComparedToZeroAnalyzerCoverageTests
{
    /// <summary>Checks every comparison kind with the subtraction on either side is reported for integers.</summary>
    /// <param name="comparison">The comparison expression text.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("a - b > 0")]
    [Arguments("a - b >= 0")]
    [Arguments("a - b < 0")]
    [Arguments("a - b <= 0")]
    [Arguments("a - b == 0")]
    [Arguments("a - b != 0")]
    [Arguments("0 < a - b")]
    [Arguments("0 <= a - b")]
    [Arguments("0 > a - b")]
    [Arguments("0 >= a - b")]
    [Arguments("0 == a - b")]
    [Arguments("0 != a - b")]
    public Task IntegerDifferenceComparedToZeroIsReportedAsync(string comparison) =>
        VerifyDifference.VerifyAnalyzerAsync($$"""
            class C
            {
                bool M(int a, int b) => {|SST2447:{{comparison}}|};
            }
            """);

    /// <summary>Checks a difference of floating point or decimal values is not reported.</summary>
    /// <param name="type">The operand type.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("double")]
    [Arguments("decimal")]
    [Arguments("float")]
    public Task NonIntegralDifferenceIsCleanAsync(string type) =>
        VerifyDifference.VerifyAnalyzerAsync($$"""
            class C
            {
                bool M({{type}} a, {{type}} b) => a - b > 0;
            }
            """);

    /// <summary>Checks a difference of a user-defined type compared to zero is not reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserDefinedDifferenceIsCleanAsync() =>
        VerifyDifference.VerifyAnalyzerAsync("""
            struct Amount
            {
                public static Amount operator -(Amount left, Amount right) => left;

                public static bool operator >(Amount left, int right) => true;

                public static bool operator <(Amount left, int right) => false;
            }

            class C
            {
                bool M(Amount a, Amount b) => a - b > 0;
            }
            """);

    /// <summary>Checks the rewritten operator mirrors only when the subtraction is on the right.</summary>
    /// <param name="kind">The comparison kind.</param>
    /// <param name="subtractionOnLeft">Whether the subtraction is the left operand.</param>
    /// <param name="expected">The expected operator text.</param>
    /// <returns>The verification task.</returns>
    [Test]
    [Arguments(SyntaxKind.EqualsExpression, false, "==")]
    [Arguments(SyntaxKind.NotEqualsExpression, false, "!=")]
    [Arguments(SyntaxKind.LessThanExpression, false, ">")]
    [Arguments(SyntaxKind.GreaterThanOrEqualExpression, false, "<=")]
    [Arguments(SyntaxKind.LessThanOrEqualExpression, true, "<=")]
    public async Task RewrittenOperatorTextMirrorsWhenOperandsSwapAsync(SyntaxKind kind, bool subtractionOnLeft, string expected)
    {
        var actual = Sst2447DifferenceComparedToZeroAnalyzer.RewrittenOperatorText(kind, subtractionOnLeft);
        await Assert.That(actual).IsEqualTo(expected);
    }
}
