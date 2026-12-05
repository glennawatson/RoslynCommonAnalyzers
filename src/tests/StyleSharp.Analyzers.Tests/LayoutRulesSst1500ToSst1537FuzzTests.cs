// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the layout analyzers SST1500 to SST1537 and their code fixes with generated programs.</summary>
public class LayoutRulesSst1500ToSst1537FuzzTests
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

    /// <summary>Class members aimed at SST1500 to SST1537.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public int SameLineBrace#(int value) {
            return value + 1;
        }
        """,
        """
        public int PaddedBraces#(int value)
        {

            var doubled# = value * 2;

            return doubled#;

        }
        """,
        """
        public int GapBeforeBrace#(int value)

        {
            return value;
        }

        public sealed class GapType#

        {
            public int Value { get; set; }
        }
        """,
        """
        public int Chained#(int value)
        {
            if (value > 0)
            {
                value++;
            }
            else if (value < -5)
            {
                value--;
            }
            else
            {
                value = 0;
            }
            try
            {
                value += 1;
            }
            catch (InvalidOperationException)
            {
                value = 0;
            }
            finally
            {
                value += 2;
            }
            do
            {
                value--;
            }
            while (value > 100);
            return value;
        }
        """,
        """
        public int ChainedWithGaps#(int value)
        {
            if (value > 0)
            {
                value++;
            }

            else
            {
                value = 1;
            }

            try
            {
                value += 1;
            }

            catch (InvalidOperationException)
            {
                value = 0;
            }

            finally
            {
                value += 2;
            }

            do
            {
                value--;
            }

            while (value > 100);

            return value;
        }
        """,
        """
        public int Comments#(int value)
        {
            var before# = value;
            // A comment glued to the previous line.
            var after# = before# + 1;

            // A comment followed by a blank line.

            // Two comments in a row.
            // Second line.
            return after#; // A trailing comment.
        }
        """,
        """
        public int CommentVariants#(int value)
        {
            // A comment straight after the open brace.
            value++;
            /* A block comment on its own line. */
            value++;
            value++; /* A block comment after code. */

            value++;
            // A comment straight before the close brace.
            return value;
            // A comment after the last statement.
        }
        """,
        """
        public sealed class Initializer#
        {
            public Initializer#()
            {
                Value = 0;
            }

            public Initializer#(int value) :

                this()
            {
                Value = value;
            }

            public Initializer#(string text)
                :
                this(text.Length)
            {
            }

            public int Value { get; }
        }
        """,
        """
        public int Conditional#(int value) => value > 0 ?

            value :

            -value;

        public int Arrow#(int value) =>

            value + 1;

        public int SwitchArrow#(int value) => value switch
        {
            0 =>

                1,
            1
                => 2,
            _ => 3,
        };

        public Func<int, int> Lambda# = value =>

            value + 1;
        """,
        """
        public int ArrowBefore#(int value)
            => value + 1;

        public int ArrowAfter#(int value) =>
            value + 1;

        public int ArrowSameLine#(int value) => value + 1;

        public string ArrowProperty# =>
            "text";

        public int ArrowIndexer#
            => 3;
        """,
        """
        public int ChainBefore#(int[] values) => values
            .Where(v# => v# > 0)
            .Select(v# => v# * 2)
            .Sum();

        public int ChainAfter#(int[] values) => values.
            Where(v# => v# > 0).
            Select(v# => v# * 2).
            Sum();

        public string? NullConditionalBefore#(string? text) => text
            ?.Trim()
            ?.ToUpperInvariant();

        public string? NullConditionalAfter#(string? text) => text?.
            Trim()?.
            ToUpperInvariant();

        public int ChainMixed#(int[] values) => values.Where(v# => v# > 0)
            .Select(v# => v# * 2).
            Sum();
        """,
        """
        public class BaseOnOwnLine#
            : System.Collections.Generic.List<int>
        {
        }

        public interface IMarker#
        {
        }

        public sealed class Implements#
            : IMarker#, IDisposable
        {
            public void Dispose()
            {
            }
        }

        public struct StructBase#
            : IMarker#
        {
        }

        public sealed record RecordBase#(int Value)
            : IMarker#
        {
        }
        """,
        """
        public List<int> Initial#() => new List<int>
        {
            1,
            2,
            3,
        };

        public Dictionary<string, int> Map#() => new Dictionary<string, int>
        {
            ["one"] = 1,
            ["two"] = 2,
        };

        public sealed class Pair#
        {
            public int X { get; set; }

            public int Y { get; set; }
        }

        public Pair# Origin#() => new Pair#
        {
            X = 1,
            Y = 2,
        };

        public List<int> WithComment#() => new List<int>
        {
            1, // the first
            2,
        };

        public List<string> TooLong#() => new List<string>
        {
            "an initializer element that is long enough to push the collapsed form past the limit",
            "another initializer element that is long enough to push the collapsed form past the limit",
        };

        public int[] Array#() => new int[]
        {
            1,
            2,
        };
        """,
        """
        private int _first#;
        private int _second#;
        public int First# => _first#;
        public int Second# => _second#;
        public int Both#() => _first# + _second#;
        public sealed class Adjacent#
        {
        }
        public sealed class AdjacentNext#
        {
        }
        public enum Colour#
        {
            Red,
            Green,
        }
        // A comment between two members.
        public int AfterComment# => 1;
        /// <summary>A documented member straight after another.</summary>
        public int Documented# => 2;
        """,
        """
        public int MixedBraces#(int value)
        {
            if (value > 0)
                value++;
            else
            {
                value--;
            }

            if (value > 5)
            {
                value++;
            }
            else if (value > 3)
                value += 2;
            else
                value = 0;

            if (value > 7)
                value++;
            else if (value > 6)
            {
                value += 3;
            }

            return value;
        }
        """,
        """
        public string LongLine#(string first, string second, string third) => first + second + third + first + second + third + first + second + third + first + second;

        // https://example.com/a/very/long/unbreakable/link/that/runs/past/the/line/limit/and/can/never/be/wrapped/by/the/author/at/all/ever
        public string LongString# => "https://example.com/a/very/long/unbreakable/string/that/runs/past/the/line/limit/and/can/never/be/wrapped/at/all";

        public int LongCall#(int value) =>
            Math.Max(Math.Min(value, int.MaxValue), Math.Max(Math.Min(value, int.MaxValue), Math.Max(Math.Min(value, int.MaxValue), 0)));
        """,
        """
        public int LongMethod#(int value)
        {
            var total# = value;
            total# += 1;
            total# += 2;
            total# += 3;
            total# += 4;
            total# += 5;
            total# += 6;
            total# += 7;
            total# += 8;
            total# += 9;
            total# += 10;
            total# += 11;
            total# += 12;
            total# += 13;
            total# += 14;
            total# += 15;
            total# += 16;
            total# += 17;
            total# += 18;
            total# += 19;
            total# += 20;
            total# += 21;
            total# += 22;
            total# += 23;
            total# += 24;
            total# += 25;
            total# += 26;
            total# += 27;
            total# += 28;
            total# += 29;
            total# += 30;
            total# += 31;
            total# += 32;
            total# += 33;
            total# += 34;
            total# += 35;
            total# += 36;
            total# += 37;
            total# += 38;
            total# += 39;
            total# += 40;
            total# += 41;
            total# += 42;
            total# += 43;
            total# += 44;
            total# += 45;
            total# += 46;
            total# += 47;
            total# += 48;
            total# += 49;
            total# += 50;
            total# += 51;
            total# += 52;
            total# += 53;
            total# += 54;
            total# += 55;
            total# += 56;
            total# += 57;
            total# += 58;
            total# += 59;
            total# += 60;
            return total#;
        }
        """,
        """
        public int LongAccessor#
        {
            get
            {
                var total# = 0;
                total# += 1;
                total# += 2;
                total# += 3;
                total# += 4;
                total# += 5;
                total# += 6;
                total# += 7;
                total# += 8;
                total# += 9;
                total# += 10;
                total# += 11;
                total# += 12;
                total# += 13;
                total# += 14;
                total# += 15;
                total# += 16;
                total# += 17;
                total# += 18;
                total# += 19;
                total# += 20;
                total# += 21;
                total# += 22;
                total# += 23;
                total# += 24;
                total# += 25;
                total# += 26;
                total# += 27;
                total# += 28;
                total# += 29;
                total# += 30;
                total# += 31;
                total# += 32;
                total# += 33;
                total# += 34;
                total# += 35;
                total# += 36;
                total# += 37;
                total# += 38;
                total# += 39;
                total# += 40;
                total# += 41;
                total# += 42;
                total# += 43;
                total# += 44;
                total# += 45;
                total# += 46;
                total# += 47;
                total# += 48;
                total# += 49;
                total# += 50;
                total# += 51;
                total# += 52;
                total# += 53;
                total# += 54;
                total# += 55;
                total# += 56;
                total# += 57;
                total# += 58;
                total# += 59;
                total# += 60;
                return total#;
            }
        }
        """,
        """
        public sealed class LongConstructor#
        {
            public LongConstructor#()
            {
                Count += 1;
                Count += 2;
                Count += 3;
                Count += 4;
                Count += 5;
                Count += 6;
                Count += 7;
                Count += 8;
                Count += 9;
                Count += 10;
                Count += 11;
                Count += 12;
                Count += 13;
                Count += 14;
                Count += 15;
                Count += 16;
                Count += 17;
                Count += 18;
                Count += 19;
                Count += 20;
                Count += 21;
                Count += 22;
                Count += 23;
                Count += 24;
                Count += 25;
                Count += 26;
                Count += 27;
                Count += 28;
                Count += 29;
                Count += 30;
                Count += 31;
                Count += 32;
                Count += 33;
                Count += 34;
                Count += 35;
                Count += 36;
                Count += 37;
                Count += 38;
                Count += 39;
                Count += 40;
                Count += 41;
                Count += 42;
                Count += 43;
                Count += 44;
                Count += 45;
                Count += 46;
                Count += 47;
                Count += 48;
                Count += 49;
                Count += 50;
                Count += 51;
                Count += 52;
                Count += 53;
                Count += 54;
                Count += 55;
                Count += 56;
                Count += 57;
                Count += 58;
                Count += 59;
                Count += 60;
            }

            public int Count { get; set; }
        }
        """,
        """
        public int Gaps#(int value)
        {
            value++;



            value--;


            return value;
        }
        """,
        "public int Crlf#() => 1;\r\npublic int CrlfNext#() => 2;",
        "public int Mixed#(int value)\r\n{\n    value++;\r\n    return value;\n}",
        "public int Tabs#(int value)\n{\n\tvalue++;\n\treturn value;\n}",
        """
        public int IfDirective#(int value)
        {
        ##if DEBUG
            value++;
        ##else
            value--;
        ##endif
            return value;
        }

        ##if NET8_0_OR_GREATER
        public int IfMember#() => 1;
        ##else
        public int IfMember#() => 2;
        ##endif
        """,
        """
        ##region Grouped members
        public int Grouped#() => 1;
        public int GroupedNext#() => 2;
        ##endregion

        ##region Another group

        public int Another#() => 3;

        ##endregion
        """,
        """
        ##if false
        this text is skipped and is not C#.
        ##endif
        public int AfterDisabled#() => 1;

        ##nullable disable
        public string? Oblivious#() => null;
        ##nullable restore

        ##pragma warning disable CS0168
        public int Pragma#()
        {
            int unused;
            return 1;
        }
        ##pragma warning restore CS0168
        """,
        """
        public int DirectiveInsideStatement#(int value)
        {
            if (value > 0)
            {
        ##if DEBUG
                value++;
        ##endif
            }
            else
            {
                value--;
            }
        ##region Tail
            return value;
        ##endregion
        }
        """,
        """
        public int Hashes#(int value) => value %% 3;

        public int Directive#(int value)
        {

        ##line hidden
            value++;
        ##line default

            return value;
        }
        """,
        """
        public int Declared#(int value)
        {
            int Local#(int input) => input + 1;

            int LocalBlock#(int input)
            {
                return input + 2;
            }
            return Local#(value) + LocalBlock#(value);
        }
        """,
        """
        public int SwitchInMember#(int value)
        {
            switch (value)
            {
                case 1:
                {
                    return 1;
                }
                case 2:
                    return 2;
                case 3:
                    {
                        value++;
                        break;
                    }
                default:
                    break;
            }
            return value;
        }
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, []), Set, cancellationToken);
}
