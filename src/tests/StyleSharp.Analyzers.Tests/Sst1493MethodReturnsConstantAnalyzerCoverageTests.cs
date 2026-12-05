// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1493MethodReturnsConstantAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the signed literal shapes of <see cref="Sst1493MethodReturnsConstantAnalyzer"/> (SST1493).</summary>
public class Sst1493MethodReturnsConstantAnalyzerCoverageTests
{
    /// <summary>Verifies signed literals are constants and other prefix operators are not.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SignedLiteralShapesAreJudgedByTheirOperatorAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int {|SST1493:Negative|}() => -1;

                public int {|SST1493:Positive|}() => +1;

                public int Inverted() => ~1;

                public bool Flipped() => !true;
            }
            """);
}
