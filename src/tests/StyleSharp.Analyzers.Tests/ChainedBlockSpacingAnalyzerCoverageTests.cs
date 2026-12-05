// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.ChainedBlockSpacingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the chained block spacing rules (SST1510 and SST1511).</summary>
public class ChainedBlockSpacingAnalyzerCoverageTests
{
    /// <summary>Verifies a blank line before <c>finally</c> is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BlankLineBeforeFinallyIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void M()
                {
                    try
                    {
                    }

                    {|SST1510:finally|}
                    {
                    }
                }
            }
            """);

    /// <summary>Verifies a <c>finally</c> directly after the try block is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FinallyDirectlyAfterTryIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void M()
                {
                    try
                    {
                    }
                    finally
                    {
                    }
                }
            }
            """);
}
