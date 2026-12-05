// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1466RemoveCaseBesideDefaultAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the goto scan of <see cref="Sst1466RemoveCaseBesideDefaultAnalyzer"/> (SST1466).</summary>
public class Sst1466RemoveCaseBesideDefaultAnalyzerCoverageTests
{
    /// <summary>Verifies a plain goto to a label does not stop a case beside default being reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PlainGotoDoesNotBlockReportAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int value)
                {
                    switch (value)
                    {
                        {|SST1466:case 1:|}
                        default:
                            return 0;
                        case 2:
                            goto Done;
                    }

                Done:
                    return 1;
                }
            }
            """);

    /// <summary>Verifies a goto default stops a case beside default being reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GotoDefaultBlocksReportAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int value)
                {
                    switch (value)
                    {
                        case 1:
                        default:
                            return 0;
                        case 2:
                            goto default;
                    }
                }
            }
            """);

    /// <summary>Verifies a goto case stops a case beside default being reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GotoCaseBlocksReportAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int value)
                {
                    switch (value)
                    {
                        case 1:
                        default:
                            return 0;
                        case 2:
                            goto case 1;
                    }
                }
            }
            """);
}
