// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1464UnwrapElseAfterJumpAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the else-if chain walk of <see cref="Sst1464UnwrapElseAfterJumpAnalyzer"/> (SST1464).</summary>
public class Sst1464UnwrapElseAfterJumpAnalyzerCoverageTests
{
    /// <summary>Verifies every else in a chain whose arms all jump is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ChainOfJumpingArmsIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int first, int second)
                {
                    if (first > 0)
                    {
                        return 1;
                    }
                    {|SST1464:else|} if (second > 0)
                    {
                        return 2;
                    }
                    {|SST1464:else|}
                    {
                        return 3;
                    }
                }
            }
            """);

    /// <summary>Verifies a chain with an earlier arm that falls through is not reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ChainWithFallThroughArmIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int first, int second)
                {
                    var result = 0;
                    if (first > 0)
                    {
                        result = 1;
                    }
                    else if (second > 0)
                    {
                        return 2;
                    }
                    else
                    {
                        return 3;
                    }

                    return result;
                }
            }
            """);
}
