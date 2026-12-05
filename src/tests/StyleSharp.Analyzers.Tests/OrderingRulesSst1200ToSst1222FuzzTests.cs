// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST1200 to SST1222 ordering analyzers and their code fixes with generated programs.</summary>
public class OrderingRulesSst1200ToSst1222FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(AccessorOrderAnalyzer),
            typeof(Sst1218OverloadsGroupedAnalyzer),
            typeof(Sst1220NamedArgumentOrderAnalyzer),
            typeof(Sst1221ConstraintClauseOrderAnalyzer),
            typeof(Sst1222EnumMemberOrderAnalyzer),
            typeof(UsingOrderingAnalyzer),
        ],
        [
            typeof(AccessorOrderCodeFixProvider),
            typeof(UsingSortCodeFixProvider),
            typeof(Sst1218OverloadsGroupedCodeFixProvider),
            typeof(Sst1220NamedArgumentOrderCodeFixProvider),
            typeof(Sst1221ConstraintClauseOrderCodeFixProvider),
            typeof(Sst1222EnumMemberOrderCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1200 to SST1222.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        private int backing#;
        public int Reversed#
        {
            set { backing# = value; }
            get { return backing#; }
        }
        public int InOrder#
        {
            get { return backing#; }
            set { backing# = value; }
        }
        public int ReversedExpression#
        {
            set => backing# = value;
            get => backing#;
        }
        public int ReversedInit#
        {
            init { backing# = value; }
            get { return backing#; }
        }
        public int ReadOnlyOnly# { get; }
        public int Attributes#
        {
            [System.Diagnostics.DebuggerStepThrough]
            set { backing# = value; }
            // A comment before the getter.
            get { return backing#; }
        }
        """,
        """
        public event EventHandler? Reversed#
        {
            remove { }
            add { }
        }
        public event EventHandler? InOrder#
        {
            add { }
            remove { }
        }
        public event EventHandler? Field#;
        """,
        """
        public void Group#(int value)
        {
        }
        public void Unrelated#()
        {
        }
        public void Group#(string value)
        {
        }
        public int Group#(int first, int second) => first + second;
        """,
        """
        public static void Overload#(int value)
        {
        }
        public void Between#()
        {
        }
        public static void Overload#(string value)
        {
        }
        public static void Overload#<T>(T value)
        {
        }
        public int Field#;
        public static void Overload#(int first, int second)
        {
        }
        """,
        """
        public int Sum#(int first, int second, int third) => first + second + third;
        public int Caller#()
        {
            var one = Sum#(second: 2, first: 1, third: 3);
            var two = Sum#(first: 1, second: 2, third: 3);
            var three = Sum#(1, third: 3, second: 2);
            var four = Sum#(third: 3, first: 1, second: 2);
            return one + two + three + four;
        }
        public sealed class Holder#
        {
            public Holder#(int left, string right)
            {
            }
        }
        public Holder# Build#() => new Holder#(right: "a", left: 1);
        public Holder# BuildTarget#() => new(right: "a", left: 1);
        public string Format#() => string.Format(arg0: 1, format: "{0}");
        """,
        """
        public void Constrained#<T, U>()
            where U : class
            where T : struct
        {
        }
        public void ConstrainedOrdered#<T, U>()
            where T : class
            where U : struct
        {
        }
        public void ConstrainedThree#<A, B, C>()
            where C : new()
            where A : class
            where B : struct
        {
        }
        public sealed class Generic#<T, U>
            where U : class
            where T : struct
        {
        }
        public delegate void Callback#<T, U>(T first, U second)
            where U : class
            where T : struct;
        public interface IContract#<T, U>
            where U : class
            where T : struct
        {
        }
        """,
        """
        public enum Unordered#
        {
            Third = 3,
            First = 1,
            Second = 2,
        }
        public enum Ordered#
        {
            First = 1,
            Second = 2,
            Third = 3,
        }
        [Flags]
        public enum Bits#
        {
            Eight = 8,
            One = 1,
            Four = 4,
            None = 0,
        }
        public enum Mixed#
        {
            Last,
            Explicit = 0,
            After,
        }
        public enum Negative#
        {
            Positive = 1,
            Negative = -1,
            Zero = 0,
        }
        public enum Referencing#
        {
            Second = First + 1,
            First = 1,
            Alias = Second,
        }
        public enum Narrow# : byte
        {
            High = 200,
            Low = 1,
        }
        public enum Commented#
        {
            // About b.
            B = 2,

            /// <summary>About a.</summary>
            A = 1,
        }
        public enum Single#
        {
            Only = 1,
        }
        public enum Empty#
        {
        }
        public enum Duplicate#
        {
            B = 2,
            A = 2,
            C = 1,
        }
        """,
        """
        public partial class Partial#
        {
            public void Part#(int value)
            {
            }
        }
        public partial class Partial#
        {
            public void Other#()
            {
            }
            public void Part#(string value)
            {
            }
        }
        """,
        """
        ##if DEBUG
        public void Conditional#(int value)
        {
        }
        ##endif
        public void Conditional#(string value)
        {
        }
        public void Between#()
        {
        }
        ##if !DEBUG
        public void Conditional#(long value)
        {
        }
        ##endif
        """,
    ];

    /// <summary>Statements aimed at SST1200 to SST1222.</summary>
    private static readonly string[] Statements =
    [
        """
        var clamped# = Math.Clamp(max: 5, min: 0, value: a);
        var rounded# = Math.Round(digits: 2, value: 1.5);
        a += clamped# + (int)rounded#;
        """,
        """
        var sub# = s.Substring(length: 0, startIndex: 0);
        var padded# = s.PadLeft(paddingChar: ' ', totalWidth: 4);
        a += sub#.Length + padded#.Length;
        """,
        """
        var ordered# = Math.Clamp(value: a, min: 0, max: 5);
        var mixed# = Math.Clamp(a, max: 5, min: 0);
        a += ordered# + mixed#;
        """,
        """
        var builder# = new StringBuilder(capacity: 4, maxCapacity: 100);
        var reversed# = new StringBuilder(maxCapacity: 100, capacity: 4);
        a += builder#.Capacity + reversed#.Capacity;
        """,
        """
        var list# = new List<int>(capacity: 4);
        list#.Insert(item: 1, index: 0);
        list#.Insert(index: 0, item: 2);
        a += list#.Count;
        """,
        """
        var tuple# = Tuple.Create(item2: 2, item1: 1);
        a += tuple#.Item1;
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
