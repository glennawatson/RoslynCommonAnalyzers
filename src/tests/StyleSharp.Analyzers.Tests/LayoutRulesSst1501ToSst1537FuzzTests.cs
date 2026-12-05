// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST1501 to SST1537 layout analyzers and their code fixes with generated programs.</summary>
public class LayoutRulesSst1501ToSst1537FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(BlankLineSeparationAnalyzer),
            typeof(ChainedBlockSpacingAnalyzer),
            typeof(DocumentationHeaderSpacingAnalyzer),
            typeof(SingleLineCommentSpacingAnalyzer),
            typeof(Sst1501SingleLineStatementAnalyzer),
            typeof(Sst1502SingleLineElementAnalyzer),
            typeof(Sst1503RequireBracesAnalyzer),
            typeof(Sst1504AccessorConsistencyAnalyzer),
            typeof(Sst1513ClosingBraceSpacingAnalyzer),
            typeof(Sst1516ElementSpacingAnalyzer),
            typeof(Sst1519MultiLineChildBraceAnalyzer),
            typeof(Sst1525SwitchSectionBracesAnalyzer),
            typeof(Sst1529NullConditionalNewLineAnalyzer),
            typeof(Sst1530BaseListOnDeclarationLineAnalyzer),
            typeof(Sst1531InitializerOnSingleLineAnalyzer),
        ],
        [
            typeof(BlankLineSeparationCodeFixProvider),
            typeof(ChainedBlockSpacingCodeFixProvider),
            typeof(DocumentationHeaderSpacingCodeFixProvider),
            typeof(EmbeddedStatementBraceCodeFixProvider),
            typeof(SingleLineBlockReflowCodeFixProvider),
            typeof(SingleLineCommentSpacingCodeFixProvider),
            typeof(Sst1504AccessorConsistencyCodeFixProvider),
            typeof(Sst1513ClosingBraceSpacingCodeFixProvider),
            typeof(Sst1516ElementSpacingCodeFixProvider),
            typeof(Sst1525SwitchSectionBracesCodeFixProvider),
            typeof(Sst1529NullConditionalNewLineCodeFixProvider),
            typeof(Sst1530BaseListOnDeclarationLineCodeFixProvider),
            typeof(Sst1531InitializerOnSingleLineCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1501 to SST1537.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public class Base#
        {
            public Base#(int value)
            {
            }
        }

        public class Derived# : Base#
        {
            public Derived#(int value) :

                base(value)
            {
            }

            public Derived#() : base(1)
            {
            }
        }
        """,
        """
        public int Pick#(bool flag) => flag ?

            1 :

            2;

        public int Arrow#(int x) =>

            x + 1;

        public int Tidy#(bool flag) => flag ? 1 : 2;
        """,
        """
        private int _field#;
        /// <summary>Doc right after a field.</summary>
        public int Value#;

        /// <summary>Doc then a blank line.</summary>

        public int Other#;
        """,
        """
        private int _a#;
        // Comment right after a member.
        private int _b#;

        // Comment then a blank line.

        private int _c#;
        """,
        """
        private int _first#;
        private int _second#;
        public int One#() { return 1; }
        public int Two#() { return 2; }
        /// <summary>Docs.</summary>
        public int Three#() { return 3; }
        public sealed class Inner# { }
        public sealed class Other# { }
        """,
        """
        public int Inline#() { return 1; }

        public int Prop# { get; set; }

        public enum Mode# { A, B }

        public class Empty# { }

        public int Expression#() => 1;
        """,
        """
        private int _value#;

        public int Value#
        {
            get { return _value#; }
            set
            {
                _value# = value;
            }
        }

        public int Both#
        {
            get { return _value#; }
            set { _value# = value; }
        }

        public event EventHandler? Changed#
        {
            add { }
            remove
            {
            }
        }
        """,
        """
        public interface IMarker# { }

        public class Foo#
            : IMarker#
        {
        }

        public class Bar#
            : Exception, IMarker#
        {
        }

        public struct Slot#
            : IMarker#
        {
        }

        public sealed record Rec#(int X)
            : IMarker#;

        public class Good# : IMarker# { }
        """,
        """
        public List<int> Items# = new List<int>
        {
            1,
            2,
        };

        public Dictionary<string, int> Map# = new()
        {
            ["a"] = 1,
        };

        public int[] Array# = new int[]
        {
            1,
            2,
        };

        public sealed class Point# { public int X { get; set; } public int Y { get; set; } }

        public Point# Make#()
        {
            var point = new Point#
            {
                X = 1,
                Y = 2,
            };
            return point;
        }

        public Point# Commented#() => new Point#
        {
            X = 1, // keep
            Y = 2,
        };
        """,
    ];

    /// <summary>Statements aimed at SST1501 to SST1537.</summary>
    private static readonly string[] Statements =
    [
        """
        a++; a--;
        """,
        """
        if (a > 1) { a++; } else { a--; }
        """,
        """
        if (a > 1) a++;
        foreach (var x# in xs) a += x#;
        while (a < 3) a++;
        """,
        """
        for (var i# = 0; i# < 2; i#++) a++;
        if (a > 5) a--; else a++;
        """,
        """
        lock (xs) a++;
        using (var stream# = new MemoryStream()) a++;
        do a++; while (a < 3);
        """,
        """
        if (a > 1)
            a = Math.Max(a,
                2);
        """,
        """
        foreach (var x# in xs)
            a +=
                x#;
        """,
        """
        if (a > 1)
        {
            a++;
        }
        a++;
        """,
        """
        switch (a)
        {
            case 1:
                a = 2;
                break;
        }
        a++;
        """,
        """
        foreach (var x# in xs)
        {
            a += x#;
        }
        // comment after block
        a--;
        """,
        """
        if (a > 1)
        {
            a++;
        }

        else
        {
            a--;
        }
        """,
        """
        try
        {
            a++;
        }

        catch (Exception)
        {
            a = 0;
        }

        finally
        {
            a++;
        }
        """,
        """
        do
        {
            a++;
        }

        while (a < 3);
        """,
        """
        a++;
        // comment right after a statement
        a--;

        // comment then a blank line

        a++;
        """,
        """
        switch (a)
        {
            case 1:
                a++;
                a--;
                break;
            case 2:
                a = 5;
                break;
            case 3:
            {
                a = 1;
                break;
            }
            default:
                a++;
                break;
        }
        """,
        """
        var t# = s?.
            Trim();
        var u# = s
            ?.Trim();
        var v# = s.
            Length;
        var w# = s?.Trim()?.
            ToUpper();
        a += v# + (w#?.Length ?? 0) + (t#?.Length ?? 0) + (u#?.Length ?? 0);
        """,
        """
        var list# = new List<int>
        {
            1,
            2,
        };
        a += list#.Count;
        """,
        """
        var map# = new Dictionary<string, int>
        {
            ["a"] = 1, // trailing comment
            ["b"] = 2,
        };
        a += map#.Count;
        """,
        """
        var array# = new[]
        {
            1,
            2,
        };
        a += array#.Length;
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
