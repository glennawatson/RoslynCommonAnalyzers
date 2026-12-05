// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the token line break and redundant switch section brace analyzers and code fixes (SST1526 to SST1534).</summary>
public class LayoutRulesSst1526ToSst1534FuzzTests
{
    /// <summary>The analyzers and code fixes of this category in the batch.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst1526BinaryOperatorNewLineAnalyzer),
            typeof(Sst1527ArrowTokenNewLineAnalyzer),
            typeof(Sst1528EqualsTokenNewLineAnalyzer),
            typeof(Sst1534RedundantSwitchSectionBracesAnalyzer),
        ],
        [
            typeof(TokenLineBreakCodeFixProvider),
            typeof(Sst1534RedundantSwitchSectionBracesCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1526 to SST1534.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public int TrailingOperator#(int a, int b, int c)
        {
            return a +
                b +
                c;
        }
        """,
        """
        public int LeadingOperator#(int a, int b)
        {
            return a
                + b
                - 1;
        }
        """,
        """
        public bool LogicalChain#(int a, int b) =>
            a > 1 &&
            b < 5 ||
            a == b;
        """,
        """
        public string Concatenated#(string first, string second) =>
            first
            + " "
            + second;
        """,
        """
        public int Commented#(int a, int b)
        {
            return a + // keep the note
                b;
        }
        """,
        """
        public int SingleLineSum#(int a, int b) => a + b;
        """,
        """
        public string Fallback#(string? value) =>
            value
            ?? "none";
        """,
        """
        private int _equals# =
            42;
        """,
        """
        public string Label# { get; set; } =
            "label";
        """,
        """
        private readonly List<int> _items# =
            new List<int>
            {
                1,
                2,
            };
        """,
        """
        private int _inline# = 1;
        """,
        """
        public int Twice#(int value) =>
            value * 2;
        """,
        """
        public int Property# =>
            7;
        """,
        """
        public Func<int, int> Lambda# = x =>
            x + 1;
        """,
        """
        public static int Generic#<T>(T item) where T : class =>
            item.GetHashCode();
        """,
        """
        public int Switcher#(int value)
        {
            switch (value)
            {
                case 1:
                {
                    return 1;
                }

                case 2: { return 2; }
                default:
                {
                    return 0;
                }
            }
        }
        """,
        """
        public string ScopedLocals#(int value)
        {
            switch (value)
            {
                case 1:
                {
                    var text = "one";
                    return text;
                }

                case 2:
                {
                    var text = "two";
                    return text;
                }

                default:
                    return "many";
            }
        }
        """,
        """
        public int MultiLabel#(int value)
        {
            switch (value)
            {
                case 1:
                case 2:
                {
                    return 3;
                }

                default:
                {
                    // nothing else to do
                    return 0;
                }
            }
        }
        """,
        """
        public int ExpressionArms#(int value) =>
            value switch
            {
                1 =>
                    10,
                2 => 20,
                _ =>
                    0,
            };
        """,
        """
        public string PatternSections#(object value)
        {
            switch (value)
            {
                case int number when number > 3:
                {
                    return "big";
                }

                case string text:
                {
                    return text;
                }

                case null:
                {
                    return "null";
                }

                default:
                {
                    return "other";
                }
            }
        }
        """,
        """
        public int Gotos#(int value)
        {
            switch (value)
            {
                case 1:
                {
                    value++;
                    goto case 2;
                }

                case 2:
                {
                    return value;
                }

                default:
                    return 0;
            }
        }
        """,
        """
        public int BracedWithTrivia#(int value)
        {
            switch (value)
            {
                case 1: // one
                {
                    return 1;
                } // end one

                default: /* other */ { return 0; }
            }
        }
        """,
        """
        public async Task<int> AsyncSwitch#(int value)
        {
            await Task.Yield();
            switch (value)
            {
                case 1:
                {
                    return 1;
                }

                default:
                {
                    return 0;
                }
            }
        }
        """,
        """
        public record struct Pair#(int First, int Second)
        {
            public int Total =>
                First +
                Second;
        }
        """,
    ];

    /// <summary>Statements aimed at SST1526 to SST1534.</summary>
    private static readonly string[] Statements =
    [
        """
        var sum# = a +
            1;
        a = sum#;
        """,
        """
        var both# = a > 1 &&
            a < 9;
        if (both#)
        {
            a++;
        }
        """,
        """
        var joined# = s
            + "x"
            + s;
        a += joined#.Length;
        """,
        """
        var viaCoalesce# = s
            ?? "fallback";
        a += viaCoalesce#.Length;
        """,
        """
        a = a + // trailing note
            2;
        """,
        """
        a = a
            + xs.Length
            - 1;
        """,
        """
        var text# =
            s + "!";
        a += text#.Length;
        """,
        """
        int declared#
            = a;
        a = declared#;
        """,
        """
        Func<int, int> twice# = x =>
            x * 2;
        a = twice#(a);
        """,
        """
        int Local#(int v) =>
            v + 1;
        a = Local#(a);
        """,
        """
        a = a switch
        {
            1 =>
                2,
            _ => a,
        };
        """,
        """
        switch (a)
        {
            case 1:
            {
                a++;
                break;
            }

            case 2: { a--; break; }
            default:
            {
                break;
            }
        }
        """,
        """
        switch (a)
        {
            case 1:
            {
                var scoped# = 1;
                a += scoped#;
                break;
            }

            case 2:
            {
                var scoped# = 2;
                a += scoped#;
                break;
            }

            default:
                break;
        }
        """,
        """
        switch (s)
        {
            case "x":
            {
                a++;
                break;
            }

            case "y":
            case "z":
            {
                a--;
                break;
            }
        }
        """,
        """
        switch (a)
        {
            case 1:
                a++;
                break;
            case 2:
                a--;
                break;
        }
        """,
        """
        var array# = new[]
        {
            1,
            2,
        };
        a += array#.Length;
        """,
        """
        a = (a +
            1) *
            2;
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
