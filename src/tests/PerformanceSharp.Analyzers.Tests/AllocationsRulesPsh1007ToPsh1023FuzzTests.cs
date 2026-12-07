// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes PSH1007, PSH1009 and PSH1018 to PSH1023 and their code fixes with generated programs.</summary>
public class AllocationsRulesPsh1007ToPsh1023FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Psh1007PassLargeReadonlyStructByInAnalyzer),
            typeof(Psh1009UnboundedStackallocAnalyzer),
            typeof(Psh1018RedundantParamsArrayAnalyzer),
            typeof(Psh1019UseAsSpanOverRangeIndexerAnalyzer),
            typeof(Psh1020PreferJaggedArraysAnalyzer),
            typeof(Psh1021ForcedGarbageCollectionAnalyzer),
            typeof(Psh1023PreferTupleOverAnonymousTypeAnalyzer),
        ],
        [
            typeof(Psh1007PassLargeReadonlyStructByInCodeFixProvider),
            typeof(Psh1018RedundantParamsArrayCodeFixProvider),
            typeof(Psh1019UseAsSpanOverRangeIndexerCodeFixProvider),
            typeof(Psh1023PreferTupleOverAnonymousTypeCodeFixProvider),
        ]);

    /// <summary>Class members aimed at PSH1007, PSH1009 and PSH1018 to PSH1023.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public int GuardedBuffer#(ReadOnlySpan<char> value)
        {
            if (value.Length is < 3 or > 20) return 0;
            Span<byte> buffer = stackalloc byte[value.Length];
            return buffer.Length;
        }

        public int UnsignedGuardedBuffer#(int length, bool reject)
        {
            if (reject || 128u < unchecked((uint)length)) return 0;
            Span<byte> buffer = stackalloc byte[length];
            return buffer.Length;
        }

        public int MinAndClampBounds#(int length, int budget)
        {
            Span<byte> runtimeMin = stackalloc byte[Math.Min(length, budget)];
            Span<byte> constantMin = stackalloc byte[Math.Min(256, length)];
            Span<byte> namedMin = stackalloc byte[Math.Min(val2: budget, val1: length)];
            Span<byte> nestedMin = stackalloc byte[Math.Min(length, Math.Min(budget, 64))];
            Span<byte> runtimeClamp = stackalloc byte[Math.Clamp(length, 0, budget)];
            Span<byte> constantClamp = stackalloc byte[int.Clamp(length, 0, 256)];
            Span<byte> typedMin = stackalloc byte[int.Min(length, budget)];
            return runtimeMin.Length + constantMin.Length + namedMin.Length + nestedMin.Length
                + runtimeClamp.Length + constantClamp.Length + typedMin.Length;
        }

        public int UnsignedGuardCanFallThrough#(int length, bool reject)
        {
            if (reject && (uint)length > 128) return 0;
            Span<byte> buffer = stackalloc byte[length];
            return buffer.Length;
        }

        public int GuardBeforeLoop#(int length, bool retry)
        {
            if (length > 20) return 0;
            while (retry)
            {
                Span<byte> buffer = stackalloc byte[length];
                return buffer.Length;
            }

            return length;
        }

        public int BypassedGuard#(int length)
        {
            if (length > 20) goto Allocate;
            length++;
        Allocate:
            return (stackalloc byte[length]).Length;
        }
        """,
        """
        public readonly struct Wide#
        {
            public readonly long A;
            public readonly long B;
            public readonly long C;
            public readonly long D;
            public readonly long E;

            public Wide#(long seed)
            {
                A = seed;
                B = seed;
                C = seed;
                D = seed;
                E = seed;
            }
        }

        public long Read#(Wide# value) => value.A + value.E;

        public long Explicit#(in Wide# value) => value.D;

        public long Generic#<T>(Wide# value, T extra) => value.A + (extra is null ? 0 : 1);
        """,
        """
        public readonly struct Wide#
        {
            public readonly long A;
            public readonly long B;
            public readonly long C;
            public readonly long D;
            public readonly long E;
        }

        public long Reassign#(Wide# value)
        {
            value = default;
            return value.A;
        }

        public long Captured#(Wide# value)
        {
            Func<long> read = () => value.B;
            return read();
        }

        public long ByRef#(ref Wide# value) => value.A;

        public void ByOut#(Wide# value, out long result) => result = value.C;

        public async Task<long> InAsync#(Wide# value)
        {
            await Task.Yield();
            return value.A;
        }

        public IEnumerable<long> InIterator#(Wide# value)
        {
            yield return value.A;
        }
        """,
        """
        public struct Mutable#
        {
            public long A;
            public long B;
            public long C;
            public long D;
            public long E;
        }

        public long Mutable#Read(Mutable# value) => value.A;
        """,
        """
        public readonly struct Mixed#
        {
            public readonly Guid Id;
            public readonly decimal Amount;
            public readonly string? Name;
            public readonly DateTime When;
            public readonly (int First, long Second) Pair;
            public readonly nint Handle;
            public readonly DayOfWeek Day;
            public readonly int? Maybe;
        }

        public decimal Total#(Mixed# value) => value.Amount;
        """,
        """
        public readonly record struct RecordWide#(long A, long B, long C, long D, long E);

        public long Sum#(RecordWide# value) => value.A + value.E;
        """,
        """
        public readonly struct Pair#<T> where T : struct
        {
            public readonly T First;
            public readonly T Second;
            public readonly T Third;
        }

        public long Generic#(Pair#<long> value) => value.First;
        """,
        """
        public readonly struct Small#
        {
            public readonly int A;
        }

        public int Tiny#(Small# value) => value.A;
        """,
        """
        private static int Sum#(params int[] values) => values.Length;

        public int ExplicitArray#() => Sum#(new int[] { 1, 2, 3 });

        public int InferredArray#() => Sum#(new[] { 1, 2 });

        public int Collection#() => Sum#([1, 2]);

        public int Variable#(int[] values) => Sum#(values);

        public int EmptyArray#() => Sum#(new int[0]);

        public int Sized#() => Sum#(new int[3]);

        public int Direct#() => Sum#(1, 2, 3);
        """,
        """
        private static T First#<T>(T seed, params T[] rest) => rest.Length > 0 ? rest[0] : seed;

        public int Leading#() => First#(1, new int[] { 2, 3 });

        public string Strings#() => First#("a", new string[] { "b" });

        // A comment between the call and its array.
        public int Trivia#() => First#(
            1,
            /* array */ new int[] { 2 });
        """,
        """
        public string Format#(string text) => string.Format("{0}-{1}", new object[] { text, 1 });

        public string Join#() => string.Join(",", new string[] { "a", "b" });

        public string Combine#() => Path.Combine(new string[] { "a", "b" });

        public string Concat#(string left) => string.Concat(new string[] { left, "x" });

        public void Write#() => Console.WriteLine("{0} {1}", new object[] { 1, 2 });
        """,
        """
        private static int Count#(ReadOnlySpan<int> span) => span.Length;

        public int Argument#(int[] data) => Count#(data[1..]);

        public int ArgumentBounded#(int[] data) => Count#(data[1..3]);

        public int FromEnd#(int[] data) => Count#(data[^2..]);

        public int RangeVariable#(int[] data)
        {
            Range range = 1..2;
            return Count#(data[range]);
        }
        """,
        """
        public ReadOnlySpan<int> Returned#(int[] data) => data[1..3];

        public ReadOnlyMemory<int> Memory#(int[] data)
        {
            ReadOnlyMemory<int> tail = data[^2..];
            return tail;
        }

        public int Local#(int[] data)
        {
            ReadOnlySpan<int> head = data[..2];
            return head.Length;
        }

        public int Copy#(int[] data)
        {
            var copy = data[1..];
            return copy.Length;
        }

        public int Text#(string text)
        {
            ReadOnlySpan<char> tail = text[1..];
            return tail.Length;
        }

        public int Generic#<T>(T[] data)
        {
            ReadOnlySpan<T> tail = data[1..];
            return tail.Length;
        }
        """,
        """
        private int[,] _grid# = new int[3, 3];

        public int[,,] Cube#() => new int[2, 2, 2];

        public int Read#(int[,] matrix) => matrix[0, 0];

        private int[][] _jagged# = new int[3][];

        private int[,] _literal# = { { 1, 2 }, { 3, 4 } };

        public int Local#()
        {
            int[,] table = new int[2, 2];
            table[0, 0] = 1;
            return table.GetLength(0);
        }

        public Array Object#() => Array.CreateInstance(typeof(int), 2, 2);
        """,
        """
        public void Collect#()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        public void CollectGeneration#() => GC.Collect(2, GCCollectionMode.Forced, true);

        public void Qualified#() => System.GC.Collect();

        public long Total#() => GC.GetTotalMemory(false);

        private static class Fake#
        {
            internal static class GC
            {
                internal static void Collect()
                {
                }
            }

            public static void Run() => GC.Collect();
        }
        """,
        """
        public int Pair#(int left, int right)
        {
            var pair = new { Left = left, Right = right };
            return pair.Left + pair.Right;
        }

        public int Inferred#(string text)
        {
            var item = new { text, text.Length };
            return item.Length;
        }

        public object Escapes#(int value)
        {
            var item = new { Value = value, Doubled = value * 2 };
            return item;
        }

        public int Single#(int value)
        {
            var one = new { value };
            return one.value;
        }
        """,
        """
        public int InLoop#(int[] values)
        {
            var total = 0;
            foreach (var value in values)
            {
                var entry = new { Index = total, Value = value };
                total += entry.Index + entry.Value;
            }

            return total;
        }

        public int Nested#(int value)
        {
            var outer = new { Inner = new { A = value, B = value }, C = value };
            return outer.Inner.A + outer.C;
        }

        public int Lambda#(int value)
        {
            var point = new { X = value, Y = value };
            Func<int> read = () => point.X;
            return read();
        }

        public bool Equal#(int value)
        {
            var left = new { X = value, Y = value };
            var right = new { X = value, Y = value };
            return left.Equals(right);
        }

        public int With#(int value)
        {
            var left = new { X = value, Y = value };
            var moved = left with { X = 1 };
            return moved.X + moved.Y;
        }
        """,
    ];

    /// <summary>Statements aimed at PSH1007 and PSH1018 to PSH1023.</summary>
    private static readonly string[] Statements =
    [
        """
        a += Params#(new int[] { a, 1 });
        int Params#(params int[] values) => values.Length;
        """,
        """
        ReadOnlyMemory<int> view# = xs[1..];
        a += view#.Length;
        """,
        """
        var grid# = new int[2, 2];
        grid#[0, 0] = a;
        a = grid#[0, 0];
        """,
        """
        int[][] jagged# = new int[2][];
        jagged#[0] = xs;
        a += jagged#[0].Length;
        """,
        """
        GC.Collect();
        GC.WaitForPendingFinalizers();
        """,
        "GC.Collect(1, GCCollectionMode.Optimized);",
        "GC.KeepAlive(s);",
        """
        var pair# = new { First = a, Second = s };
        a = pair#.First + pair#.Second.Length;
        """,
        """
        var single# = new { a };
        a = single#.a;
        """,
        """
        var nested# = new { Inner = new { Value = a, Text = s }, Count = xs.Length };
        a += nested#.Inner.Value + nested#.Count;
        """,
        """
        var tuple# = new { Left = a, Right = xs.Length };
        Func<int> read# = () => tuple#.Left + tuple#.Right;
        a = read#();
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
