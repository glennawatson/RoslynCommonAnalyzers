// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST2260 to SST2293 modern syntax analyzers and their code fixes with generated programs.</summary>
public class ModernSyntaxRulesSst2260ToSst2293FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst2260RemoveRedundantAsCastAnalyzer),
            typeof(Sst2261UseExclusiveOrAnalyzer),
            typeof(Sst2263HoistLoopConditionAnalyzer),
            typeof(Sst2264UseNamedEnumMemberAnalyzer),
            typeof(Sst2265FoldFluentCallChainAnalyzer),
            typeof(Sst2270ArrayCreationTypeStyleAnalyzer),
            typeof(Sst2273PreferGuardClauseAnalyzer),
            typeof(Sst2274AsAssignmentToIsPatternAnalyzer),
            typeof(Sst2282ReferenceEqualsNullPatternAnalyzer),
            typeof(Sst2283FoldGuardIntoAssignedValueAnalyzer),
            typeof(Sst2284UseIncrementOperatorAnalyzer),
            typeof(Sst2288UseLogicalOperatorAnalyzer),
            typeof(Sst2291CharSpanConstantPatternAnalyzer),
            typeof(Sst2292TimeSpanZeroAnalyzer),
            typeof(Sst2293OperatingSystemCheckAnalyzer),
        ],
        [
            typeof(Sst2260RemoveRedundantAsCastCodeFixProvider),
            typeof(Sst2261UseExclusiveOrCodeFixProvider),
            typeof(Sst2263HoistLoopConditionCodeFixProvider),
            typeof(Sst2264UseNamedEnumMemberCodeFixProvider),
            typeof(Sst2265FoldFluentCallChainCodeFixProvider),
            typeof(Sst2270ArrayCreationTypeStyleCodeFixProvider),
            typeof(Sst2273PreferGuardClauseCodeFixProvider),
            typeof(Sst2274AsAssignmentToIsPatternCodeFixProvider),
            typeof(Sst2282ReferenceEqualsNullPatternCodeFixProvider),
            typeof(Sst2283FoldGuardIntoAssignedValueCodeFixProvider),
            typeof(Sst2284UseIncrementOperatorCodeFixProvider),
            typeof(Sst2288UseLogicalOperatorCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2260 to SST2293.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public int? RedundantAs#(string text) => (text as string)?.Length;
        public string? RedundantAsLocal#(string text)
        {
            var same = text as string;
            return same;
        }
        public string? NeededAs#(object value) => value as string;
        public T? GenericAs#<T>(T value) where T : class => value as T;
        """,
        """
        public bool Exclusive#(bool left, bool right) => (left || right) && !(left && right);
        public bool ExclusiveReordered#(bool left, bool right) => !(left && right) && (left || right);
        public bool ExclusiveExpanded#(bool left, bool right) => (left && !right) || (!left && right);
        public bool NotExclusive#(bool left, bool right) => (left || right) && !(left && left);
        public bool? NullableExclusive#(bool? left, bool? right) => (left == true || right == true) && !(left == true && right == true);
        """,
        """
        public int Hoist#(int[] items)
        {
            var total = 0;
            for (var i = 0; i < items.Length; i++)
            {
                total += items[i];
            }

            return total;
        }
        public int HoistList#(List<int> items)
        {
            var total = 0;
            for (var i = 0; i < items.Count; i++)
            {
                total += items[i];
            }

            return total;
        }
        public int HoistMutating#(List<int> items)
        {
            var total = 0;
            for (var i = 0; i < items.Count; i++)
            {
                if (items[i] > 3)
                {
                    items.RemoveAt(i);
                }

                total++;
            }

            return total;
        }
        public int HoistWhile#(string text)
        {
            var i = 0;
            while (i < text.Length)
            {
                i++;
            }

            return i;
        }
        public int HoistCall#(string text)
        {
            var count = 0;
            for (var i = 0; i < text.IndexOf('x'); i++)
            {
                count++;
            }

            return count;
        }
        """,
        """
        public enum Color#
        {
            Red = 0,
            Green = 1,
            Blue = 2,
        }

        [Flags]
        public enum Options#
        {
            None = 0,
            First = 1,
            Second = 2,
            Both = 3,
        }

        public Color# PickColor#() => (Color#)1;
        public Color# PickUnknown#() => (Color#)7;
        public Options# PickOptions#() => (Options#)3;
        public Options# PickNone#() => (Options#)0;
        public Color# Convert#(int value) => (Color#)value;
        public bool IsGreen#(Color# color) => color == (Color#)1;
        """,
        """
        public string Fluent#()
        {
            var builder = new StringBuilder();
            builder.Append("a");
            builder.Append("b");
            builder.AppendLine();
            return builder.ToString();
        }
        public string FluentSeparated#()
        {
            var builder = new StringBuilder();
            builder.Append("a");
            // A comment between the calls.
            builder.Append("b");
            var length = builder.Length;
            builder.Append(length);
            return builder.ToString();
        }
        public string FluentOptions#(int count)
        {
            var list = new List<int>();
            for (var i = 0; i < count; i++)
            {
                list.Add(i);
            }

            list.Sort();
            list.Reverse();
            return string.Join(",", list);
        }
        """,
        """
        public int[] ExplicitArray#() => new int[] { 1, 2, 3 };
        public int[] ImplicitArray#() => new[] { 1, 2, 3 };
        public string[] InitializerArray#() => new string[] { "a", "b" };
        public int[] SizedArray#() => new int[4];
        public int[][] Jagged#() => new int[][] { new[] { 1 }, new int[] { 2 } };
        public int[,] Rectangular#() => new int[,] { { 1, 2 }, { 3, 4 } };
        public object[] Mixed#() => new object[] { 1, "two", 3.0 };
        public int[] Bare# = { 1, 2, 3 };
        public IEnumerable<int> Numbers#() => new int[] { 1, 2 };
        """,
        """
        public void Guard#(string? text)
        {
            if (text != null)
            {
                Console.WriteLine(text);
                Console.WriteLine(text.Length);
            }
        }
        public int GuardReturn#(string? text)
        {
            if (text is not null)
            {
                var length = text.Length;
                return length * 2;
            }

            return 0;
        }
        public void GuardElse#(int value)
        {
            if (value > 0)
            {
                Console.WriteLine(value);
                Console.WriteLine(value + 1);
            }
            else
            {
                Console.WriteLine("none");
            }
        }
        public void GuardLoop#(int[] values)
        {
            foreach (var value in values)
            {
                if (value > 0)
                {
                    Console.WriteLine(value);
                    Console.WriteLine(value + 1);
                }
            }
        }
        public void GuardTrailing#(int value)
        {
            if (value > 0)
            {
                Console.WriteLine(value);
            }

            Console.WriteLine("after");
        }
        public int GuardExpression#(int value) => value > 0 ? value : 0;
        """,
        """
        public int AsAssign#(object value)
        {
            var text = value as string;
            if (text != null)
            {
                return text.Length;
            }

            return 0;
        }
        public int AsAssignNegated#(object value)
        {
            var text = value as string;
            if (text is null)
            {
                return -1;
            }

            return text.Length;
        }
        public int AsAssignReused#(object value)
        {
            var text = value as string;
            if (text != null)
            {
                return text.Length;
            }

            return text == null ? 0 : 1;
        }
        public int AsAssignElse#(object value)
        {
            string? text;
            text = value as string;
            if (text != null && text.Length > 2)
            {
                return text.Length;
            }
            else
            {
                return 0;
            }
        }
        public int AsAssignValueType#(object value)
        {
            var number = value as int?;
            if (number != null)
            {
                return number.Value;
            }

            return 0;
        }
        """,
        """
        public bool RefEq#(string? text) => object.ReferenceEquals(text, null);
        public bool RefEqReversed#(string? text) => object.ReferenceEquals(null, text);
        public bool RefEqNegated#(string? text) => !object.ReferenceEquals(text, null);
        public bool RefEqBare#(string? text) => ReferenceEquals(text, null);
        public bool RefEqTwo#(string? text, string? other) => ReferenceEquals(text, other);
        public bool RefEqCall#(object[] items) => object.ReferenceEquals(items.FirstOrDefault(), null);
        """,
        """
        public string? FoldGuard#(string? text)
        {
            string? value;
            if (text != null)
            {
                value = text.Trim();
            }
            else
            {
                value = null;
            }

            return value;
        }
        public int FoldGuardNumber#(int input)
        {
            int result;
            if (input > 0)
            {
                result = input;
            }
            else
            {
                result = 0;
            }

            return result;
        }
        public string FoldGuardUnrelated#(string? text)
        {
            var value = string.Empty;
            if (text != null)
            {
                value = text;
            }

            return value;
        }
        """,
        """
        public int Increment#(int value)
        {
            value = value + 1;
            value = 1 + value;
            value += 1;
            value = value - 1;
            value -= 1;
            return value;
        }
        public int[] IncrementElement#(int[] values)
        {
            values[0] = values[0] + 1;
            values[1] = values[2] + 1;
            values[values.Length - 1] += 1;
            return values;
        }
        public long IncrementWide#(long value, byte small)
        {
            value = value + 1;
            small = (byte)(small + 1);
            return value + small;
        }
        public int IncrementField# = 0;
        public void IncrementMember#()
        {
            IncrementField# = IncrementField# + 1;
            this.IncrementField# = this.IncrementField# - 1;
        }
        """,
        """
        public bool Logical#(int value) => value > 0 ? value < 10 : false;
        public bool LogicalOr#(int value) => value > 0 ? true : value < -10;
        public bool LogicalNot#(int value) => value > 0 ? false : value > -5;
        public bool LogicalKept#(int value) => value > 0 ? value < 10 : value > 100;
        public bool? LogicalNullable#(bool? value, int other) => other > 0 ? value : false;
        """,
        """
        public bool Span#(string text)
        {
            ReadOnlySpan<char> span = text;
            return span.SequenceEqual("ab") || span == "cd" || span is "ef";
        }
        public bool SpanOrdinal#(string text) => MemoryExtensions.Equals(text.AsSpan(), "ab", StringComparison.Ordinal);
        public bool SpanSwitch#(ReadOnlySpan<char> span) => span switch
        {
            "a" => true,
            "b" => true,
            _ => false,
        };
        public bool SpanChar#(ReadOnlySpan<char> span) => span.Length == 1 && span[0] == 'a';
        """,
        """
        public TimeSpan Zero#() => new TimeSpan(0);
        public TimeSpan ZeroSeconds#() => TimeSpan.FromSeconds(0);
        public TimeSpan ZeroMilliseconds#() => TimeSpan.FromMilliseconds(0);
        public TimeSpan ZeroDefault#() => default;
        public TimeSpan ZeroTicks#() => TimeSpan.FromTicks(0);
        public TimeSpan NonZero#() => TimeSpan.FromSeconds(2);
        public bool IsZero#(TimeSpan value) => value == TimeSpan.Zero || value == new TimeSpan();
        """,
        """
        public bool Windows#() => System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows);
        public bool Linux#() => System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Linux);
        public bool Mac#() => System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.OSX);
        public bool Bsd#() => System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.FreeBSD);
        public bool Custom#() => System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Create("PLAN9"));
        public bool Own#() => OperatingSystem.IsWindows();
        """,
    ];

    /// <summary>Statements aimed at SST2260 to SST2293.</summary>
    private static readonly string[] Statements =
    [
        """
        string same# = s;
        var cast# = same# as string;
        a += cast#?.Length ?? 0;
        """,
        """
        var left# = a > 1;
        var right# = a < 9;
        if ((left# || right#) && !(left# && right#))
        {
            a++;
        }
        """,
        """
        for (var i# = 0; i# < xs.Length; i#++)
        {
            a += xs[i#];
        }
        for (var j# = 0; j# < s.Length; j#++)
        {
            a += s[j#];
        }
        """,
        """
        var builder# = new StringBuilder();
        builder#.Append("x");
        builder#.Append(a);
        builder#.Append(s);
        a += builder#.Length;
        """,
        """
        var list# = new List<int>();
        list#.Add(1);
        list#.Add(2);
        list#.AddRange(xs);
        a += list#.Count;
        """,
        """
        var array# = new int[] { 1, 2, 3 };
        var implicit# = new[] { a, a + 1 };
        var strings# = new string[] { s };
        a += array#.Length + implicit#.Length + strings#.Length;
        """,
        """
        object boxed# = s;
        var text# = boxed# as string;
        if (text# != null)
        {
            a += text#.Length;
        }
        """,
        """
        object boxedNegated# = s;
        var textNegated# = boxedNegated# as string;
        if (textNegated# is null)
        {
            a--;
        }
        else
        {
            a += textNegated#.Length;
        }
        """,
        """
        if (object.ReferenceEquals(s, null))
        {
            a--;
        }
        if (!ReferenceEquals(null, s))
        {
            a++;
        }
        """,
        """
        int pick#;
        if (a > 2)
        {
            pick# = a;
        }
        else
        {
            pick# = 0;
        }

        a += pick#;
        """,
        """
        a = a + 1;
        a = a - 1;
        a += 1;
        a -= 1;
        xs[0] = xs[0] + 1;
        """,
        """
        var flag# = a > 0 ? a < 10 : false;
        var other# = a > 0 ? true : a < -10;
        if (flag# || other#)
        {
            a++;
        }
        """,
        """
        ReadOnlySpan<char> span# = s;
        if (span# == "ab" || span#.SequenceEqual("cd") || span# is "ef")
        {
            a++;
        }
        """,
        """
        var zero# = new TimeSpan(0);
        var seconds# = TimeSpan.FromSeconds(0);
        var delay# = TimeSpan.FromMilliseconds(a);
        a += (int)(zero# + seconds# + delay#).TotalMilliseconds;
        """,
        """
        var windows# = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows);
        var linux# = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Linux);
        if (windows# || linux#)
        {
            a++;
        }
        """,
        """
        var counter# = 0;
        while (counter# < a)
        {
            if (counter# == 3)
            {
                counter# += 2;
                continue;
            }

            counter#++;
        }
        """,
        """
        var cursor# = 0;
        while (cursor# < xs.Length)
        {
            var width# = Math.Min(2, xs.Length - cursor#);
            a += width#;
            cursor# += width#;
        }
        """,
        """
        var down# = a;
        while (down# > 0)
        {
            down#--;
            a += down#;
        }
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
