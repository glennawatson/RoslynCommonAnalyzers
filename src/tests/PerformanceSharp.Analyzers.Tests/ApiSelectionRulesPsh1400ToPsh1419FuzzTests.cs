// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the API selection analyzers and code fixes PSH1400 to PSH1419 with generated programs.</summary>
public class ApiSelectionRulesPsh1400ToPsh1419FuzzTests
{
    /// <summary>The API selection analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Psh1400PreferStaticHashDataAnalyzer),
            typeof(Psh1402PreferConstOverStaticReadonlyAnalyzer),
            typeof(Psh1403RemoveRedundantDefaultInitializationAnalyzer),
            typeof(Psh1409ThrowHelperAnalyzer),
            typeof(Psh1410AggressiveInliningAnalyzer),
            typeof(Psh1412UseSharedRandomAnalyzer),
            typeof(Psh1413UseUnixEpochFieldAnalyzer),
            typeof(Psh1414MarkMembersStaticAnalyzer),
            typeof(Psh1415UseConcreteTypeAnalyzer),
            typeof(Psh1419PreferBuiltInTimeZoneAnalyzer),
        ],
        [
            typeof(Psh1400PreferStaticHashDataCodeFixProvider),
            typeof(Psh1402PreferConstOverStaticReadonlyCodeFixProvider),
            typeof(Psh1403RemoveRedundantDefaultInitializationCodeFixProvider),
            typeof(Psh1409ThrowHelperCodeFixProvider),
            typeof(Psh1410AggressiveInliningCodeFixProvider),
            typeof(Psh1412UseSharedRandomCodeFixProvider),
            typeof(Psh1413UseUnixEpochFieldCodeFixProvider),
            typeof(Psh1414MarkMembersStaticCodeFixProvider),
            typeof(Psh1415UseConcreteTypeCodeFixProvider),
            typeof(Psh1419PreferBuiltInTimeZoneCodeFixProvider),
        ]);

    /// <summary>Class members aimed at PSH1400 to PSH1419.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public byte[] Sha256#(byte[] data) { using var sha = System.Security.Cryptography.SHA256.Create(); return sha.ComputeHash(data); }
        public byte[] Direct#(byte[] data) => System.Security.Cryptography.SHA256.Create().ComputeHash(data);
        public byte[] Md5#(byte[] data) { using (var hash = System.Security.Cryptography.MD5.Create()) { return hash.ComputeHash(data); } }
        """,
        """
        public byte[] Sha1#(byte[] data) { using var hash = System.Security.Cryptography.SHA1.Create(); return hash.ComputeHash(data); }
        public byte[] Sha512#(byte[] data) { using var hash = System.Security.Cryptography.SHA512.Create(); return hash.ComputeHash(data); }
        public byte[] Stream#(Stream data) { using var hash = System.Security.Cryptography.SHA256.Create(); return hash.ComputeHash(data); }
        public byte[] Range#(byte[] data) { using var hash = System.Security.Cryptography.SHA384.Create(); return hash.ComputeHash(data, 0, 1); }
        """,
        """
        public byte[] Reused#(byte[] data)
        {
            using var hash = System.Security.Cryptography.SHA256.Create();
            hash.ComputeHash(data);
            return hash.ComputeHash(data);
        }

        public byte[] Named#(byte[] data) { using var hash = System.Security.Cryptography.HashAlgorithm.Create("SHA256")!; return hash.ComputeHash(data); }
        public byte[] Static#(byte[] data) => System.Security.Cryptography.SHA256.HashData(data);
        """,
        """
        private static readonly int Size# = 16;
        private static readonly string Name# = "name";
        private static readonly int Computed# = 4 * 8;
        private static readonly double Pi# = 3.14;
        private static readonly char Separator# = ',';
        private static readonly bool Flag# = true;
        private static readonly string? Missing# = null;
        """,
        """
        private static readonly System.DayOfWeek Day# = System.DayOfWeek.Monday;
        private static readonly int[] Array# = { 1 };
        private static readonly int Derived# = Base# + 1;
        private static readonly int Base# = 3;
        public static readonly int Public# = 3;
        internal static readonly long Wide# = 5L;
        private static readonly TimeSpan Span# = TimeSpan.FromSeconds(1);
        """,
        """
        private static readonly int Shared# = 1;
        public ref readonly int Reference#() => ref Shared#;

        // A comment before the field.
        [Obsolete("old")]
        private static readonly int Attributed# = 2; // trailing
        """,
        """
        private int _count# = 0;
        private string? _name# = null;
        private bool _flag# = false;
        private object? _object# = default;
        private int? _nullable# = default(int?);
        private DateTime _date# = default(DateTime);
        private double _double# = 0.0;
        private char _char# = '\0';
        """,
        """
        public int Prop# { get; set; } = 0;
        private static int _static# = 0;
        private int[]? _array# = null;
        private readonly int _readonly# = 0;
        private int _first#, _second# = 0;
        private int _hex# = 0x0;
        private long _long# = 0L;
        private System.DayOfWeek _day# = 0;
        public string Text# { get; set; } = null!;
        private int _kept# = 1;
        private int _expression# = 1 - 1;
        """,
        """
        public void Null#(string value) { if (value == null) { throw new ArgumentNullException(nameof(value)); } }
        public void Range#(int n) { if (n < 0) throw new ArgumentOutOfRangeException(nameof(n)); }
        public void Empty#(string v) { if (string.IsNullOrEmpty(v)) throw new ArgumentException("empty", nameof(v)); }
        public void Blank#(string v) { if (string.IsNullOrWhiteSpace(v)) throw new ArgumentException("blank", nameof(v)); }
        public void Is#(object o) { if (o is null) throw new ArgumentNullException(nameof(o), "message"); }
        """,
        """
        private bool _disposed#;
        public void Disposed#() { if (_disposed#) throw new ObjectDisposedException(GetType().Name); }
        public void Zero#(int n) { if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n)); }
        public void Else#(int n) { if (n == 0) { throw new ArgumentOutOfRangeException("n"); } else { Console.Write(n); } }
        public void Big#(int n) { if (n > 10) throw new ArgumentOutOfRangeException(nameof(n), n, "too big"); }
        public void Equal#(int n, int m) { if (n == m) throw new ArgumentOutOfRangeException(nameof(n)); }
        public void Max#(int n, int m) { if (n >= m) throw new ArgumentOutOfRangeException(nameof(n)); }
        """,
        """
        public string Coalesce#(string? v) { var x = v ?? throw new ArgumentNullException(nameof(v)); return x; }
        public string Expression#(string? v) => v ?? throw new ArgumentNullException(nameof(v));
        public void Trivia#(string? v)
        {
            // guard the argument
            if (v is null) /* null */ { throw new ArgumentNullException(nameof(v)); } // done
        }

        public void Custom#(string? v) { if (v is null) { throw new InvalidOperationException("no value"); } }
        public void Message#(string? v) { if (v == null) { throw new ArgumentNullException("v", "message"); } }
        """,
        """
        private int _value#;
        public int Get#() => _value#;
        public int Forward#(int x) => Compute#(x);
        private static int Compute#(int x) => x + 1;
        public int Prop# { get { return _value#; } }
        public void Set#(int x) { _value# = x; }
        public int Wrap#(int x) { return Compute#(x); }
        """,
        """
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public int Already#(int x) => x;
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        public int Never#(int x) => x;
        [System.Runtime.CompilerServices.MethodImpl(256)]
        public int Number#(int x) => x;
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
        public int Optimized#(int x) => x;
        [Obsolete("old")]
        public int Attributed#(int x) => x;
        """,
        """
        public T Generic#<T>(T x) => x;
        public Task<int> Task#(int x) => Task.FromResult(x);
        public async Task<int> Async#(int x) => await Task.FromResult(x);
        public IEnumerable<int> Iterator#() { yield return 1; }
        public int Throws#(int x) => throw new InvalidOperationException();
        public int Local#(int x) { int Inner(int y) => y; return Inner(x); }
        """,
        """
        public int Random#() => new Random().Next(6);
        private readonly Random _random# = new Random();
        private Random _seeded# = new(42);
        public int Tick#() => new Random(Environment.TickCount).Next();
        public int Local#() { var random = new Random(); return random.Next(); }
        public Random Make#() => new Random();
        public int Shared#() => Random.Shared.Next();
        """,
        """
        public sealed class Custom# : Random { }
        public Random Derived#() => new Custom#();
        public double Next#() { Random random = new(); return random.NextDouble(); }
        public int Inline#() => new /* c */ Random( ).Next();
        """,
        """
        public DateTime Epoch#() => new DateTime(1970, 1, 1);
        public DateTime Utc#() => new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        public DateTimeOffset Offset#() => new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public DateTime Declared#() { DateTime epoch = new(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc); return epoch; }
        public DateTime Library#() => DateTime.UnixEpoch;
        public DateTime Other#() => new DateTime(1971, 1, 1);
        """,
        """
        public DateTime Ticks#() => new DateTime(621355968000000000L);
        public DateTime Parsed#() => DateTime.Parse("1970-01-01");
        public double Seconds#() => (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
        public DateTime Local#() => new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);
        public DateTimeOffset Wrapped#() => new DateTimeOffset(new DateTime(1970, 1, 1), TimeSpan.Zero);
        public DateTimeOffset Static#() => DateTimeOffset.UnixEpoch;
        """,
        """
        public int Pure#(int x) => x * 2;
        public string Name#() => "name";
        public int Prop# => 42;
        public int Block# { get { return 1; } }
        public int Hash#() => GetHashCode();
        public int Self#() => this.GetHashCode();
        public int Generic#<T>(T x) => 1;
        public static int Static#() => 1;
        """,
        """
        private int _field#;
        public int Uses#() => _field# + 1;
        public int Calls#() => Helper#(1);
        private static int Helper#(int x) => x;
        public event EventHandler? Raised#;
        public void Fire#() => Raised#?.Invoke(this, EventArgs.Empty);
        public int Lambda#() { Func<int> f = () => 3; return f(); }
        public int Nameof#() => nameof(Uses#).Length;
        """,
        """
        public sealed class Impl# : IComparable { public int CompareTo(object? o) => 0; }
        public Task<int> Done#() => Task.FromResult(1);
        public async Task<int> Waits#() { await Task.Yield(); return 1; }
        public int Local#() { int Inner() => 3; return Inner(); }
        public int Capture#() { var local = 1; int Inner() => local; return Inner(); }
        """,
        """
        private readonly IList<int> _list# = new List<int>();
        private IDictionary<string, int> _map# = new Dictionary<string, int>();
        private IReadOnlyList<int> _readOnly# = new List<int>();
        private ISet<int> _set# = new HashSet<int>();
        private IEnumerable<int> _array# = new[] { 1 };
        public IList<int> Prop# { get; } = new List<int>();
        """,
        """
        public IEnumerable<int> Make#() { IEnumerable<int> items = new List<int>(); return items; }
        public int Count#() { ICollection<int> c = new List<int>(); c.Add(1); return c.Count; }
        private IList<int> _assigned#;
        public void Set#() { _assigned# = new List<int>(); }
        private IList<int> _two# = new List<int>();
        public void Swap#() { _two# = new int[1]; }
        public void Param#(IList<int> p) { }
        """,
        """
        public int Zone#(string id) => TimeZoneInfo.FindSystemTimeZoneById(id).BaseUtcOffset.Hours;
        public string Convert#(string id) => TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, id).ToString();
        public bool Iana#(string id) => TimeZoneInfo.TryConvertIanaIdToWindowsId(id, out var windows) && windows is not null;
        public bool Windows#(string id) => TimeZoneInfo.TryConvertWindowsIdToIanaId(id, out var iana) && iana is not null;
        """,
    ];

    /// <summary>Statements aimed at PSH1400 to PSH1419.</summary>
    private static readonly string[] Statements =
    [
        """
        var limit# = 10;
        a += limit#;
        """,
        """
        int size# = 4;
        string name# = "name";
        a += size# + name#.Length;
        """,
        """
        var mutated# = 1;
        mutated# = 2;
        a += mutated#;
        """,
        """
        var captured# = 2;
        Func<int> read# = () => captured#;
        a += read#();
        """,
        """
        var rnd# = new Random();
        a += rnd#.Next(10);
        """,
        """
        a += new Random().Next();
        """,
        """
        var epoch# = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        a += epoch#.Year;
        """,
        """
        IList<int> list# = new List<int>();
        list#.Add(a);
        a = list#.Count;
        """,
        """
        IEnumerable<int> seq# = new List<int> { 1 };
        a += seq#.Count();
        """,
        """
        ICollection<string> set# = new HashSet<string>();
        set#.Add(s);
        """,
        """
        IDictionary<string, int> map# = new Dictionary<string, int>();
        map#[s] = a;
        """,
        """
        var typed# = (IList<int>)new List<int>();
        a += typed#.Count;
        """,
        """
        using var sha# = System.Security.Cryptography.SHA256.Create();
        a += sha#.ComputeHash(new byte[] { 1 }).Length;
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
