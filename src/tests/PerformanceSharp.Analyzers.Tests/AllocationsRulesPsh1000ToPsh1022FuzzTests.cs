// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the allocation analyzers and code fixes PSH1000 to PSH1022 with generated programs.</summary>
public class AllocationsRulesPsh1000ToPsh1022FuzzTests
{
    /// <summary>The allocation analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Psh1000StaticAnonymousFunctionAnalyzer),
            typeof(Psh1001UseArrayEmptyAnalyzer),
            typeof(Psh1005ValueTypeEqualityBoxesAnalyzer),
            typeof(Psh1006ConcurrentDictionaryClosureCaptureAnalyzer),
            typeof(Psh1007PassLargeReadonlyStructByInAnalyzer),
            typeof(Psh1008UselessSuppressFinalizeAnalyzer),
            typeof(Psh1009UnboundedStackallocAnalyzer),
            typeof(Psh1010ClearPooledReferenceArraysAnalyzer),
            typeof(Psh1011UseStateOverloadAnalyzer),
            typeof(Psh1012EqualityComparerDefaultAnalyzer),
            typeof(Psh1013Utf8SpanPropertyAnalyzer),
            typeof(Psh1014ReadonlyStructAnalyzer),
            typeof(Psh1015BoxingRoundTripCastAnalyzer),
            typeof(Psh1017PropertyCopiesCollectionAnalyzer),
            typeof(Psh1018RedundantParamsArrayAnalyzer),
            typeof(Psh1019UseAsSpanOverRangeIndexerAnalyzer),
            typeof(Psh1022PreferEventArgsEmptyAnalyzer),
        ],
        [
            typeof(Psh1000StaticAnonymousFunctionCodeFixProvider),
            typeof(Psh1001UseArrayEmptyCodeFixProvider),
            typeof(Psh1005ValueTypeEqualityCodeFixProvider),
            typeof(Psh1007PassLargeReadonlyStructByInCodeFixProvider),
            typeof(Psh1008UselessSuppressFinalizeCodeFixProvider),
            typeof(Psh1010ClearPooledReferenceArraysCodeFixProvider),
            typeof(Psh1012EqualityComparerDefaultCodeFixProvider),
            typeof(Psh1013Utf8SpanPropertyCodeFixProvider),
            typeof(Psh1014ReadonlyStructCodeFixProvider),
            typeof(Psh1015BoxingRoundTripCastCodeFixProvider),
            typeof(Psh1018RedundantParamsArrayCodeFixProvider),
            typeof(Psh1019UseAsSpanOverRangeIndexerCodeFixProvider),
            typeof(Psh1022PreferEventArgsEmptyCodeFixProvider),
        ]);

    /// <summary>Class members aimed at PSH1000 to PSH1022.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public Func<int, int> Double# => x => x * 2;
        public Func<int, int> Capture#(int k) => x => x * k;
        public Func<int, int> Static# => static x => x * 3;
        """,
        """
        public Func<int, int> Anon#() => delegate (int x) { return x + 1; };
        public Func<int, Task<int>> AsyncLambda# => async x => { await Task.Yield(); return x; };
        public Func<Task> AsyncAnon#() => async delegate { await Task.Yield(); };
        """,
        """
        private int _total#;
        public Action Instance#() => () => _total#++;
        public Action<int> Param#() => (int v) => Console.Write(v);
        public Func<int, int, int> Nested#() => (l, r) => ((Func<int, int>)(v => v + l))(r);
        """,
        """
        public Func<int, int> Trivia# =>
            // leading comment
            x => x + 1; // trailing
        """,
        """
        public int[] Zero#() => new int[0];
        public string[] Zero2#() { return new string[] { }; }
        private int[] _field# = new int[0];
        public int[] Prop# { get; } = new int[0];
        public IEnumerable<int> Seq#() => new int[0];
        """,
        """
        public int Arg#() => Count#(new int[0]);
        private static int Count#(int[] values) => values.Length;
        public void Local#()
        {
            var local = new int[0];
            int[] typed = new int[0];
            object boxed = new int[0];
            _ = local.Length + typed.Length + (boxed is null ? 0 : 1);
        }
        """,
        """
        public long[] Wide#() => new long[0];
        public int[][] Jagged#() => new int[0][];
        public int[,] Multi#() => new int[0, 0];
        public ReadOnlySpan<int> Span#() => new int[0];
        public int[] Collection#() => [];
        public int[] ArrayEmpty#() => Array.Empty<int>();
        public int[] NonZero#() => new int[1];
        public int[] Dynamic#(int n) => new int[n];
        """,
        """
        public int[] Assign#() { int[] result; result = new int[0]; return result; }
        public Func<int[]> Lambda# => () => new int[0];
        public int[] Nullable#() { int[]? maybe = new int[0]; return maybe; }
        public T[] Generic#<T>() => new T[0];
        public int[] Trivia#() => /* none */ new int[ 0 ]; // empty
        """,
        """
        public struct Counter# { public int Count; }
        public bool Same#(Counter# left, Counter# right) => left.Equals(right);
        public bool Has#(List<Counter#> list, Counter# item) => list.Contains(item);
        public Dictionary<Counter#, int> Keys# = new();
        """,
        """
        public struct Pair#
        {
            public string Name;
            public float Weight;
            public System.DayOfWeek Day;
        }

        public bool Distinct#(Pair# left, Pair# right) => !left.Equals(right);
        public HashSet<Pair#> Seen# = new();
        public int Find#(Pair#[] items, Pair# item) => Array.IndexOf(items, item);
        """,
        """
        public struct Box#<T> { public T Value; public int[] Extra; }
        public bool Equal#(Box#<int> left, Box#<int> right) => object.Equals(left, right);
        public readonly struct Frozen# { public readonly int A; public readonly int B; }
        public bool FrozenEqual#(Frozen# left, Frozen# right) => left.Equals(right);
        """,
        """
        public struct Custom# : IEquatable<Custom#>
        {
            public int Id;

            public bool Equals(Custom# other) => Id == other.Id;

            public override bool Equals(object? obj) => obj is Custom# other && Equals(other);

            public override int GetHashCode() => Id;
        }

        public bool Match#(Custom# left, Custom# right) => left.Equals(right);
        """,
        """
        public record struct Point#(int X, int Y);
        public partial struct Part# { public int One; }
        public partial struct Part# { public int Two; }
        public bool PartSame#(Part# left, Part# right) => left.Equals(right);
        public bool PointSame#(Point# left, Point# right) => left.Equals(right);
        """,
        """
        public readonly struct Big# { public readonly long A, B, C, D, E; }
        public long Sum#(Big# value) => value.A + value.B + value.C;
        public static long Total#(Big# left, Big# right) => left.A + right.E;
        public Big# Make#() => default;
        public long InVersion#(in Big# value) => value.D;
        public Func<Big#, long> Delegate# => value => value.A;
        """,
        """
        public readonly struct Wide#
        {
            public readonly Guid Id;
            public readonly decimal Amount;
            public readonly DateTime When;
            public readonly long Extra;

            public static Wide# operator +(Wide# left, Wide# right) => left;
        }

        public decimal Money#(Wide# value) => value.Amount;
        public long Local#(Wide# value) { long Inner(Wide# v) => v.Extra; return Inner(value); }
        public async Task<long> Later#(Wide# value) { await Task.Yield(); return value.Extra; }
        public IEnumerable<long> Iterate#(Wide# value) { yield return value.Extra; }
        public long Optional#(Wide# value = default) => value.Extra;
        """,
        """
        public readonly struct Small# { public readonly int A; }
        public int SmallSum#(Small# value) => value.A;
        public struct Mutable# { public long A, B, C, D; }
        public long MutableSum#(Mutable# value) => value.A;
        public long Ref#(ref Mutable# value) => value.B;
        """,
        """
        public sealed class Plain# : IDisposable
        {
            public void Dispose() { GC.SuppressFinalize(this); }
        }

        public sealed class Finalized# : IDisposable
        {
            ~Finalized#() { Console.Write(1); }

            public void Dispose() { GC.SuppressFinalize(this); }
        }
        """,
        """
        public class Open# : IDisposable
        {
            public virtual void Dispose() { GC.SuppressFinalize(this); }
        }

        public struct Value# : IDisposable
        {
            public void Dispose() { GC.SuppressFinalize(this); }
        }

        public void Suppress#(object other) => GC.SuppressFinalize(other);
        """,
        """
        public int Alloc#(int n) { Span<int> buffer = stackalloc int[n]; return buffer.Length; }
        public int Guarded#(int n) { Span<int> buffer = n <= 256 ? stackalloc int[n] : new int[n]; return buffer.Length; }
        public int Constant#() { Span<int> buffer = stackalloc int[16]; return buffer.Length; }
        public int Early#(int n) { if (n > 256) { return 0; } Span<int> buffer = stackalloc int[n]; return buffer.Length; }
        public int Clamp#(int n) { Span<byte> buffer = stackalloc byte[Math.Min(n, 256)]; return buffer.Length; }
        """,
        """
        public int Literal#() { Span<int> buffer = stackalloc int[] { 1, 2, 3 }; return buffer.Length; }
        public int Checked#(int n) { Span<byte> buffer = stackalloc byte[checked(n * 4)]; return buffer.Length; }
        public int LocalConst#(int n) { const int max = 128; Span<byte> buffer = n <= max ? stackalloc byte[n] : new byte[n]; return buffer.Length; }
        public int Loop#(int n) { var total = 0; for (var i = 0; i < n; i++) { Span<byte> buffer = stackalloc byte[n]; total += buffer.Length; } return total; }
        public Func<int, int> InLambda# => k => { Span<int> span = stackalloc int[k]; return span.Length; };
        """,
        """
        private readonly int _length#;
        public int Field#() { Span<char> buffer = stackalloc char[_length#]; return buffer.Length; }
        public int Ternary#(int n) { Span<byte> buffer = n > 1024 ? new byte[n] : stackalloc byte[n]; return buffer.Length; }
        public int Switch#(int n) { Span<byte> buffer = stackalloc byte[n switch { < 0 => 0, > 64 => 64, _ => n }]; return buffer.Length; }
        public int Pool#(int n) { var rented = System.Buffers.ArrayPool<byte>.Shared.Rent(n); try { return rented.Length; } finally { System.Buffers.ArrayPool<byte>.Shared.Return(rented); } }
        """,
        """
        public void Return#(string[] items) { System.Buffers.ArrayPool<string>.Shared.Return(items); }
        public void Cleared#(string[] items) { System.Buffers.ArrayPool<string>.Shared.Return(items, true); }
        public void NotCleared#(string[] items) => System.Buffers.ArrayPool<string>.Shared.Return(items, false);
        public void Named#(object[] items) => System.Buffers.ArrayPool<object>.Shared.Return(items, clearArray: false);
        public void Values#(int[] items) => System.Buffers.ArrayPool<int>.Shared.Return(items);
        """,
        """
        public void Generic#<T>(T[] items) => System.Buffers.ArrayPool<T>.Shared.Return(items);
        public void Created#(string[] items) { var pool = System.Buffers.ArrayPool<string>.Create(); pool.Return(items); }
        public void Tuples#((string, int)[] items) => System.Buffers.ArrayPool<(string, int)>.Shared.Return(items);
        public void Structs#(System.Collections.Generic.KeyValuePair<string, int>[] items) => System.Buffers.ArrayPool<KeyValuePair<string, int>>.Shared.Return(items);
        """,
        """
        private readonly System.Collections.Concurrent.ConcurrentDictionary<int, string> _cache# = new();
        public string Get#(int key, string prefix) => _cache#.GetOrAdd(key, k => prefix + k);
        public string Own#(int key) => _cache#.GetOrAdd(key, k => k.ToString());
        public string Capturing#(int key) => _cache#.GetOrAdd(key, k => key.ToString());
        public string Update#(int key, string value) => _cache#.AddOrUpdate(key, k => value, (k, old) => value + old);
        """,
        """
        public void Queue#(int n) => ThreadPool.QueueUserWorkItem(_ => Console.Write(n));
        public Task Start#(int n) => Task.Factory.StartNew(() => n + 1);
        public Task StartState#(int n) => Task.Factory.StartNew(o => (int)o! + 1, n);
        public CancellationTokenRegistration Register#(CancellationToken token, int n) => token.Register(() => Console.Write(n));
        public void Timer#(int n) { using var timer = new Timer(_ => Console.Write(n), null, 0, 100); }
        """,
        """
        public bool Same#<T>(T left, T right) => left!.Equals(right);
        public bool Static#<T>(T left, T right) => object.Equals(left, right);
        public bool Plain#<T>(T left, T right) => Equals(left, right);
        public bool Default#<T>(T left, T right) => EqualityComparer<T>.Default.Equals(left, right);
        public bool Struct#<T>(T left, T right) where T : struct => left.Equals(right);
        public bool Class#<T>(T left, T right) where T : class => left.Equals(right);
        """,
        """
        public bool Contains#<T>(List<T> list, T item)
        {
            foreach (var entry in list)
            {
                if (entry!.Equals(item))
                {
                    return true;
                }
            }

            return false;
        }

        public bool Negated#<T>(T left, T right) => !left!.Equals(right);
        public bool Safe#<T>(T left, T right) => left?.Equals(right) == true;
        public bool Equatable#<T>(T left, T right) where T : IEquatable<T> => left.Equals(right);
        public Func<T, T, bool> Lambda#<T>() => (left, right) => left!.Equals(right);
        """,
        """
        public static byte[] Header# => new byte[] { 1, 2, 3 };
        private static readonly byte[] Magic# = { 0x50, 0x4B };
        public static readonly byte[] Text# = Encoding.UTF8.GetBytes("hello");
        public static ReadOnlySpan<byte> Span# => new byte[] { 1, 2 };
        public static byte[] Collection# => [1, 2, 3];
        """,
        """
        private static readonly byte[] Used# = { 1, 2 };
        public int Use#() => Used#.Length;
        private static readonly byte[] Written# = new byte[4];
        public void Write#() { Written#[0] = 1; }
        public byte[] Instance# { get; } = new byte[] { 1 };
        public static byte[] Method#() => new byte[] { 1 };
        public static IReadOnlyList<byte> List# => new byte[] { 1, 2 };
        public static byte[] Exposed# => Magic2#;
        private static readonly byte[] Magic2# = { 9 };
        """,
        """
        public struct Immutable#
        {
            public int X { get; }
            public int Y { get; }
            public Immutable#(int x, int y) { X = x; Y = y; }
        }

        public struct Fields# { public readonly int A; public readonly string B; }
        public struct Setter# { public int A { get; set; } }
        public struct Init# { public int A { get; init; } }
        """,
        """
        public partial struct Split# { public int X { get; } }
        public partial struct Split# { public int Y { get; } }
        public ref struct Ref# { public int X { get; } }
        public struct Writes# { private int _count#; public void Bump() { _count#++; } }
        public struct Generic#<T> { public T Value { get; } public Generic#(T value) { Value = value; } }
        public struct WithEvent# { public event EventHandler? Raised; }
        """,
        """
        public struct Stat# { public static int Shared; public int Value { get; } }
        public struct Explicit# : IDisposable { public int Value { get; } void IDisposable.Dispose() { } }
        public struct Primary#(int a) { public int Double => a * 2; }
        public readonly struct Already# { public int Value { get; } }
        """,
        """
        public readonly partial struct ReadonlyPart# { public int X { get; } }
        public readonly partial struct ReadonlyPart# { public int Y { get; } }
        public partial struct Fielded# { public int A; }
        public partial struct Fielded# { public string? B; }
        public struct Whole# { public int X { get; } public int Y { get; } }
        """,
        """
        public struct PrimaryReadonly#(int a, string b) { public int Sum { get; } = a + b.Length; }
        public struct PrimaryField#(int a) { public int Value { get; set; } = a; }
        public partial struct PrimaryPart#(int a) { public int Doubled => a * 2; }
        public partial struct PrimaryPart# { public int Extra { get; } }
        public readonly struct PrimaryReadonlyType#(int a) { public int Value => a; }
        public struct PrimaryUnused#(int a) { public int Plain { get; } }
        """,
        """
        private const int Digest# = sizeof(ulong);
        public static int Length# => Digest#;
        public static int Block# { get { return 16; } }
        public static int Product# => 4 * 4;
        public int ViaGetter#() { Span<byte> buffer = stackalloc byte[Length#]; buffer[0] = 7; return buffer[0]; }
        public int ViaBlock#() { Span<byte> buffer = stackalloc byte[Block#]; return buffer.Length; }
        public int ViaProduct#() { Span<byte> buffer = stackalloc byte[Product#]; return buffer.Length; }
        public int ViaConst#() { Span<byte> buffer = stackalloc byte[Digest#]; return buffer.Length; }
        """,
        """
        public static int Mutable# { get; set; } = 8;
        private static int Backing# = 8;
        public static int Backed# => Backing#;
        public static int Runtime# => Environment.ProcessorCount;
        public int Instance# => 8;
        public int ViaMutable#() { Span<byte> buffer = stackalloc byte[Mutable#]; return buffer.Length; }
        public int ViaBacked#() { Span<byte> buffer = stackalloc byte[Backed#]; return buffer.Length; }
        public int ViaRuntime#() { Span<byte> buffer = stackalloc byte[Runtime#]; return buffer.Length; }
        public int ViaInstance#() { Span<byte> buffer = stackalloc byte[Instance#]; return buffer.Length; }
        """,
        """
        public static class Sizes#
        {
            public const int Word# = 8;
            public static int Bytes# => Word#;
            public static int Doubled# => Word# * 2;
            public static int Variable# { get; set; } = 3;
        }

        public int Nested#() { Span<byte> buffer = stackalloc byte[Sizes#.Bytes#]; return buffer.Length; }
        public int Doubled#() { Span<byte> buffer = stackalloc byte[Sizes#.Doubled#]; return buffer.Length; }
        public int Variable#() { Span<byte> buffer = stackalloc byte[Sizes#.Variable#]; return buffer.Length; }
        """,
        """
        public int Cast#(int a) => (int)(object)a;
        public T Back#<T>(int a) => (T)(object)a;
        public long Wide#(int a) => (long)(object)a;
        public string Text#(string s) => (string)(object)s;
        public int Struct#<T>(T v) where T : struct => (int)(object)v;
        public bool Is#<T>(T v) => (object)v! is int;
        """,
        """
        public double Double#(double d) => (double)(object)d;
        public T Same#<T>(T v) => (T)(object)v!;
        public int Nullable#(int? n) => (int)(object)n!;
        public System.DayOfWeek Enum#(int n) => (System.DayOfWeek)(object)n;
        public int Unbox#(object o) => (int)o;
        public Func<int, int> Lambda# => v => (int)(object)v;
        """,
        """
        private readonly List<int> _items# = new();
        public List<int> Items# => new List<int>(_items#);
        public int[] Array# => _items#.ToArray();
        public IReadOnlyList<int> Read# => _items#.ToList();
        public List<int> Block# { get { return _items#.ToList(); } }
        public IEnumerable<int> Spread# => [.. _items#];
        public List<int> Stored# { get; } = new();
        public IReadOnlyCollection<int> Wrapped# => _items#.AsReadOnly();
        """,
        """
        private readonly Dictionary<int, int> _map# = new();
        public Dictionary<int, int> Map# => new(_map#);
        public HashSet<int> Set# => new HashSet<int>(_map#.Keys);
        public System.Collections.Immutable.ImmutableArray<int> Immutable# => System.Collections.Immutable.ImmutableArray.CreateRange(_map#.Values);
        public int[] Local# { get { var copy = _map#.Keys.ToArray(); return copy; } }
        public List<int> Guard# { get { if (_map#.Count == 0) { return new List<int>(); } return new List<int>(_map#.Keys); } }
        public List<int> Sorted# => _map#.Keys.OrderBy(x => x).ToList();
        public int Method#() => _map#.Keys.ToArray().Length;
        """,
        """
        private static int Sum#(params int[] values) => values.Length;
        public int One#(int a) => Sum#(new int[] { a, a });
        public int Two#(int a) => Sum#(new[] { a, a });
        public int Three#() => Sum#(new int[0]);
        public int Four#() => Sum#(new int[3]);
        public int Five#(int[] xs) => Sum#(xs);
        public int Six#(int a) => Sum#([a, a]);
        public int Seven#() => Sum#(new int[] { });
        public int Eight#() => Sum#(new[] { 1 });
        """,
        """
        private static int Count#(params object[] values) => values.Length;
        public int One#(int a) => Count#(new object[] { a, a });
        public int Two#(int a) => Count#(new object[] { a });
        public int Three#(object[] values) => Count#(values);
        public string Join#(string a) => string.Join(",", new string[] { a, a });
        public string Format#(int a) => string.Format("{0}", new object[] { a });
        public string Path#(string a) => System.IO.Path.Combine(new[] { a, a });
        public string Concat#(string a) => string.Concat(new string[] { a, a });
        """,
        """
        public int Sum#(int[] values) => Total#(values[1..]);
        private static int Total#(ReadOnlySpan<int> value) => value.Length;
        public ReadOnlySpan<int> Slice#(int[] values) => values[2..5];
        public int Dynamic#(int[] values, Range range) => Total#(values[range]);
        public Span<int> Hat#(int[] values) => values[^3..];
        public int Copy#(int[] values) { var copy = values[1..]; return copy.Length; }
        public ReadOnlySpan<byte> Bytes#(byte[] values) => values[..4];
        public ReadOnlySpan<char> Chars#(string text) => text[1..].AsSpan();
        """,
        """
        public event EventHandler? Changed#;
        public void Raise#() => Changed#?.Invoke(this, new EventArgs());
        public void Direct#(object? sender) { EventHandler handler = (s, e) => { }; handler(sender, new EventArgs()); }
        private readonly EventArgs _args# = new EventArgs();
        public EventArgs Created#() { EventArgs e = new(); return e; }
        public EventArgs Empty#() => EventArgs.Empty;
        public EventArgs Spaced#() => new /* c */ System.EventArgs( );
        """,
        """
        public sealed class Args# : EventArgs { }
        public EventArgs Derived#() => new Args#();
        public void Take#(object? sender, EventArgs e) { }
        public void Call#() => Take#(this, new EventArgs());
        public event EventHandler<EventArgs>? Generic#;
        public void Fire#() { Generic#?.Invoke(this, new EventArgs()); }
        """,
    ];

    /// <summary>Statements aimed at PSH1000 to PSH1022.</summary>
    private static readonly string[] Statements =
    [
        """
        Func<int, int> double# = x# => x# * 2;
        a = double#(a);
        """,
        """
        Func<int, int> capture# = x# => x# + a;
        a = capture#(a);
        """,
        """
        var zero# = new int[0];
        a += zero#.Length;
        """,
        """
        var slice# = xs[1..];
        a += slice#.Length;
        """,
        """
        a += (int)(object)a;
        """,
        """
        var joined# = string.Join(",", new string[] { s, s });
        a += joined#.Length;
        """,
        """
        EventHandler handler# = (sender#, e#) => { };
        handler#(null, new EventArgs());
        """,
        """
        var pooled# = System.Buffers.ArrayPool<string>.Shared.Rent(4);
        System.Buffers.ArrayPool<string>.Shared.Return(pooled#);
        """,
        """
        GC.SuppressFinalize(s);
        """,
        """
        var cache# = new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
        a += cache#.GetOrAdd(s, key# => key#.Length + a);
        """,
        """
        var items# = new List<string>(xs.Length);
        var copy# = new List<string>(items#);
        a += copy#.Count;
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
