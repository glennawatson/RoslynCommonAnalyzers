// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyLiteralSuffix = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1139UseLiteralSuffixAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for every suffix kind and the bail-out shapes of <see cref="Sst1139UseLiteralSuffixAnalyzer"/>.</summary>
public class Sst1139UseLiteralSuffixAnalyzerCoverageTests
{
    /// <summary>Verifies a cast of a numeric literal to each suffixed type is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EverySuffixedTypeIsReportedAsync() => VerifyLiteralSuffix.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void M()
                {
                    _ = {|SST1139:(long)5|};
                    _ = {|SST1139:(ulong)5|};
                    _ = {|SST1139:(uint)5|};
                    _ = {|SST1139:(float)5|};
                    _ = {|SST1139:(double)5|};
                    _ = {|SST1139:(decimal)5|};
                    _ = {|SST1139:(ulong)(5)|};
                    _ = {|SST1139:(long)0x10|};
                }
            }
            """);

    /// <summary>Verifies casts that a suffix cannot replace are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnsuffixableCastsAreCleanAsync() => VerifyLiteralSuffix.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void M(int value)
                {
                    _ = (int)5;
                    _ = (short)5;
                    _ = (long)5.5;
                    _ = (ulong)2e3;
                    _ = (long)5L;
                    _ = (long)0xFF;
                    _ = (long)value;
                    _ = (object)5;
                }
            }
            """);

    /// <summary>
    /// Verifies a hexadecimal or binary literal cast to a floating type is not reported, since the suffix would be read as
    /// another digit or not parse, while the integer suffixes still apply (#181).
    /// </summary>
    /// <param name="expression">The cast expression, with its expected markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("(double)0x123456")]
    [Arguments("(float)0x10")]
    [Arguments("(decimal)0x10")]
    [Arguments("(double)0b1010")]
    [Arguments("(double)0X10")]
    [Arguments("{|SST1139:(long)0b1010|}")]
    [Arguments("{|SST1139:(uint)0x123456|}")]
    public Task NonDecimalLiteralsOnlyTakeIntegerSuffixesAsync(string expression) =>
        VerifyLiteralSuffix.VerifyAnalyzerAsync($$"""
            public class C
            {
                public object M() => {{expression}};
            }
            """);
}
