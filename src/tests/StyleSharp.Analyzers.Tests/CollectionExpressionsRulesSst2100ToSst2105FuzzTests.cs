// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the collection expression analyzers from SST2100 to SST2105 with generated programs.</summary>
public class CollectionExpressionsRulesSst2100ToSst2105FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(CollectionExpressionAdvancedAnalyzer),
            typeof(Sst2100EmptyCollectionExpressionAnalyzer),
            typeof(Sst2101ExplicitCollectionExpressionAnalyzer),
        ],
        [
            typeof(CollectionExpressionBuilderCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2100 to SST2105.</summary>
    private static readonly string[] ClassMembers =
    [
        "public int[] EmptyArray# = Array.Empty<int>();",
        "public List<int> EmptyList# = new List<int>();",
        "public List<int> EmptyListTarget# = new();",
        "public int[] EmptyNewArray# = new int[0];",
        "public int[] EmptyNewArrayInit# = new int[] { };",
        "public int[] EmptyImplicit# = new[] { 1 }[..0];",
        "public IEnumerable<int> EmptyEnumerable# = Enumerable.Empty<int>();",
        "public IReadOnlyList<int> EmptyReadOnly# = Array.Empty<int>();",
        "public HashSet<int> EmptySet# = new HashSet<int>();",
        "public Dictionary<int, int> EmptyMap# = new Dictionary<int, int>();",
        "public ReadOnlySpan<int> EmptySpan# => Array.Empty<int>();",
        "public int[] EmptyProperty# { get; } = Array.Empty<int>();",
        "public int[] EmptyExpressionBody#() => Array.Empty<int>();",
        "public List<int> EmptyListExpressionBody#() => new List<int>();",
        "public List<int> EmptyListCapacity#() => new List<int>(8);",
        "public List<string?> EmptyNullableList#() => new List<string?>();",
        "public int[] EmptyArgument#() => Pass#(Array.Empty<int>());\n\nprivate static int[] Pass#(int[] values) => values;",
        "public int[] EmptyTernary#(bool flag) => flag ? Array.Empty<int>() : new int[] { 1 };",
        "public int[] Values# = new[] { 1, 2, 3 };",
        "public int[] ValuesExplicit# = new int[] { 1, 2, 3 };",
        "public string[] Names# = new string[] { \"a\", \"b\" };",
        "public string[] NamesImplicit# = new[] { \"a\", \"b\" };",
        "public int[][] Jagged# = new int[][] { new[] { 1 }, new[] { 2 } };",
        "public int[,] Rectangular# = new int[,] { { 1, 2 }, { 3, 4 } };",
        "public List<int> Initialized# = new List<int> { 1, 2, 3 };",
        "public List<int> InitializedParens# = new List<int>() { 1, 2, 3 };",
        "public HashSet<int> InitializedSet# = new HashSet<int> { 1, 2 };",
        "public Dictionary<int, string> InitializedMap# = new Dictionary<int, string> { [1] = \"a\", [2] = \"b\" };",
        "public Dictionary<int, string> InitializedPairs# = new Dictionary<int, string> { { 1, \"a\" } };",
        "public IEnumerable<int> Enumerable# = new int[] { 1, 2 };",
        "public IReadOnlyList<int> ReadOnly# = new[] { 1, 2 };",
        "public IList<int> Interface# = new List<int> { 1 };",
        "public ICollection<int> CollectionInterface# = new List<int>();",
        "public Span<int> SpanValue#() => new int[] { 1, 2 };",
        "public ReadOnlySpan<int> ReadOnlySpanValue#() => new int[] { 1, 2 };",
        "public int[] Argument#() => Pass#(new[] { 1, 2 });\n\nprivate static int[] Pass#(int[] values) => values;",
        "public int[] Return#() { return new int[] { 1, 2 }; }",
        "public int[] Mixed#(int x) => new[] { x, 2, 3 };",
        "public object ObjectArray#() => new[] { 1, 2 };",
        "public object ObjectTarget#() => new int[] { 1, 2 };",
        "public int Sum#()\n{\n    Span<int> values = stackalloc int[] { 1, 2, 3 };\n    return values[0] + values[1] + values[2];\n}",
        "public int SumReadOnly#()\n{\n    ReadOnlySpan<int> values = stackalloc int[] { 1, 2, 3 };\n    return values[0];\n}",
        "public int SumImplicit#()\n{\n    Span<int> values = stackalloc[] { 1, 2, 3 };\n    return values[0];\n}",
        "public int SumSized#()\n{\n    Span<int> values = stackalloc int[3];\n    return values.Length;\n}",
        "public System.Collections.Immutable.ImmutableArray<int> Immutable# = System.Collections.Immutable.ImmutableArray.Create(1, 2, 3);",
        "public System.Collections.Immutable.ImmutableArray<int> ImmutableEmpty# = System.Collections.Immutable.ImmutableArray<int>.Empty;",
        "public System.Collections.Immutable.ImmutableArray<int> ImmutableFromArray# = System.Collections.Immutable.ImmutableArray.Create(new[] { 1, 2 });",
        "public System.Collections.Immutable.ImmutableList<int> ImmutableList# = System.Collections.Immutable.ImmutableList.Create(1, 2);",
        "public System.Collections.Immutable.ImmutableHashSet<int> ImmutableSet# = System.Collections.Immutable.ImmutableHashSet.Create(1, 2);",
        "public System.Collections.Immutable.ImmutableArray<int> ImmutableToArray# = System.Collections.Immutable.ImmutableArray.ToImmutableArray(new[] { 1, 2 });",
        """
        public System.Collections.Immutable.ImmutableArray<int> Builder#()
        {
            var builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<int>();
            builder.Add(1);
            builder.Add(2);
            return builder.ToImmutable();
        }
        """,
        """
        public System.Collections.Immutable.ImmutableArray<int> BuilderAddRange#(int[] items)
        {
            var builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<int>();
            builder.AddRange(items);
            builder.Add(3);
            return builder.ToImmutable();
        }
        """,
        """
        public System.Collections.Immutable.ImmutableArray<int> BuilderAfterWork#(int[] items)
        {
            var total = items.Length;
            Console.WriteLine(total);
            var builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<int>();
            builder.Add(total);
            builder.Add(2);
            return builder.ToImmutable();
        }
        """,
        """
        public System.Collections.Immutable.ImmutableArray<int> BuilderAfterDeclarations#(int[] items)
        {
            var first = items.Length;
            var second = first + 1;
            var builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<int>();
            builder.Add(first);
            builder.AddRange(items);
            builder.Add(second);
            return builder.ToImmutable();
        }
        """,
        """
        public System.Collections.Immutable.ImmutableArray<int> BuilderInterleaved#()
        {
            var builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<int>();
            builder.Add(1);
            Console.WriteLine(builder.Count);
            builder.Add(2);
            return builder.ToImmutable();
        }
        """,
        """
        public System.Collections.Immutable.ImmutableArray<int> BuilderCapacity#()
        {
            var builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<int>(2);
            builder.Add(1);
            return builder.ToImmutable();
        }
        """,
        """
        public System.Collections.Immutable.ImmutableArray<int> BuilderMoved#()
        {
            var builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<int>();
            builder.Add(1);
            var other = builder;
            other.Add(2);
            return builder.ToImmutable();
        }
        """,
        "public List<int> ToList# = new[] { 1, 2, 3 }.ToList();",
        "public int[] ToArray# = new List<int> { 1, 2 }.ToArray();",
        "public int[] ToArrayEmpty# = new List<int>().ToArray();",
        "public int[] ToArrayEnumerable# = Enumerable.Range(0, 3).ToArray();",
        "public List<int> ToListOfRange# = Enumerable.Range(0, 3).ToList();",
        "public HashSet<int> ToHashSet# = new[] { 1, 2 }.ToHashSet();",
        "public List<int> ConcatToList#(int[] left, int[] right) => left.Concat(right).ToList();",
        "public int[] SpreadCopy#(int[] left) => left.ToArray();",
        "public List<int> Copy#(List<int> source) => new List<int>(source);",
        "public List<int> CopyEnumerable#(IEnumerable<int> source) => new List<int>(source);",
        "public List<int> CopyArray#(int[] source) => source.ToList();",
        """
        public List<int> Appended#(int[] source)
        {
            var result = new List<int>();
            result.AddRange(source);
            result.Add(4);
            return result;
        }
        """,
        """
        public int[] Preprocessed#(int[] source)
        {
            // comment before
            return new int[] /* inline */ { 1, 2, /* trailing */ };
        }
        """,
        """
        public sealed class Holder#
        {
            public int[] Items { get; init; } = new int[] { 1 };

            public List<int> Entries { get; init; } = new List<int>();

            public Holder#(int[] items) { Items = items; }
        }

        public Holder# Make#() => new Holder#(new int[] { 1, 2 }) { Items = new[] { 3 }, Entries = new List<int> { 4 } };
        """,
        """
        public void Overloaded#(int[] values) { }

        public void Overloaded#(IEnumerable<int> values) { }

        public void CallOverloaded#()
        {
            Overloaded#(new[] { 1, 2 });
            Overloaded#(new List<int> { 1 });
            Overloaded#(Array.Empty<int>());
        }
        """,
        """
        public void Params#(params int[] values) { }

        public void CallParams#()
        {
            Params#(new[] { 1, 2 });
            Params#(Array.Empty<int>());
            Params#();
        }
        """,
        """
        public void Var#()
        {
            var inferred = new[] { 1, 2 };
            var empty = Array.Empty<int>();
            var list = new List<int>();
            var set = new HashSet<int> { 1 };
            Console.WriteLine(inferred.Length + empty.Length + list.Count + set.Count);
        }
        """,
        """
        public void Foreach#()
        {
            foreach (var item in new[] { 1, 2, 3 })
            {
                Console.WriteLine(item);
            }

            foreach (var item in new List<int> { 1 })
            {
                Console.WriteLine(item);
            }
        }
        """,
        """
        public bool Contains#(int value) => new[] { 1, 2, 3 }.Contains(value);
        """,
        """
        public int Count#() => new[] { 1, 2, 3 }.Length + new List<int> { 1 }.Count;
        """,
        """
        public sealed record RecordWithList#(List<int> Items)
        {
            public List<int> Other { get; init; } = new List<int>();

            public int[] Values { get; init; } = new[] { 1 };
        }
        """,
        """
        public int[] Static#(bool flag)
        {
            static int[] Make() => new[] { 1, 2 };
            return flag ? Make() : Array.Empty<int>();
        }
        """,
        """
        public void Lambda#()
        {
            Func<int[]> make = () => new int[] { 1, 2 };
            Func<List<int>> empty = () => new List<int>();
            Console.WriteLine(make().Length + empty().Count);
        }
        """,
        """
        public void Nullable#()
        {
            int[]? maybe = new int[] { 1 };
            List<int>? list = new List<int>();
            Console.WriteLine(maybe.Length + list.Count);
        }
        """,
        """
        public void Generic#<T>(T first, T second)
        {
            T[] pair = new T[] { first, second };
            List<T> list = new List<T> { first };
            T[] none = Array.Empty<T>();
            Console.WriteLine(pair.Length + list.Count + none.Length);
        }
        """,
    ];

    /// <summary>Statements aimed at SST2100 to SST2105.</summary>
    private static readonly string[] Statements =
    [
        "var empty# = Array.Empty<int>();\na += empty#.Length;",
        "var list# = new List<int>();\na += list#.Count;",
        "int[] zero# = new int[0];\na += zero#.Length;",
        "int[] values# = new[] { 1, 2, 3 };\na += values#.Length;",
        "int[] explicit# = new int[] { 1, 2, 3 };\na += explicit#.Length;",
        "List<int> list# = new List<int> { 1, 2, 3 };\na += list#.Count;",
        "var set# = new HashSet<int> { 1, 2 };\na += set#.Count;",
        "var map# = new Dictionary<int, int> { [1] = 2 };\na += map#.Count;",
        "var copy# = xs.ToList();\na += copy#.Count;",
        "var array# = new List<int> { 1 }.ToArray();\na += array#.Length;",
        "var list# = new[] { 1, 2, 3 }.ToList();\na += list#.Count;",
        "var immutable# = System.Collections.Immutable.ImmutableArray.Create(1, 2, 3);\na += immutable#.Length;",
        "var builder# = System.Collections.Immutable.ImmutableArray.CreateBuilder<int>();\nbuilder#.Add(1);\nbuilder#.Add(a);\na += builder#.ToImmutable().Length;",
        "foreach (var item# in new[] { 1, 2 })\n{\n    a += item#;\n}",
        "a += new[] { 1, 2, 3 }.Sum();",
        "a += new List<int> { 1 }.Count;",
        "a += Array.Empty<string>().Length;",
        "a += string.Join(\",\", new[] { \"a\", \"b\" }).Length;",
        "var concat# = xs.Concat(new[] { 1 }).ToArray();\na += concat#.Length;",
        "var combined# = new List<int>(xs);\ncombined#.Add(a);\na = combined#.Count;",
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
