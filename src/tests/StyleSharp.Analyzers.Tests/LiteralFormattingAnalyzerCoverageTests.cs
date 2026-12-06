// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using VerifyLiteralFormatting = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.LiteralFormattingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the digit-grouping and suffix checks of <see cref="LiteralFormattingAnalyzer"/>.</summary>
public class LiteralFormattingAnalyzerCoverageTests
{
    /// <summary>Verifies a decimal literal whose last group is the wrong width is reported as irregular.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ShortFinalGroupIsReportedAsync() => VerifyLiteralFormatting.VerifyAnalyzerAsync(
            """
            public class C
            {
                public const int Value = {|SST1119:1_000_00|};
            }
            """);

    /// <summary>Verifies a binary literal grouped in threes is reported because binary groups must be two or four wide.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BinaryGroupOfThreeIsReportedAsync() => VerifyLiteralFormatting.VerifyAnalyzerAsync(
            """
            public class C
            {
                public const int Value = {|SST1119:0b1_000|};
            }
            """);

    /// <summary>Verifies regular hexadecimal and binary groups, and floating-point literals with separators, are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RegularGroupingAndFloatingPointLiteralsAreCleanAsync() => VerifyLiteralFormatting.VerifyAnalyzerAsync(
            """
            public class C
            {
                public const int Hex = 0xAB_CD;

                public const int UpperHex = 0X1a_2F;

                public const uint HexSuffix = 0x12_34U;

                public const int Binary = 0b1_0000;

                public const int UpperBinary = 0B10_01;

                public const int LeadingZeroDecimal = 0_123;

                public const double Fraction = 1_000.5;

                public const double Exponent = 1_0e3;
            }
            """);

    /// <summary>Verifies long literals with a floating-point or decimal suffix are not asked to use separators.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LongFloatingPointLiteralsAreCleanAsync() => VerifyLiteralFormatting.VerifyAnalyzerAsync(
            """
            public class C
            {
                public const float Single = 100000f;

                public const decimal Money = 100000m;

                public const double Fraction = 100000.5;
            }
            """);

    /// <summary>Verifies an incomplete two-character numeric literal with a trailing underscore is reported as irregular.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MalformedShortSeparatorLiteralIsReportedAsync() =>
        new VerifyLiteralFormatting.Test { CompilerDiagnostics = CompilerDiagnostics.None, TestCode = "public class C { public int Value = {|SST1119:0_|}; }" }
            .RunAsync(CancellationToken.None);
}
