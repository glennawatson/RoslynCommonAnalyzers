// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the same analyzers as <see cref="LayoutRulesSst1500ToSst1537FuzzTests"/> with a further set of generated snippets.</summary>
public class LayoutRulesSst1500ToSst1537StatementsFuzzTests
{
    /// <summary>The layout analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(BlankLineSeparationAnalyzer),
            typeof(BracePlacementAnalyzer),
            typeof(ChainedBlockSpacingAnalyzer),
            typeof(SingleLineCommentSpacingAnalyzer),
            typeof(Sst1507MultipleBlankLinesAnalyzer),
            typeof(Sst1516ElementSpacingAnalyzer),
            typeof(Sst1517FileStartBlankLinesAnalyzer),
            typeof(Sst1518FileEndingAnalyzer),
            typeof(Sst1520ConsistentBracesAnalyzer),
            typeof(Sst1521LineTooLongAnalyzer),
            typeof(Sst1522FileTooLongAnalyzer),
            typeof(Sst1523MethodTooLongAnalyzer),
            typeof(Sst1524SwitchSectionTooLongAnalyzer),
            typeof(Sst1527ArrowTokenNewLineAnalyzer),
            typeof(Sst1529NullConditionalNewLineAnalyzer),
            typeof(Sst1530BaseListOnDeclarationLineAnalyzer),
            typeof(Sst1531InitializerOnSingleLineAnalyzer),
            typeof(Sst1532ConsistentLineEndingsAnalyzer),
            typeof(Sst1533FileWithoutCodeAnalyzer),
        ],
        [
            typeof(BlankLineRemovalCodeFixProvider),
            typeof(BlankLineSeparationCodeFixProvider),
            typeof(BracePlacementCodeFixProvider),
            typeof(ChainedBlockSpacingCodeFixProvider),
            typeof(ExcessBlankLineCodeFixProvider),
            typeof(SingleLineCommentSpacingCodeFixProvider),
            typeof(Sst1516ElementSpacingCodeFixProvider),
            typeof(Sst1518FileEndingCodeFixProvider),
            typeof(Sst1520ConsistentBracesCodeFixProvider),
            typeof(Sst1529NullConditionalNewLineCodeFixProvider),
            typeof(Sst1530BaseListOnDeclarationLineCodeFixProvider),
            typeof(Sst1531InitializerOnSingleLineCodeFixProvider),
            typeof(Sst1532ConsistentLineEndingsCodeFixProvider),
            typeof(TokenLineBreakCodeFixProvider),
        ]);

    /// <summary>Statements aimed at SST1500 to SST1537.</summary>
    private static readonly string[] Statements =
    [
        """
        if (a > 1) { a++; }
        else { a--; }
        """,
        """
        if (a > 100)
        {
            a++;
        }
        else if (a > 50)
        {
            a--;
        }
        else
        {
            a = 0;
        }
        try
        {
            a += 1;
        }
        catch (InvalidOperationException)
        {
            a = 0;
        }
        finally
        {
            a += 2;
        }
        """,
        """
        if (a > 100)
        {
            a++;
        }

        else
        {
            a = 1;
        }

        do
        {
            a--;
        }

        while (a > 100);
        """,
        """
        // A comment glued to the statement before it.
        var gluedComment# = a;
        // A comment glued to the statement after it.
        a = gluedComment# + 1;

        // A comment followed by a blank line.

        a++; // A trailing comment.
        """,
        """
        while (a > 1000)
        {

            a--;

        }
        """,
        """
        {
            a++;
        }
        """,
        """
        {
            // A block holding only a comment.
        }
        """,
        """
        if (a > 100)
        {
        }
        """,
        """
        for (var i# = 0; i# < xs.Length; i#++)
        {
        }
        """,
        """
        foreach (var x# in xs) { }
        """,
        """
        a = a > 0 ?

            a :

            -a;
        """,
        """
        a = a > 0
            ? a
            : -a;
        """,
        """
        var lambda# = (int value#) =>

            value# + 1;
        a = lambda#(a);
        """,
        """
        var squares# = xs
            .Where(x# => x# > 0)
            .Select(x# => x# * x#)
            .ToList();
        a += squares#.Count;
        """,
        """
        var trailing# = xs.
            Where(x# => x# > 0).
            Select(x# => x# * x#).
            ToList();
        a += trailing#.Count;
        """,
        """
        string? maybe# = s;
        a += maybe#
            ?.Trim()
            ?.Length ?? 0;
        """,
        """
        var items# = new List<int>
        {
            1,
            2,
            3,
        };
        a += items#.Count;
        """,
        """
        var collapsed# = new Dictionary<string, int>
        {
            ["alpha"] = 1,
            ["beta"] = 2,
        };
        a += collapsed#.Count;
        """,
        """
        if (a > 0)
            a++;
        else
        {
            a--;
        }
        """,
        """
        if (a > 5)
        {
            a++;
        }
        else if (a > 3)
            a += 2;
        else
            a = 0;
        """,
        """
        a = a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a + a;
        """,
        """
        // https://example.com/a/very/long/unbreakable/link/that/runs/past/the/line/limit/and/can/never/be/wrapped/by/the/author/at/all
        a++;
        """,
        """
        switch (a)
        {
            case 1:
                a += 1;
                a += 2;
                a += 3;
                a += 4;
                a += 5;
                a += 6;
                a += 7;
                a += 8;
                a += 9;
                a += 10;
                a += 11;
                a += 12;
                a += 13;
                a += 14;
                a += 15;
                a += 16;
                a += 17;
                a += 18;
                a += 19;
                a += 20;
                a += 21;
                a += 22;
                break;
            case 2:
            {
                a++;
                break;
            }
            case 3:
                {
                    a--;
                    break;
                }
            default:
                break;
        }
        """,
        """
        a++;



        a--;
        """,
        """
        Func<int, int> local# = value# =>
        {
            return value# + 1;
        };
        a = local#(a);
        """,
        """
        int Inner#(int input#)
        {
            return input# + 1;
        }
        a = Inner#(a);
        """,
        """
        a = a switch
        {
            0 =>
                1,
            1
                => 2,
            _ => 3,
        };
        """,
        """
        ##if DEBUG
        a++;
        ##else
        a--;
        ##endif
        """,
        """
        ##region Block
        a++;

        a--;
        ##endregion
        """,
        """
        a = a %% 7;
        ##pragma warning disable CS0219
        var unused# = 1;
        ##pragma warning restore CS0219
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith([], Statements), Set, cancellationToken);
}
