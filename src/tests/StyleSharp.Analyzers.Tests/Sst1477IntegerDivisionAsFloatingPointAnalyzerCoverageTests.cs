// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1477IntegerDivisionAsFloatingPointAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the literal spelling checks of <see cref="Sst1477IntegerDivisionAsFloatingPointAnalyzer"/> (SST1477).</summary>
public class Sst1477IntegerDivisionAsFloatingPointAnalyzerCoverageTests
{
    /// <summary>Verifies every spelling of a real literal marks the division as floating point.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RealLiteralSpellingsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public double M(int value)
                {
                    double a = value / 1e3;
                    double b = value / 1E3;
                    double c = value / 2f;
                    double d = value / 2F;
                    double e = value / 2d;
                    double f = value / 2D;
                    decimal g = value / 2m;
                    decimal h = value / 2M;
                    double i = 2.5 / value;
                    return a + b + c + d + e + f + (double)g + (double)h + i;
                }
            }
            """);

    /// <summary>Verifies hexadecimal and binary literals, whose digits can look like markers, are still integral.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BitPatternLiteralsAreStillIntegralAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public double M(int value)
                {
                    double a = {|SST1477:value / 0xE|};
                    double b = {|SST1477:value / 0XD|};
                    double c = {|SST1477:value / 0b1|};
                    double d = {|SST1477:value / 0B1|};
                    double e = {|SST1477:value / 07|};
                    return a + b + c + d + e;
                }
            }
            """);

    /// <summary>Verifies the float, decimal and double targets are all reported through casts and wrappers.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task WideningTargetsAreReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public double M(int left, int right)
                {
                    float a = {|SST1477:left / right|};
                    decimal b = -({|SST1477:left / right|});
                    double c = (double)({|SST1477:left / right|});
                    long wide = left / right;
                    return a + (double)b + c + wide;
                }
            }
            """);
}
