// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.IdenticalBranchesAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the merge guards and body comparison of <see cref="IdenticalBranchesAnalyzer"/> (SST1476 and SST2414).</summary>
public class IdenticalBranchesAnalyzerCoverageTests
{
    /// <summary>Verifies a plain goto in the switch does not stop duplicate sections being reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PlainGotoDoesNotBlockDuplicateSectionAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public void M(int value)
                {
                    switch (value)
                    {
                        case 1:
                            Console.WriteLine(1);
                            Console.WriteLine(2);
                            break;
                        {|SST2414:case 2:|}
                            Console.WriteLine(1);
                            Console.WriteLine(2);
                            break;
                        case 3:
                            goto Done;
                    }

                Done:
                    return;
                }
            }
            """);

    /// <summary>Verifies a goto default blocks the merge of duplicate sections.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GotoDefaultBlocksDuplicateSectionAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public void M(int value)
                {
                    switch (value)
                    {
                        case 1:
                            Console.WriteLine(1);
                            Console.WriteLine(2);
                            break;
                        case 2:
                            Console.WriteLine(1);
                            Console.WriteLine(2);
                            break;
                        case 3:
                            goto default;
                        default:
                            break;
                    }
                }
            }
            """);

    /// <summary>Verifies a goto case blocks the merge of duplicate sections.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GotoCaseBlocksDuplicateSectionAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public void M(int value)
                {
                    switch (value)
                    {
                        case 1:
                            Console.WriteLine(1);
                            Console.WriteLine(2);
                            break;
                        case 2:
                            Console.WriteLine(1);
                            Console.WriteLine(2);
                            break;
                        case 3:
                            goto case 1;
                    }
                }
            }
            """);

    /// <summary>Verifies branches with a different statement count are not the same body.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BranchesWithDifferentStatementCountsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public void M(bool first, bool second)
                {
                    if (first)
                    {
                        Console.WriteLine(1);
                        Console.WriteLine(2);
                    }
                    else if (second)
                    {
                        Console.WriteLine(1);
                    }
                    else
                    {
                        Console.WriteLine(1);
                        Console.WriteLine(2);
                    }
                }
            }
            """);

    /// <summary>Verifies a switch expression that is not exhaustive falls back to the duplicate-arm check.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonExhaustiveSwitchExpressionWithSameValuesReportsDuplicateArmAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public string M(int value) => value switch
                {
                    1 => "a",
                    {|SST2414:2|} => "a",
                };
            }
            """);
}
