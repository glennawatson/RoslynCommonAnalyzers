// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using VerifyLayout = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.ParameterListLayoutAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for indexer lists, multi-line parameters and the multi-line-friendly argument kinds of <see cref="ParameterListLayoutAnalyzer"/>.</summary>
public class ParameterListLayoutAnalyzerCoverageTests
{
    /// <summary>Verifies a well-formed indexer parameter list is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task WellFormedIndexerIsCleanAsync() => VerifyLayout.VerifyAnalyzerAsync(
            """
            public class C
            {
                public int this[int first, int second] => first + second;
            }
            """);

    /// <summary>Verifies an indexer whose closing bracket leaves the last parameter's line is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task IndexerClosingBracketOnItsOwnLineIsReportedAsync() => VerifyLayout.VerifyAnalyzerAsync(
            """
            public class C
            {
                public int this[int first, int second
                {|SST1111:]|} => first + second;
            }
            """);

    /// <summary>Verifies a declaration parameter that spans two lines is not reported, because SST1118 checks arguments only.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MultiLineParameterIsCleanAsync() => VerifyLayout.VerifyAnalyzerAsync(
            """
            public class C
            {
                public void M(int
                    value)
                {
                }
            }
            """);

    /// <summary>Verifies collection and object initializer arguments may span several lines.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MultiLineInitializerArgumentsAreCleanAsync() => VerifyLayout.VerifyAnalyzerAsync(
            """
            using System;
            using System.Collections.Generic;

            public class C
            {
                public static void Run(object value)
                {
                }

                public static void TakeList(List<int> value)
                {
                }

                public void M(int number)
                {
                    Run(new[]
                    {
                        1,
                        2,
                    });
                    Run(new int[]
                    {
                        1,
                        2,
                    });
                    Run(new List<int>
                    {
                        1,
                    });
                    TakeList(new()
                    {
                        1,
                    });
                    Run(new
                    {
                        A = 1,
                    });
                }
            }
            """);

    /// <summary>Verifies lambda, switch, query and verbatim string arguments may span several lines.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MultiLineExpressionArgumentsAreCleanAsync() => VerifyLayout.VerifyAnalyzerAsync(
            """
            using System;
            using System.Linq;

            public class C
            {
                public static void Run(object value)
                {
                }

                public static void TakeAction(Action value)
                {
                }

                public void M(int number)
                {
                    TakeAction(delegate
                    {
                    });
                    TakeAction(() =>
                    {
                    });
                    Run(number switch
                    {
                        _ => 2,
                    });
                    Run(from x in new[] { 1 }
                        select x);
                    Run($@"a
            {number}");
                }
            }
            """);

    /// <summary>Verifies an opening parenthesis at the start of a fragment with no preceding token is treated as on its line.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OpeningParenWithoutPreviousTokenIsOnDeclarationLineAsync()
    {
        var list = SyntaxFactory.ParseParameterList("(int value)");
        await Assert.That(ParameterListLayoutAnalyzer.IsOpeningOnDeclarationLine(SourceText.From("(int value)"), list.OpenParenToken, 0)).IsTrue();
    }
}
