// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the collection analyzers and code fixes PSH1100 to PSH1124 with generated programs.</summary>
public class CollectionsRulesPsh1100ToPsh1124FuzzTests
{
    /// <summary>The collection analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(LinqUsageAnalyzer),
            typeof(LinqChainAnalyzer),
            typeof(CollectionNativeMethodAnalyzer),
            typeof(Psh1103UseCountPropertyAnalyzer),
            typeof(Psh1104UseTryGetValueAnalyzer),
            typeof(Psh1105AvoidDoubleLookupAnalyzer),
            typeof(Psh1106UseIndexerForElementAccessAnalyzer),
            typeof(Psh1112SeedCollectionFromSourceAnalyzer),
            typeof(Psh1113UseNaturalOrderAnalyzer),
            typeof(Psh1114FreezeStaticLookupsAnalyzer),
            typeof(Psh1115SingleProbeInsertAnalyzer),
            typeof(Psh1117UseIsEmptyAnalyzer),
            typeof(Psh1118TakeExtremeWithoutSortingAnalyzer),
            typeof(Psh1120DoNotMaterializeToEnumerateAnalyzer),
            typeof(Psh1122UseSortedSetExtremePropertyAnalyzer),
            typeof(Psh1124UseLinkedListEndPropertyAnalyzer),
        ],
        [
            typeof(LinqUsageCodeFixProvider),
            typeof(Psh1103UseCountPropertyCodeFixProvider),
            typeof(Psh1104UseTryGetValueCodeFixProvider),
            typeof(Psh1105AvoidDoubleLookupCodeFixProvider),
            typeof(Psh1106UseIndexerForElementAccessCodeFixProvider),
            typeof(Psh1112SeedCollectionFromSourceCodeFixProvider),
            typeof(Psh1113UseNaturalOrderCodeFixProvider),
            typeof(Psh1114FreezeStaticLookupsCodeFixProvider),
            typeof(Psh1115SingleProbeInsertCodeFixProvider),
            typeof(Psh1117UseIsEmptyCodeFixProvider),
            typeof(Psh1118TakeExtremeWithoutSortingCodeFixProvider),
            typeof(Psh1120DoNotMaterializeToEnumerateCodeFixProvider),
            typeof(Psh1122UseSortedSetExtremePropertyCodeFixProvider),
            typeof(Psh1124UseLinkedListEndPropertyCodeFixProvider),
        ]);

    /// <summary>Class members aimed at PSH1100 to PSH1124.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public int First#(List<int> items) => items.Where(x => x > 1).First();
        public bool Any#(IEnumerable<int> items) => items.Where(x => x > 1).Any();
        public int Count#(int[] items) => items.Where(x => x > 1).Count();
        public int FirstOr#(IEnumerable<int> items) => items.Where(x => x > 1).FirstOrDefault();
        public int LastOr#(IEnumerable<int> items) => items.Where(x => x > 1).LastOrDefault();
        public int Single#(IEnumerable<int> items) => items.Where(x => x > 1).SingleOrDefault();
        public long Long#(IEnumerable<int> items) => items.Where(x => x > 1).LongCount();
        """,
        """
        public int Indexed#(IEnumerable<int> items) => items.Where((x, i) => i > x).First();
        public int Both#(IEnumerable<int> items) => items.Where(x => x > 1).First(y => y < 9);
        public int Query#(IEnumerable<int> items) => (from x in items where x > 1 select x).First();
        public int Chain#(IEnumerable<int> items) =>
            items
                // keep the large ones
                .Where(x => x > 1) /* filter */
                .First(); // first
        """,
        """
        public IEnumerable<string> Cast#(IEnumerable<object> items) => items.Where(x => x is string).Cast<string>();
        public IEnumerable<string> Select#(IEnumerable<object> items) => items.Where(x => x is string).Select(x => (string)x);
        public IEnumerable<string> Pattern#(IEnumerable<object> items) => items.Where(x => x is string text).Cast<string>();
        public IEnumerable<string> Negated#(IEnumerable<object> items) => items.Where(x => !(x is string)).Cast<string>();
        public IEnumerable<string> OfType#(IEnumerable<object> items) => items.OfType<string>();
        """,
        """
        public IEnumerable<int> Sorted#(IEnumerable<int> items) => items.OrderBy(x => x).Where(x => x > 1);
        public IEnumerable<int> Then#(IEnumerable<int> items) => items.OrderBy(x => x).OrderBy(x => -x);
        public IEnumerable<int> Merge#(IEnumerable<int> items) => items.Where(x => x > 1).Where(x => x < 9);
        public bool Exists#(List<int> items) => items.Any(x => x == 3);
        public int Find#(int[] items) => items.FirstOrDefault(x => x > 1);
        public bool All#(List<int> items) => items.All(x => x > 1);
        public bool Contains#(IEnumerable<int> items, int value) => items.Any(x => x == value);
        """,
        """
        public int Count#(List<int> items) => items.Count();
        public bool Any#(int[] items) => items.Any();
        public bool Collection#(ICollection<int> items) => items.Any();
        public bool Positive#(List<int> items) => items.Count() > 0;
        public bool Zero#(List<int> items) => items.Count() == 0;
        public bool Different#(List<int> items) => items.Count() != 0;
        public bool AtLeast#(List<int> items) => items.Count() >= 1;
        public bool Lazy#(IEnumerable<int> items) => items.Count() > 0;
        public bool None#(HashSet<int> items) => !items.Any();
        public int Predicate#(List<int> items) => items.Count(x => x > 1);
        public long Long#(int[] items) => items.LongCount();
        """,
        """
        public int Get#(Dictionary<string, int> d, string k) { if (d.ContainsKey(k)) { return d[k]; } return 0; }
        public int Ternary#(Dictionary<string, int> d, string k) => d.ContainsKey(k) ? d[k] : -1;
        public bool And#(Dictionary<string, int> d, string k) => d.ContainsKey(k) && d[k] > 3;
        public int Negated#(Dictionary<string, int> d, string k) { if (!d.ContainsKey(k)) { return 0; } var v = d[k]; return v + 1; }
        public int Shadow#(Dictionary<string, int> d, string k) { var value = 5; if (d.ContainsKey(k)) { value = d[k]; } return value; }
        public void Write#(Dictionary<string, int> d, string k) { if (d.ContainsKey(k)) { d[k] = 3; } }
        """,
        """
        public int Else#(Dictionary<string, int> d, string k) { if (d.ContainsKey(k)) { return d[k]; } else { return 1; } }
        public int Many#(Dictionary<string, int> d, string k) { if (d.ContainsKey(k)) { return d[k] + d[k]; } return 0; }
        public int ReadOnly#(IReadOnlyDictionary<string, int> d, string k) { if (d.ContainsKey(k)) { return d[k]; } return 0; }
        public string Nullable#(Dictionary<int, string?> d, int k) { if (d.ContainsKey(k)) { return d[k] ?? ""; } return ""; }
        public int Concurrent#(System.Collections.Concurrent.ConcurrentDictionary<int, int> d, int k) => d.ContainsKey(k) ? d[k] : 0;
        public int Sorted#(SortedDictionary<int, int> d, int k) { if (d.ContainsKey(k)) { return d[k]; } return 0; }
        public int Complex#(Dictionary<string, int> d, string k) { if (d.ContainsKey(k + "x")) { return d[k + "x"]; } return 0; }
        """,
        """
        public bool Set#(HashSet<int> set, int x) { if (!set.Contains(x)) { set.Add(x); return true; } return false; }
        public void Add#(Dictionary<int, int> d, int k, int v) { if (!d.ContainsKey(k)) d.Add(k, v); }
        public void Remove#(HashSet<int> set, int x) { if (set.Contains(x)) set.Remove(x); }
        public void Drop#(Dictionary<int, int> d, int k) { if (d.ContainsKey(k)) { d.Remove(k); } }
        public int Counted#(HashSet<int> set, int x) { var count = 0; if (!set.Contains(x)) { set.Add(x); count++; } return count; }
        public int Duplicate#(HashSet<int> set, int x) { var dup = 0; if (!set.Contains(x)) { set.Add(x); } else { dup++; } return dup; }
        public bool Early#(HashSet<int> set, int x) { if (set.Contains(x)) { return false; } set.Add(x); return true; }
        public void List#(List<int> list, int x) { if (!list.Contains(x)) { list.Add(x); } }
        public void Sorted#(SortedSet<string?> set, string? x) { if (!set.Contains(x)) { set.Add(x); } }
        """,
        """
        public int First#(List<int> list) => list.First();
        public int Last#(int[] array) => array.Last();
        public int At#(IList<int> list, int i) => list.ElementAt(i);
        public int FirstOr#(IReadOnlyList<int> list) => list.FirstOrDefault();
        public int LastOr#(List<int> list) => list.LastOrDefault();
        public int AtOr#(List<int> list, int i) => list.ElementAtOrDefault(i);
        public int Lazy#(IEnumerable<int> items) => items.First();
        public char Char#(string text) => text.First();
        public char LastChar#(string text) => text.Last();
        public int FromEnd#(int[] array) => array.ElementAt(^1);
        public string Text#(List<int> list) => list.Last().ToString();
        public int New#() => new List<int> { 1 }.First();
        """,
        """
        public List<int> Build#(IEnumerable<int> source) { var list = new List<int>(); list.AddRange(source); return list; }
        public HashSet<int> Set#(IEnumerable<int> source) { var set = new HashSet<int>(); set.UnionWith(source); return set; }
        public Queue<int> Queue#(IEnumerable<int> source) { var queue = new Queue<int>(); foreach (var x in source) { queue.Enqueue(x); } return queue; }
        public List<int> Capacity#(IEnumerable<int> source) { var list = new List<int>(16); list.AddRange(source); return list; }
        public List<int> Typed#(IEnumerable<int> source) { List<int> list = new(); list.AddRange(source); return list; }
        public List<int> Seeded#(IEnumerable<int> source) { var list = new List<int> { 1 }; list.AddRange(source); return list; }
        """,
        """
        private readonly List<int> _items# = new();
        public void Fill#(int[] source) { _items#.AddRange(source); }
        public SortedSet<int> Sorted#(IEnumerable<int> source) { var set = new SortedSet<int>(); set.UnionWith(source); return set; }
        public HashSet<string> Comparer#(string[] source) { var set = new HashSet<string>(StringComparer.Ordinal); set.UnionWith(source); return set; }
        public List<int> Gap#(IEnumerable<int> source) { var list = new List<int>(); Console.Write(1); list.AddRange(source); return list; }
        public LinkedList<int> Linked#(IEnumerable<int> source) { var list = new LinkedList<int>(); foreach (var x in source) { list.AddLast(x); } return list; }
        """,
        """
        public IEnumerable<int> Natural#(IEnumerable<int> items) => items.OrderBy(x => x);
        public IEnumerable<int> Descending#(IEnumerable<int> items) => items.OrderByDescending(x => x);
        public IEnumerable<int> Then#(IEnumerable<string> items) => items.OrderBy(x => x.Length).ThenBy(x => x).Select(x => x.Length);
        public IEnumerable<string> Comparer#(IEnumerable<string> items) => items.OrderBy(x => x, StringComparer.Ordinal);
        public IEnumerable<string> Selector#(IEnumerable<string> items) => items.OrderBy(x => x.Length);
        public List<int> List#(IEnumerable<int> items) => items.OrderBy(x => x).ToList();
        """,
        """
        private static readonly Dictionary<string, int> Lookup# = new() { ["a"] = 1, ["b"] = 2 };
        private static readonly HashSet<string> Names# = new() { "a", "b" };
        public bool Has#(string key) => Names#.Contains(key);
        public int Find#(string key) => Lookup#.TryGetValue(key, out var value) ? value : 0;
        public int Walk#() { var total = 0; foreach (var pair in Lookup#) { total += pair.Value; } return total; }
        """,
        """
        private static readonly Dictionary<string, int> Mutated# = new();
        public void Add#(string key) => Mutated#[key] = 1;
        private static readonly HashSet<string> Insensitive# = new(StringComparer.OrdinalIgnoreCase) { "a" };
        public bool Match#(string key) => Insensitive#.Contains(key);
        private static readonly Dictionary<int, string> Braces# = new Dictionary<int, string> { { 1, "a" } };
        private static readonly IReadOnlyDictionary<string, int> ReadOnly# = new Dictionary<string, int> { { "a", 1 } };
        public static void Consume#(Dictionary<int, string> map) { }
        public void Escape#() => Consume#(Braces#);
        """,
        """
        private static readonly Dictionary<int, int> Built# = Build#();
        private static Dictionary<int, int> Build#() { var d = new Dictionary<int, int>(); d[1] = 2; return d; }
        public int Size#() => Built#.Count;
        public IEnumerable<int> Keys#() => Built#.Keys;
        private static readonly List<int> Ordered# = new() { 1, 2 };
        public int Item#(int i) => Ordered#[i];
        """,
        """
        public void Group#(Dictionary<string, List<int>> d, string k, int v)
        {
            if (!d.TryGetValue(k, out var list))
            {
                list = new List<int>();
                d[k] = list;
            }

            list.Add(v);
        }

        public void Group2#(Dictionary<string, List<int>> d, string k, int v)
        {
            if (!d.ContainsKey(k))
            {
                d[k] = new List<int>();
            }

            d[k].Add(v);
        }
        """,
        """
        public int Add#(Dictionary<string, int> d, string k) { if (!d.ContainsKey(k)) { d[k] = 1; } return d[k]; }
        public bool TryAdd#(Dictionary<string, int> d, string k) { if (!d.TryGetValue(k, out _)) { d[k] = 1; return true; } return false; }
        public void Add2#(Dictionary<string, int> d, string k) { if (d.ContainsKey(k) == false) d.Add(k, 1); }
        public int Lazy#(Dictionary<int, string> d, int k) { if (!d.TryGetValue(k, out var v)) { v = k.ToString(); d[k] = v; } return v.Length; }
        """,
        """
        public bool Immutable#(System.Collections.Immutable.ImmutableArray<int> array) => array.Length == 0;
        public bool NotEmpty#(System.Collections.Immutable.ImmutableArray<int> array) => array.Length > 0;
        public bool Different#(System.Collections.Immutable.ImmutableArray<int> array) => array.Length != 0;
        public bool Span#(ReadOnlySpan<int> span) => span.Length == 0;
        public bool Reversed#(Span<int> span) => 0 == span.Length;
        public bool Less#(Memory<int> memory) => memory.Length < 1;
        """,
        """
        public bool Queue#(System.Collections.Concurrent.ConcurrentQueue<int> queue) => queue.Count == 0;
        public bool Bag#(System.Collections.Concurrent.ConcurrentBag<int> bag) => bag.Count == 0;
        public bool Stack#(System.Collections.Concurrent.ConcurrentStack<int> stack) => stack.Count != 0;
        public bool Map#(System.Collections.Concurrent.ConcurrentDictionary<int, int> map) => map.Count == 0;
        public bool List#(List<int> list) => list.Count == 0;
        public bool Plain#(ReadOnlyMemory<byte> memory) => memory.Length == 0;
        """,
        """
        public int Min#(IEnumerable<int> items) => items.OrderBy(x => x).First();
        public int Max#(IEnumerable<int> items) => items.OrderByDescending(x => x).First();
        public string Longest#(IEnumerable<string> items) => items.OrderBy(i => i.Length).Last();
        public string? Shortest#(IEnumerable<string> items) => items.OrderBy(i => i.Length).FirstOrDefault();
        public int Reversed#(IEnumerable<int> items) => items.OrderBy(x => x).Reverse().First();
        public int Then#(IEnumerable<string> items) => items.OrderBy(x => x.Length).ThenBy(x => x).First().Length;
        public int Taken#(IEnumerable<int> items) => items.OrderBy(x => x).Take(1).Single();
        public int At#(IEnumerable<int> items) => items.OrderBy(x => x).ElementAt(0);
        """,
        """
        public int Each#(IEnumerable<int> items) { var total = 0; foreach (var x in items.ToList()) { total += x; } return total; }
        public int Array#(IEnumerable<int> items) { var total = 0; foreach (var x in items.ToArray()) { total += x; } return total; }
        public int Mutating#(List<int> items) { foreach (var x in items.ToList()) { items.Remove(x); } return items.Count; }
        public int Filtered#(IEnumerable<int> items) { var total = 0; foreach (var x in items.Where(i => i > 1).ToList()) { total += x; } return total; }
        public string Join#(IEnumerable<int> items) => string.Join(",", items.ToList());
        public List<int> Copy#(IEnumerable<int> items) => new List<int>(items.ToList());
        public int Length#(IEnumerable<int> items) => items.ToArray().Length;
        public int Count#(IEnumerable<int> items) => items.ToList().Count;
        public int ForEach#(IEnumerable<int> items) { var total = 0; items.ToList().ForEach(x => total += x); return total; }
        """,
        """
        public int Min#(SortedSet<int> set) => set.First();
        public int Max#(SortedSet<int> set) => set.Last();
        public int Aggregate#(SortedSet<int> set) => set.Min();
        public int Highest#(SortedSet<int> set) => set.Max();
        public int FirstOr#(SortedSet<int> set) => set.FirstOrDefault();
        public int LastOr#(SortedSet<int> set) => set.LastOrDefault();
        public string? Text#(SortedSet<string> set) => set.Min();
        public int Selector#(SortedSet<int> set) => set.Min(x => x);
        public int Property#(SortedSet<int> set) => set.Min;
        """,
        """
        public int First#(LinkedList<int> list) => list.First();
        public int Last#(LinkedList<int> list) => list.Last();
        public int FirstOr#(LinkedList<int> list) => list.FirstOrDefault();
        public int LastOr#(LinkedList<int> list) => list.LastOrDefault();
        public int Count#(LinkedList<int> list) => list.Count();
        public LinkedListNode<int>? Node#(LinkedList<int> list) => list.First;
        public string Text#(LinkedList<string> list) => list.Last();
        """,
    ];

    /// <summary>Statements aimed at PSH1100 to PSH1124.</summary>
    private static readonly string[] Statements =
    [
        """
        a += xs.Count();
        """,
        """
        if (xs.Any())
        {
            a++;
        }
        """,
        """
        if (!xs.Any())
        {
            a--;
        }
        """,
        """
        a += new List<int>(xs).Count();
        """,
        """
        var map# = new Dictionary<string, int>();
        if (map#.ContainsKey(s))
        {
            a += map#[s];
        }
        """,
        """
        var set# = new HashSet<int>();
        if (!set#.Contains(a))
        {
            set#.Add(a);
        }
        """,
        """
        var list# = new List<int>();
        list#.AddRange(xs);
        a += list#.Count;
        """,
        """
        var seed# = new HashSet<int>();
        seed#.UnionWith(xs);
        a += seed#.Count;
        """,
        """
        var queue# = new Queue<int>();
        foreach (var x# in xs)
        {
            queue#.Enqueue(x#);
        }

        a += queue#.Count;
        """,
        """
        a += xs.OrderBy(x# => x#).First();
        """,
        """
        a += xs.Where(x# => x# > a).First();
        """,
        """
        var concurrent# = new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
        a += concurrent#.Keys.Count;
        """,
        """
        var immutable# = System.Collections.Immutable.ImmutableArray.CreateRange(xs);
        if (immutable#.Length == 0)
        {
            a++;
        }
        """,
        """
        var sorted# = new SortedSet<int>(xs);
        a += sorted#.First();
        """,
        """
        var linked# = new LinkedList<int>(xs);
        a += linked#.Last();
        """,
        """
        foreach (var x# in xs.ToList())
        {
            a += x#;
        }
        """,
        """
        var single# = new Dictionary<string, List<int>>();
        if (!single#.TryGetValue(s, out var bucket#))
        {
            bucket# = new List<int>();
            single#[s] = bucket#;
        }

        bucket#.Add(a);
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
