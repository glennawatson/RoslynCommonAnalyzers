// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the collection and LINQ analyzers (PSH1100 to PSH1126 and PSH1407) and their code fixes with generated programs.</summary>
public class CollectionsRulesPsh1100ToPsh1407FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(CollectionNativeMethodAnalyzer),
            typeof(LinqChainAnalyzer),
            typeof(LinqUsageAnalyzer),
            typeof(Psh1103UseCountPropertyAnalyzer),
            typeof(Psh1104UseTryGetValueAnalyzer),
            typeof(Psh1105AvoidDoubleLookupAnalyzer),
            typeof(Psh1106UseIndexerForElementAccessAnalyzer),
            typeof(Psh1112SeedCollectionFromSourceAnalyzer),
            typeof(Psh1114FreezeStaticLookupsAnalyzer),
            typeof(Psh1115SingleProbeInsertAnalyzer),
            typeof(Psh1116AlternateLookupAnalyzer),
            typeof(Psh1117UseIsEmptyAnalyzer),
            typeof(Psh1118TakeExtremeWithoutSortingAnalyzer),
            typeof(Psh1119UseAnyOverCountAnalyzer),
            typeof(Psh1120DoNotMaterializeToEnumerateAnalyzer),
            typeof(Psh1122UseSortedSetExtremePropertyAnalyzer),
            typeof(Psh1124UseLinkedListEndPropertyAnalyzer),
            typeof(Psh1125MultipleEnumerationAnalyzer),
            typeof(Psh1126UseAnyAsyncOverCountAsyncAnalyzer),
            typeof(Psh1407UseContainsKeyOverKeysContainsAnalyzer),
        ],
        [
            typeof(CollectionNativeMethodCodeFixProvider),
            typeof(LinqChainCodeFixProvider),
            typeof(LinqUsageCodeFixProvider),
            typeof(Psh1103UseCountPropertyCodeFixProvider),
            typeof(Psh1104UseTryGetValueCodeFixProvider),
            typeof(Psh1105AvoidDoubleLookupCodeFixProvider),
            typeof(Psh1106UseIndexerForElementAccessCodeFixProvider),
            typeof(Psh1112SeedCollectionFromSourceCodeFixProvider),
            typeof(Psh1114FreezeStaticLookupsCodeFixProvider),
            typeof(Psh1115SingleProbeInsertCodeFixProvider),
            typeof(Psh1117UseIsEmptyCodeFixProvider),
            typeof(Psh1118TakeExtremeWithoutSortingCodeFixProvider),
            typeof(Psh1119UseAnyOverCountCodeFixProvider),
            typeof(Psh1120DoNotMaterializeToEnumerateCodeFixProvider),
            typeof(Psh1122UseSortedSetExtremePropertyCodeFixProvider),
            typeof(Psh1124UseLinkedListEndPropertyCodeFixProvider),
            typeof(Psh1126UseAnyAsyncOverCountAsyncCodeFixProvider),
        ]);

    /// <summary>Class members aimed at the collection and LINQ rules.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public bool Any#(IEnumerable<int> items) => items.Where(x => x > 1).Any();

        public int Count#(IEnumerable<int> items) => items.Where(x => x > 1).Count();

        public int First#(IEnumerable<int> items) => items.Where(x => x > 1).First();

        public int FirstOrDefault#(IEnumerable<int> items) => items.Where(x => x > 1).FirstOrDefault();

        public int Single#(IEnumerable<int> items) => items.Where(x => x > 1).Single();

        public int Last#(IEnumerable<int> items) => items.Where(x => x > 1).Last();

        public bool Indexed#(IEnumerable<int> items) => items.Where((x, i) => x > i).Any();

        public bool Plain#(IEnumerable<int> items) => items.Any(x => x > 1);
        """,
        """
        public int Cast#(IEnumerable<object> items) => items.Where(x => x is string).Cast<string>().Count();

        public IEnumerable<string> CastList#(IEnumerable<object> items) => items.Where(x => x is string).Cast<string>();

        public IEnumerable<string> Pattern#(IEnumerable<object> items) => items.Where(x => x is string text).Cast<string>();

        public IEnumerable<string> OfType#(IEnumerable<object> items) => items.OfType<string>();

        public IEnumerable<string> Legacy#(IEnumerable<object> items) => items.Where(x => (x as string) != null).Cast<string>();

        public IEnumerable<string> NotType#(IEnumerable<object> items) => items.Where(x => x != null).Cast<string>();

        public IEnumerable<string?> Nullable#(IEnumerable<object> items) => items.Where(x => x is string).Cast<string?>();
        """,
        """
        public IEnumerable<int> SortThenFilter#(IEnumerable<int> items) => items.OrderBy(x => x).Where(x => x > 1);

        public IEnumerable<int> DescendingThenFilter#(IEnumerable<int> items) => items.OrderByDescending(x => x).Where(x => x > 1);

        public IEnumerable<int> TwoSorts#(IEnumerable<int> items) => items.OrderBy(x => x).OrderBy(x => -x);

        public IEnumerable<int> ThenBy#(IEnumerable<int> items) => items.OrderBy(x => x).ThenBy(x => -x);

        public IEnumerable<int> TwoWheres#(IEnumerable<int> items) => items.Where(x => x > 1).Where(x => x < 9);

        public IEnumerable<int> TwoWheresBlock#(IEnumerable<int> items) => items.Where(x => { return x > 1; }).Where(x => x < 9);

        public IEnumerable<int> IndexedWhere#(IEnumerable<int> items) => items.Where((x, i) => i > 0).Where(x => x < 9);

        public IEnumerable<int> SortedFilterSorted#(List<int> items) => items.OrderBy(x => x).Where(x => x > 1).OrderBy(x => x);

        public IEnumerable<int> ThreeWheres#(IEnumerable<int> items) => items.Where(x => x > 1).Where(x => x < 9).Where(x => x != 4);
        """,
        """
        public int Find#(List<int> items) => items.FirstOrDefault(x => x > 1);

        public bool Exists#(List<int> items) => items.Any(x => x > 1);

        public bool All#(List<int> items) => items.All(x => x > 1);

        public int FindArray#(int[] items) => items.FirstOrDefault(x => x > 1);

        public bool ExistsArray#(int[] items) => items.Any(x => x > 1);

        public bool AllArray#(int[] items) => items.All(x => x > 1);

        public bool Contains#(List<int> items, int value) => items.Any(x => x == value);

        public bool ContainsReversed#(List<int> items, int value) => items.Any(x => value == x);

        public bool ContainsString#(List<string> items, string value) => items.Any(x => x == value);

        public bool ContainsHashSet#(HashSet<int> items, int value) => items.Any(x => x == value);

        public bool ContainsConstant#(IEnumerable<int> items) => items.Any(x => x == 3);

        public bool Complex#(List<int> items) => items.Any(x => x > 1 && x < 5);

        public bool Method#(List<int> items) => items.Any(IsGood#);

        private static bool IsGood#(int value) => value > 1;

        public bool Immutable#(System.Collections.Immutable.ImmutableList<int> items) => items.Any(x => x > 1);

        public bool Parenthesized#(List<int> items) => items.Any((x) => x > 1);
        """,
        """
        public sealed class Holder#
        {
            public List<int> Items { get; } = new();
        }

        public int Property#(Holder# holder) => holder.Items.FirstOrDefault(x => x > 1);

        public int Chained#(List<int> items) => items.Where(x => x > 0).ToList().FirstOrDefault(x => x > 1);

        public bool Nested#(Holder# holder) => holder.Items.Any(x => x == holder.Items.Count);
        """,
        """
        public int CountList#(List<int> items) => items.Count();

        public bool AnyList#(List<int> items) => items.Any();

        public int CountArray#(int[] items) => items.Count();

        public bool AnyArray#(int[] items) => items.Any();

        public int CountString#(string text) => text.Count();

        public bool AnyString#(string text) => text.Any();

        public int CountCollection#(ICollection<int> items) => items.Count();

        public int CountEnumerable#(IEnumerable<int> items) => items.Count();

        public int CountPredicate#(List<int> items) => items.Count(x => x > 1);

        public int CountHashSet#(HashSet<int> items) => items.Count();

        public int CountDictionary#(Dictionary<int, int> map) => map.Count();

        public int CountKeys#(Dictionary<int, int> map) => map.Keys.Count();

        public int CountQueue#(Queue<int> items) => items.Count();

        public int CountReadOnly#(IReadOnlyCollection<int> items) => items.Count();

        public int CountImmutable#(System.Collections.Immutable.ImmutableArray<int> items) => items.Count();

        public int CountNullable#(List<int>? items) => items?.Count() ?? 0;
        """,
        """
        public int TryGet#(Dictionary<string, int> map, string key)
        {
            if (map.ContainsKey(key))
            {
                return map[key];
            }

            return 0;
        }

        public int TryGetElse#(Dictionary<string, int> map, string key)
        {
            if (map.ContainsKey(key))
            {
                var value = map[key];
                return value + 1;
            }
            else
            {
                return 0;
            }
        }

        public int TryGetNot#(Dictionary<string, int> map, string key)
        {
            if (!map.ContainsKey(key))
            {
                return -1;
            }

            return map[key];
        }

        public int Guarded#(Dictionary<string, int> map, string key)
        {
            if (map.ContainsKey(key) && map[key] > 1)
            {
                return map[key];
            }

            return 0;
        }

        public int ReadOnlyMap#(IReadOnlyDictionary<string, int> map, string key)
        {
            if (map.ContainsKey(key))
            {
                return map[key];
            }

            return 0;
        }
        """,
        """
        public void AddIfMissing#(HashSet<int> set, int value)
        {
            if (!set.Contains(value))
            {
                set.Add(value);
            }
        }

        public void AddIfMissingNoBraces#(HashSet<int> set, int value)
        {
            if (!set.Contains(value))
                set.Add(value);
        }

        public void RemoveIfPresent#(HashSet<int> set, int value)
        {
            if (set.Contains(value))
            {
                set.Remove(value);
            }
        }

        public void AddKey#(Dictionary<string, int> map, string key)
        {
            if (!map.ContainsKey(key))
            {
                map.Add(key, 1);
            }
        }

        public void RemoveKey#(Dictionary<string, int> map, string key)
        {
            if (map.ContainsKey(key))
            {
                map.Remove(key);
            }
        }

        public void AddToList#(List<int> list, int value)
        {
            if (!list.Contains(value))
            {
                list.Add(value);
            }
        }
        """,
        """
        public void Insert#(Dictionary<string, int> map, string key)
        {
            if (!map.ContainsKey(key))
            {
                map[key] = 1;
            }
        }

        public void InsertElse#(Dictionary<string, int> map, string key)
        {
            if (!map.ContainsKey(key))
            {
                map[key] = 1;
            }
            else
            {
                map[key] = 2;
            }
        }

        public void InsertTwo#(Dictionary<string, int> map, string key)
        {
            if (!map.ContainsKey(key))
            {
                map[key] = 1;
                map[key + "x"] = 2;
            }
        }

        public void InsertOtherKey#(Dictionary<string, int> map, string key, string other)
        {
            if (!map.ContainsKey(key))
            {
                map[other] = 1;
            }
        }

        public void InsertSorted#(SortedDictionary<string, int> map, string key)
        {
            if (!map.ContainsKey(key))
            {
                map[key] = 1;
            }
        }

        public void InsertConcurrent#(System.Collections.Concurrent.ConcurrentDictionary<string, int> map, string key)
        {
            if (!map.ContainsKey(key))
            {
                map[key] = 1;
            }
        }

        public void InsertNoBraces#(Dictionary<string, int> map, string key)
        {
            if (!map.ContainsKey(key))
                map[key] = key.Length;
        }
        """,
        """
        public int First#(List<int> items) => items.First();

        public int Last#(List<int> items) => items.Last();

        public int At#(List<int> items, int index) => items.ElementAt(index);

        public int ArrayFirst#(int[] items) => items.First();

        public int ArrayLast#(int[] items) => items.Last();

        public char StringFirst#(string text) => text.First();

        public char StringLast#(string text) => text.Last();

        public int ReadOnlyListLast#(IReadOnlyList<int> items) => items.Last();

        public int ListAt#(IList<int> items) => items.ElementAt(1);

        public int Enumerable#(IEnumerable<int> items) => items.First();

        public int Predicate#(List<int> items) => items.First(x => x > 1);

        public int HashSet#(HashSet<int> items) => items.First();

        public int OrDefault#(List<int> items) => items.FirstOrDefault();

        public int NullConditional#(List<int>? items) => items?.First() ?? 0;
        """,
        """
        public int Linked#(LinkedList<int> list) => list.First();

        public int LinkedLast#(LinkedList<int> list) => list.Last();

        public int LinkedPredicate#(LinkedList<int> list) => list.First(x => x > 1);

        public int LinkedOrDefault#(LinkedList<int> list) => list.FirstOrDefault();

        public int SortedMin#(SortedSet<int> set) => set.Min();

        public int SortedMax#(SortedSet<int> set) => set.Max();

        public int SortedSelector#(SortedSet<int> set) => set.Min(x => -x);

        public int ImmutableMax#(System.Collections.Immutable.ImmutableSortedSet<int> set) => set.Max();

        public int HashMax#(HashSet<int> set) => set.Max();

        public int SortedProperty#(SortedSet<int> set) => set.Min;
        """,
        """
        public int Min#(IEnumerable<int> items) => items.OrderBy(x => x).First();

        public int Max#(IEnumerable<int> items) => items.OrderByDescending(x => x).First();

        public int LastOne#(IEnumerable<int> items) => items.OrderBy(x => x).Last();

        public int Default#(IEnumerable<int> items) => items.OrderBy(x => x).FirstOrDefault();

        public int LastDefault#(IEnumerable<int> items) => items.OrderByDescending(x => x).LastOrDefault();

        public string ByLength#(IEnumerable<string> items) => items.OrderBy(x => x.Length).First();

        public string WithComparer#(IEnumerable<string> items) => items.OrderBy(x => x, StringComparer.Ordinal).First();

        public int Then#(IEnumerable<int> items) => items.OrderBy(x => x).ThenBy(x => -x).First();

        public int Predicate#(IEnumerable<int> items) => items.OrderBy(x => x).First(x => x > 1);

        public int Queryable#(IQueryable<int> items) => items.OrderBy(x => x).First();
        """,
        """
        public void ForEachList#(IEnumerable<int> items)
        {
            items.ToList().ForEach(x => Console.WriteLine(x));
        }

        public int Loop#(IEnumerable<int> items)
        {
            var total = 0;
            foreach (var x in items.ToList())
            {
                total += x;
            }

            return total;
        }

        public int LoopArray#(IEnumerable<int> items)
        {
            var total = 0;
            foreach (var x in items.ToArray())
            {
                total += x;
            }

            return total;
        }

        public int Count#(IEnumerable<int> items) => items.ToList().Count;

        public int Length#(IEnumerable<int> items) => items.ToArray().Length;

        public int Indexed#(IEnumerable<int> items) => items.ToList()[0];

        public int Mutating#(List<int> items)
        {
            var total = 0;
            foreach (var x in items.ToList())
            {
                items.Remove(x);
                total += x;
            }

            return total;
        }

        public int Local#(IEnumerable<int> items)
        {
            var copy = items.ToList();
            var total = 0;
            foreach (var x in copy)
            {
                total += x;
            }

            return total;
        }
        """,
        """
        public bool Queue#(System.Collections.Concurrent.ConcurrentQueue<int> queue) => queue.Count == 0;

        public bool Stack#(System.Collections.Concurrent.ConcurrentStack<int> stack) => stack.Count == 0;

        public bool Bag#(System.Collections.Concurrent.ConcurrentBag<int> bag) => bag.Count == 0;

        public bool Map#(System.Collections.Concurrent.ConcurrentDictionary<int, int> map) => map.Count != 0;

        public bool Reversed#(System.Collections.Concurrent.ConcurrentQueue<int> queue) => 0 == queue.Count;

        public bool Positive#(System.Collections.Concurrent.ConcurrentQueue<int> queue) => queue.Count > 0;

        public bool ImmutableArray#(System.Collections.Immutable.ImmutableArray<int> items) => items.Length == 0;

        public bool ImmutableList#(System.Collections.Immutable.ImmutableList<int> items) => items.Count == 0;

        public bool Plain#(List<int> items) => items.Count == 0;
        """,
        """
        public bool Positive#(IEnumerable<int> items) => items.Count() > 0;

        public bool Empty#(IEnumerable<int> items) => items.Count() == 0;

        public bool NotEmpty#(IEnumerable<int> items) => items.Count() != 0;

        public bool AtLeastOne#(IEnumerable<int> items) => items.Count() >= 1;

        public bool Reversed#(IEnumerable<int> items) => 0 < items.Count();

        public bool Predicate#(IEnumerable<int> items) => items.Count(x => x > 1) > 0;

        public bool Long#(IEnumerable<int> items) => items.LongCount() > 0;

        public bool Many#(IEnumerable<int> items) => items.Count() > 1;

        public bool Negated#(IEnumerable<int> items) => !(items.Count() > 0);

        public bool InIf#(IEnumerable<int> items)
        {
            if (items.Count() > 0)
            {
                return true;
            }

            return false;
        }
        """,
        """
        public sealed class Source#
        {
            public Task<int> CountAsync() => Task.FromResult(0);

            public Task<bool> AnyAsync() => Task.FromResult(false);

            public Task<int> CountAsync(Func<int, bool> predicate) => Task.FromResult(0);
        }

        public async Task<bool> Positive#(Source# source) => await source.CountAsync() > 0;

        public async Task<bool> Zero#(Source# source) => (await source.CountAsync()) == 0;

        public async Task<bool> Predicate#(Source# source) => await source.CountAsync(x => x > 1) > 0;

        public async Task<bool> Configured#(Source# source) => await source.CountAsync().ConfigureAwait(false) != 0;

        public async Task<bool> Reversed#(Source# source) => 0 < await source.CountAsync();
        """,
        """
        public int Twice#(IEnumerable<int> items)
        {
            var count = items.Count();
            var total = 0;
            foreach (var x in items)
            {
                total += x;
            }

            return total + count;
        }

        public int Once#(IEnumerable<int> items)
        {
            var total = 0;
            foreach (var x in items)
            {
                total += x;
            }

            return total;
        }

        public int Materialized#(IEnumerable<int> items)
        {
            var list = items.ToList();
            return list.Count + list.Sum();
        }

        public int Query#(IEnumerable<int> items)
        {
            IEnumerable<int> query = items.Where(x => x > 1);
            return query.Count() + query.Sum();
        }

        public int InLoop#(IEnumerable<int> items)
        {
            var total = 0;
            for (var i = 0; i < 3; i++)
            {
                total += items.Count();
            }

            return total;
        }

        public int Branches#(IEnumerable<int> items, bool flag)
        {
            if (flag)
            {
                return items.Count();
            }

            return items.Sum();
        }
        """,
        """
        public bool NonGeneric#(System.Collections.IEnumerable items)
        {
            var count = 0;
            foreach (var item in items)
            {
                count++;
            }

            foreach (var item in items)
            {
                count--;
            }

            return count == 0;
        }

        public int Reassigned#(IEnumerable<int> items)
        {
            var first = items.Count();
            items = items.ToList();
            return first + items.Count();
        }

        public int Lambda#(IEnumerable<int> items)
        {
            Func<int> read = () => items.Count();
            return read() + items.Sum();
        }

        public int NullCheck#(IEnumerable<int>? items)
        {
            if (items is null)
            {
                return 0;
            }

            return items.Count() + items.Sum();
        }

        public IEnumerable<int> Iterator#(IEnumerable<int> items)
        {
            foreach (var x in items)
            {
                yield return x;
            }

            foreach (var x in items)
            {
                yield return -x;
            }
        }
        """,
        """
        public List<int> AddRange#(IEnumerable<int> source)
        {
            var list = new List<int>();
            list.AddRange(source);
            return list;
        }

        public HashSet<int> Union#(IEnumerable<int> source)
        {
            var set = new HashSet<int>();
            set.UnionWith(source);
            return set;
        }

        public List<int> Capacity#(IEnumerable<int> source)
        {
            var list = new List<int>(16);
            list.AddRange(source);
            return list;
        }

        public List<int> Separated#(IEnumerable<int> source)
        {
            var list = new List<int>();
            Console.WriteLine();
            list.AddRange(source);
            return list;
        }

        public List<int> Self#()
        {
            var list = new List<int>();
            list.AddRange(list);
            return list;
        }

        public List<int> TargetTyped#(IEnumerable<int> source)
        {
            List<int> list = new();
            list.AddRange(source);
            return list;
        }

        public HashSet<string> Comparer#(IEnumerable<string> source)
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            set.UnionWith(source);
            return set;
        }

        public List<int> Query#(IEnumerable<int> source)
        {
            var list = new List<int>();
            list.AddRange(source.Where(x => x > 1));
            return list;
        }

        public List<int> Initializer#(IEnumerable<int> source)
        {
            var list = new List<int> { 1 };
            list.AddRange(source);
            return list;
        }
        """,
        """
        private static readonly Dictionary<string, int> Map# = new() { ["a"] = 1, ["b"] = 2 };

        public int ReadMap#(string key) => Map#.TryGetValue(key, out var value) ? value : Map#.Count;

        private static readonly HashSet<string> Names# = new() { "a", "b" };

        public bool InNames#(string key) => Names#.Contains(key);

        private static readonly Dictionary<string, int> Mutated# = new() { ["a"] = 1 };

        public void Mutate#(string key)
        {
            Mutated#[key] = 2;
        }

        private static readonly HashSet<int> Passed# = new() { 1, 2 };

        public bool Pass#() => Take#(Passed#);

        private static bool Take#(HashSet<int> set) => set.Count > 0;
        """,
        """
        private static readonly Dictionary<string, int> Enumerated# = new() { ["a"] = 1 };

        public int Enumerate#()
        {
            var total = 0;
            foreach (var pair in Enumerated#)
            {
                total += pair.Value;
            }

            return total;
        }

        public static readonly Dictionary<string, int> PublicMap# = new() { ["a"] = 1 };

        private static Dictionary<string, int> NotReadonly# = new() { ["a"] = 1 };

        private static readonly Dictionary<string, int> Empty# = new();

        private static readonly HashSet<string> Comparer# = new(StringComparer.OrdinalIgnoreCase) { "a" };

        private static readonly Dictionary<int, string> Lookup# = new() { [1] = "a" };

        public string? Find#(int key) => Lookup#.ContainsKey(key) ? Lookup#[key] : null;
        """,
        """
        public bool Contains#(Dictionary<string, int> map, ReadOnlySpan<char> key) => map.ContainsKey(key.ToString());

        public bool TryGet#(Dictionary<string, int> map, ReadOnlySpan<char> key) => map.TryGetValue(key.ToString(), out _);

        public bool Set#(HashSet<string> set, ReadOnlySpan<char> key) => set.Contains(new string(key));

        public bool Remove#(HashSet<string> set, ReadOnlySpan<char> key) => set.Remove(key.ToString());

        public bool MapRemove#(Dictionary<string, int> map, ReadOnlySpan<char> key) => map.Remove(key.ToString());

        public bool Mutable#(HashSet<string> set, Span<char> key) => set.Contains(key.ToString());

        public bool Slice#(HashSet<string> set, string text) => set.Contains(text.AsSpan(1).ToString());

        public bool Plain#(HashSet<string> set, string text) => set.Contains(text);

        public bool IntKey#(HashSet<int> set, ReadOnlySpan<char> key) => set.Contains(key.Length);

        public bool Concurrent#(System.Collections.Concurrent.ConcurrentDictionary<string, int> map, ReadOnlySpan<char> key) =>
            map.ContainsKey(key.ToString());

        public bool Sorted#(SortedSet<string> set, ReadOnlySpan<char> key) => set.Contains(key.ToString());
        """,
        """
        public sealed class Holder#
        {
            public Dictionary<string, int> Map { get; } = new();
        }

        public sealed class Custom#
        {
            public IEnumerable<string> Keys => Array.Empty<string>();

            public bool ContainsKey(string key) => key.Length > 0;
        }

        public bool KeysContains#(Dictionary<string, int> map, string key) => map.Keys.Contains(key);

        public bool Interface#(IDictionary<string, int> map, string key) => map.Keys.Contains(key);

        public bool ReadOnly#(IReadOnlyDictionary<string, int> map, string key) => map.Keys.Contains(key);

        public bool Immutable#(System.Collections.Immutable.ImmutableDictionary<string, int> map, string key) => map.Keys.Contains(key);

        public bool Values#(Dictionary<string, int> map, int value) => map.Values.Contains(value);

        public bool Comparer#(Dictionary<string, int> map, string key) => map.Keys.Contains(key, StringComparer.Ordinal);

        public bool Sorted#(SortedDictionary<string, int> map, string key) => map.Keys.Contains(key);

        public bool Chained#(Holder# holder, string key) => holder.Map.Keys.Contains(key);

        public bool CustomKeys#(Custom# custom, string key) => custom.Keys.Contains(key);

        public bool Negated#(Dictionary<string, int> map, string key) => !map.Keys.Contains(key);
        """,
    ];

    /// <summary>Statements aimed at the collection and LINQ rules.</summary>
    private static readonly string[] Statements =
    [
        """
        var list# = new List<int>(xs);
        if (!list#.Contains(a))
        {
            list#.Add(a);
        }
        """,
        """
        var map# = new Dictionary<string, int>();
        if (!map#.ContainsKey(s))
        {
            map#[s] = a;
        }

        a += map#.Count;
        """,
        """
        var set# = new HashSet<int>();
        if (!set#.Contains(a))
        {
            set#.Add(a);
        }
        """,
        """
        var lookup# = new Dictionary<string, int>();
        if (lookup#.ContainsKey(s))
        {
            a += lookup#[s];
        }
        """,
        "a += xs.Where(x# => x# > 1).Count();",
        "a += xs.OrderBy(x# => x#).First();",
        """
        if (xs.Count() > 0)
        {
            a++;
        }
        """,
        """
        var query# = xs.Where(x# => x# > 0);
        a += query#.Count() + query#.Sum();
        """,
        """
        var copy# = new List<int>();
        copy#.AddRange(xs);
        a += copy#.Count;
        """,
        "a += xs.ToList().Count;",
        """
        foreach (var x# in xs.ToList())
        {
            a += x#;
        }
        """,
        "a += xs.ToList().FirstOrDefault(x# => x# > 1);",
        "a += new List<int>(xs).Any(x# => x# == a) ? 1 : 0;",
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
