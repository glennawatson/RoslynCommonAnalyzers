// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1471MagicNumberAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the unsigned shift distance exemptions of <see cref="Sst1471MagicNumberAnalyzer"/> (SST1471).</summary>
public class Sst1471MagicNumberAnalyzerCoverageTests
{
    /// <summary>Verifies the distance of an unsigned right shift and its compound assignment is not a magic number.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnsignedShiftDistancesAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int value) => value >>> 7;

                public int N(int value)
                {
                    value >>>= 9;
                    value <<= 11;
                    value >>= 13;
                    return value;
                }
            }
            """);

    /// <summary>Verifies literals nested inside initializers or on the left of a shift assignment are still reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NestedInitializerAndShiftTargetLiteralsAreReportedAsync() =>
        new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                public class C
                {
                    public int M(int value)
                    {
                        var sum = value + {|SST1471:42|};
                        {|SST1471:42|} <<= value;
                        return sum;
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
