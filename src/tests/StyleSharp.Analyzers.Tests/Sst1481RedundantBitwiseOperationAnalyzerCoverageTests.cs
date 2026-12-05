// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1481RedundantBitwiseOperationAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the operation widths of <see cref="Sst1481RedundantBitwiseOperationAnalyzer"/> (SST1481).</summary>
public class Sst1481RedundantBitwiseOperationAnalyzerCoverageTests
{
    /// <summary>Verifies identity operands are reported at every integral operation width.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task IdentityOperandsAtEveryWidthAreReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public void M(int i, uint u, long l, ulong ul)
                {
                    var a = {|SST1481:i | 0|};
                    var b = {|SST1481:u | 0U|};
                    var c = {|SST1481:l ^ 0L|};
                    var d = {|SST1481:ul & ulong.MaxValue|};
                    var e = {|SST1481:u & uint.MaxValue|};
                    var f = {|SST1481:i & 0|};
                    var g = {|SST1481:0 | i|};
                    var h = {|SST1481:l & -1L|};
                }
            }
            """);

    /// <summary>Verifies booleans and enums are not examined by this rule.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BooleanAndEnumOperationsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public void M(bool flag, System.DayOfWeek day, int value)
                {
                    var a = flag | false;
                    var b = day | 0;
                    var c = value | Compute();
                }

                private static int Compute() => 1;
            }
            """);
}
