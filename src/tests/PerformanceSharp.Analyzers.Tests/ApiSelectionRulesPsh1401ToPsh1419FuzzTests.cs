// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the PSH1401 to PSH1419 API selection analyzers and their code fixes with generated programs.</summary>
public class ApiSelectionRulesPsh1401ToPsh1419FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Psh1401SealAttributeTypesAnalyzer),
            typeof(Psh1402PreferConstOverStaticReadonlyAnalyzer),
            typeof(Psh1403RemoveRedundantDefaultInitializationAnalyzer),
            typeof(Psh1404PreferTypeofAssemblyAnalyzer),
            typeof(Psh1409ThrowHelperAnalyzer),
            typeof(Psh1410AggressiveInliningAnalyzer),
            typeof(Psh1411SealNonDerivedTypeAnalyzer),
            typeof(Psh1412UseSharedRandomAnalyzer),
            typeof(Psh1413UseUnixEpochFieldAnalyzer),
            typeof(Psh1414MarkMembersStaticAnalyzer),
            typeof(Psh1415UseConcreteTypeAnalyzer),
            typeof(Psh1416CacheSerializerOptionsAnalyzer),
            typeof(Psh1418PerCallHttpClientAnalyzer),
            typeof(Psh1419PreferBuiltInTimeZoneAnalyzer),
        ],
        [
            typeof(Psh1401SealAttributeTypesCodeFixProvider),
            typeof(Psh1402PreferConstOverStaticReadonlyCodeFixProvider),
            typeof(Psh1403RemoveRedundantDefaultInitializationCodeFixProvider),
            typeof(Psh1404PreferTypeofAssemblyCodeFixProvider),
            typeof(Psh1409ThrowHelperCodeFixProvider),
            typeof(Psh1410AggressiveInliningCodeFixProvider),
            typeof(Psh1411SealNonDerivedTypeCodeFixProvider),
            typeof(Psh1412UseSharedRandomCodeFixProvider),
            typeof(Psh1413UseUnixEpochFieldCodeFixProvider),
            typeof(Psh1414MarkMembersStaticCodeFixProvider),
            typeof(Psh1415UseConcreteTypeCodeFixProvider),
            typeof(Psh1419PreferBuiltInTimeZoneCodeFixProvider),
        ]);

    /// <summary>Class members aimed at PSH1401 to PSH1419.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public class Marker#Attribute : Attribute
        {
            public string? Name { get; set; }
        }

        public abstract class Abstract#Attribute : Attribute
        {
        }

        public sealed class Sealed#Attribute : Attribute
        {
        }
        """,
        """
        [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
        public class Outer#Attribute : Attribute
        {
        }

        public class Inner#Attribute : Outer#Attribute
        {
        }

        public class Plain#
        {
        }
        """,
        """
        public class Root#Attribute : Attribute { }
        public class Mid#Attribute : Root#Attribute { }
        public class Leaf#Attribute : Mid#Attribute { }
        public sealed class Done#Attribute : Attribute { }
        """,
        """
        public class Holder#
        {
            public class Nested#Attribute : Attribute { }
            public class Child#Attribute : Nested#Attribute { }
            public class Free#Attribute : Attribute { }
        }
        """,
        """
        public class Constraint#Attribute : Attribute { }
        public class Free#Attribute : Attribute { }
        public void Use#<T>(T value) where T : Constraint#Attribute { }
        public class Box#<T> where T : Constraint#Attribute { }
        public interface IHold#<T> where T : Constraint#Attribute { }
        """,
        """
        public class Scoped#Attribute : Attribute { }
        public class Loose#Attribute : Attribute { }
        public void Local#() { static void Take<T>(T value) where T : Scoped#Attribute { } Take<Scoped#Attribute>(default!); }
        """,
        """
        public class Open# { }
        public class Closed# { }
        public class Child# : Open# { }
        public class Generic#<T> { }
        public class GenericChild# : Generic#<int> { }
        public class GenericClosed# : Generic#<string> { }
        """,
        """
        public class Bound# { }
        public class LocalBound# { }
        public void Constrained#<T>(T value) where T : Bound# { }
        public class Holder#<T> where T : Bound# { }
        public interface IConstrained#<T> where T : Bound# { }
        public void Scope#() { static void Take<T>(T value) where T : LocalBound# { } Take<LocalBound#>(default!); }
        """,
        """
        public class Outer#
        {
            public class Inner# { }
            public class Leaf# : Inner# { }
            public class Alone# { }
        }
        """,
        """
        private static readonly int Refd# = 7;
        public static ref readonly int Ref#() => ref Refd#;
        private static readonly int Plain# = 3;
        public static int Use#() => Plain# + 1;
        """,
        """
        private static readonly int Passed# = 3;
        private static int Read#(in int value) => value;
        public static int Call#() => Read#(in Passed#);
        public static int Local#() { ref readonly int local = ref Passed#; return local; }
        private static readonly int ByValue# = 4;
        private static int Take#(int value) => value;
        public static int Value#() => Take#(ByValue#);
        """,
        """
        public static class Config#
        {
            private static readonly int Written# = 1;
            private static readonly int Counter# = 0;
            private static readonly int Untouched# = 9;

            static Config#()
            {
                Written# = 2;
                Config#.Counter#++;
            }

            public static int Read#() => Written# + Counter# + Untouched#;
        }
        """,
        """
        public static class Aliased#
        {
            private static readonly int Slot# = 1;
            private static readonly int Other# = 2;

            static Aliased#()
            {
                ref int alias = ref Slot#;
                alias = 5;
                Interlocked.Exchange(ref Other#, 6);
            }
        }
        """,
        """
        public static class Compound#
        {
            private static readonly int Total# = 0;
            private static readonly long Wide# = 0L;
            private static readonly int Left# = 1;
            private static readonly int Right# = 2;

            static Compound#()
            {
                Total# += 3;
                Wide#--;
                (Left#, Right#) = (3, 4);
            }
        }
        """,
        """
        public static partial class Parts#
        {
            private static readonly int Shared# = 4;
            private static readonly int Elsewhere# = 6;
        }

        public static partial class Parts#
        {
            static Parts#() { Elsewhere# = 8; }

            public static int Read#() => Shared# + Elsewhere#;
        }
        """,
        """
        private static readonly int Limit# = 5;

        private static readonly string Name# = "name" + "x";

        private static readonly double Ratio# = 1.5 * 2;

        private static readonly int Computed# = Environment.ProcessorCount;

        private static readonly int[] Table# = [1, 2];

        public static readonly int Public# = 3;

        private static readonly TimeSpan Span# = TimeSpan.FromSeconds(1);

        private static readonly char Separator# = ',';

        private static readonly int First# = 1, Second# = 2;

        private static readonly int? Nullable# = 4;
        """,
        """
        public const int Base# = 10;

        private static readonly int Derived# = Base# * 2;

        private static readonly long Wide# = Derived# + 1L;

        private static readonly string Text# = "v" + Base#;

        public int Local#()
        {
            var limit = 5;
            var name = "x";
            int changed = 2;
            changed++;
            return limit + name.Length + changed;
        }

        public int Captured#()
        {
            var captured = 4;
            Func<int> read = () => captured;
            return read();
        }

        public int Address#()
        {
            var value = 3;
            return Take#(ref value);
        }

        private static int Take#(ref int value) => value;
        """,
        """
        private int _zero# = 0;

        private string? _text# = null;

        private bool _flag# = false;

        private double _ratio# = 0.0;

        private char _char# = '\0';

        private int? _nullable# = default;

        private object? _object# = default(object);

        private DateTime _when# = default;

        private int[]? _array# = default;

        private readonly int _readonlyZero# = 0;

        private static int s_staticZero# = 0;

        private int _one# = 1;

        private int _a#, _b# = 0, _c# = 1;

        private Guid _guid# = default(Guid);

        private (int, int) _pair# = default;

        public int Property# { get; set; } = 0;
        """,
        """
        public System.Reflection.Assembly Executing#() => System.Reflection.Assembly.GetExecutingAssembly();

        public string? Name#() => System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;

        public System.Reflection.Assembly FromType#() => typeof(%).Assembly;

        public static System.Reflection.Assembly StaticExecuting#() => System.Reflection.Assembly.GetExecutingAssembly();

        public Func<System.Reflection.Assembly> Group#() => System.Reflection.Assembly.GetExecutingAssembly;

        public sealed class Nested#
        {
            public System.Reflection.Assembly Executing() => System.Reflection.Assembly.GetExecutingAssembly();
        }
        """,
        """
        public void Null#(string? value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }
        }

        public void Range#(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }
        }

        public void Empty#(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("empty", nameof(value));
            }
        }

        public void Blank#(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("blank", nameof(value));
        }
        """,
        """
        private bool _disposed#;

        public void Disposed#()
        {
            if (_disposed#)
            {
                throw new ObjectDisposedException(nameof(%));
            }
        }

        public void Positive#(int count)
        {
            if (count <= 0)
                throw new ArgumentOutOfRangeException(nameof(count), count, "must be positive");
        }

        public void Zero#(int count)
        {
            if (count == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }
        }

        public void Unrelated#(int count)
        {
            if (count > 3)
            {
                throw new InvalidOperationException("no");
            }
        }

        public void WithElse#(string? value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }
            else
            {
                Console.WriteLine(value);
            }
        }

        public void Many#(string? first, string? second)
        {
            if (first is null) throw new ArgumentNullException(nameof(first));
            if (second is null) throw new ArgumentNullException(nameof(second));
        }

        public void Coalesce#(object? value)
        {
            _ = value ?? throw new ArgumentNullException(nameof(value));
        }
        """,
        """
        private int _field#;

        public int Read#() => _field#;

        public int Forward#(int value) => Math.Abs(value);

        public string Conditional#(string? value) => value?.Trim() ?? "";

        public StringBuilder Create#() => new StringBuilder(16);

        public int Property# => _field#;

        public int Accessor# { get => _field#; }

        public int Block#()
        {
            return _field#;
        }

        public int Ternary#(int value) => value > 0 ? value : -value;

        public static int StaticForward#(int value) => Math.Max(value, 1);

        public int Generic#<T>(T value) where T : notnull => value.GetHashCode();

        public int Long#(int x, int y) => (x * y + x - y) / 3 + Math.Max(x, y) * Math.Min(x, y);
        """,
        """
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public int Already#() => 1;

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        public int NoInline#() => 1;

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining | System.Runtime.CompilerServices.MethodImplOptions.NoOptimization)]
        public int Combined#() => 2;

        [Obsolete]
        public int Attributed#() => Math.Abs(-1);

        public sealed class Box#
        {
            private readonly int[] _items = new int[1];

            public int this[int index] => _items[index];

            public static Box# operator +(Box# left, Box# right) => left;

            public static implicit operator int(Box# value) => value._items[0];

            public Box# Self() => new Box#();
        }
        """,
        """
        public class Leaf#
        {
        }

        private class PrivateLeaf#
        {
        }

        internal class InternalLeaf#
        {
            protected int Protected;

            public virtual void Hook() { }
        }

        public record RecordLeaf#(int X);

        public abstract class Abstract#
        {
        }

        public static class Static#
        {
        }

        public class Custom#Exception : Exception
        {
        }
        """,
        """
        public class Base#
        {
        }

        public class Child# : Base#
        {
        }

        public class GenericBase#<T>
        {
        }

        public class GenericChild# : GenericBase#<int>
        {
        }

        public class WithNested#
        {
            public class Inner# : WithNested#
            {
            }
        }

        public partial class Split#
        {
            public int A { get; }
        }

        public partial class Split#
        {
            public int B { get; }
        }
        """,
        """
        private readonly Random _random# = new Random();

        private Random _field# = new();

        private static readonly Random Cached# = new Random();

        public int Roll#() => new Random().Next(6);

        public int Seeded#() => new Random(42).Next();

        public int Shared#() => Random.Shared.Next();

        public int Local#()
        {
            Random random = new();
            return random.Next();
        }

        public double Initializer#()
        {
            var random = new Random();
            return random.NextDouble();
        }

        public Random Returned#() => new Random();

        public int Passed#()
        {
            var random = new Random();
            return Use#(random);
        }

        private static int Use#(Random random) => random.Next();
        """,
        """
        public DateTime Epoch#() => new DateTime(1970, 1, 1);

        public DateTime EpochUtc#() => new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public DateTimeOffset OffsetEpoch#() => new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);

        public DateTimeOffset TargetTyped#() => new(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);

        public DateTime NotEpoch#() => new DateTime(1971, 1, 1);

        public DateTime WithTime#() => new DateTime(1970, 1, 1, 0, 0, 1, DateTimeKind.Utc);

        public DateTime Variable#(int year) => new DateTime(year, 1, 1);

        public DateTime Ticks#() => new DateTime(621355968000000000L, DateTimeKind.Utc);

        public DateTime Kind#(DateTimeKind kind) => new DateTime(1970, 1, 1, 0, 0, 0, kind);

        public DateTime Milliseconds#() => new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

        public double Seconds#(DateTime when) => (when - new DateTime(1970, 1, 1)).TotalSeconds;

        private static readonly DateTime EpochField# = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public const int EpochYear# = 1970;

        public DateTime Constant#() => new DateTime(EpochYear#, 1, 1);
        """,
        """
        private int _state#;

        private int Pure#(int x) => x * 2;

        private int UsesState#() => _state# + 1;

        internal string Format#(int x)
        {
            return x.ToString();
        }

        private int Computed# => 4 + 5;

        private int Getter# { get { return 7; } }

        private int Block#(int x)
        {
            return Math.Abs(x);
        }

        private static int AlreadyStatic#(int x) => x;

        public int Visible#(int x) => x;
        """,
        """
        private int Recursive#(int x) => x <= 0 ? 0 : Recursive#(x - 1);

        private int Helper#() => 1;

        private int Caller#() => Helper#();

        private int UsesBase#() => GetHashCode();

        private int UsesThis#() => this.GetHashCode();

        private string Lambda#(int x)
        {
            Func<int> f = () => x;
            return f().ToString();
        }

        private int Generic#<T>(T value) => value is null ? 0 : 1;

        private int LocalFunction#(int x)
        {
            int Inner(int y) => y + x;
            return Inner(2);
        }

        private string NameOf#() => nameof(NameOf#);
        """,
        """
        public int Local#()
        {
            IList<int> items = new List<int>();
            items.Add(1);
            return items.Count;
        }

        private IList<int> _items# = new List<int>();

        public void UseField#() => _items#.Add(1);

        private IDictionary<string, int> _map# = new Dictionary<string, int>();

        public int ReadMap#() => _map#["a"];

        public int Indexer#()
        {
            IList<int> list = new List<int>();
            list.Add(1);
            return list[0];
        }
        """,
        """
        public int Linq#()
        {
            IEnumerable<int> items = new List<int>();
            return items.Count();
        }

        public int Passed#()
        {
            ICollection<int> values = new List<int>();
            return Take#(values);
        }

        private static int Take#(ICollection<int> values) => values.Count;

        public int Array#()
        {
            IEnumerable<int> items = new int[] { 1 };
            return items.Count();
        }

        public int Captured#()
        {
            IList<int> list = new List<int>();
            Func<int> f = () => list.Count;
            return f();
        }

        public void ReadOnly#()
        {
            IReadOnlyList<int> items = new List<int>();
            _ = items[0];
        }

        public void Disposable#()
        {
            IDisposable stream = new MemoryStream();
            stream.Dispose();
        }

        public int Ternary#(bool flag)
        {
            IList<int> list = flag ? new List<int>() : new List<int>();
            return list.Count;
        }

        public void Set#()
        {
            ISet<int> set = new HashSet<int>();
            set.Add(1);
        }
        """,
        """
        public string Serialize#(object value) =>
            System.Text.Json.JsonSerializer.Serialize(value, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

        public string Declared#(object value)
        {
            System.Text.Json.JsonSerializerOptions options = new();
            return System.Text.Json.JsonSerializer.Serialize(value, options);
        }

        private static readonly System.Text.Json.JsonSerializerOptions Cached# = new() { WriteIndented = true };

        public System.Text.Json.JsonSerializerOptions Web# => new(System.Text.Json.JsonSerializerDefaults.Web);

        public System.Text.Json.JsonSerializerOptions Accessors#
        {
            get { return new System.Text.Json.JsonSerializerOptions(); }
            set { _ = new System.Text.Json.JsonSerializerOptions(value); }
        }

        public Func<System.Text.Json.JsonSerializerOptions> Factory#() => () => new System.Text.Json.JsonSerializerOptions();

        public int Local#()
        {
            System.Text.Json.JsonSerializerOptions Make() => new() { MaxDepth = 4 };
            return Make().MaxDepth;
        }

        public T? Read#<T>(string json) =>
            System.Text.Json.JsonSerializer.Deserialize<T>(json, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
        """,
        """
        public async Task<string> Using#(string url)
        {
            using var client = new System.Net.Http.HttpClient();
            return await client.GetStringAsync(url);
        }

        public Task<string> Inline#(string url) => new System.Net.Http.HttpClient().GetStringAsync(url);

        public async Task<byte[]> Block#(string url)
        {
            using (var client = new System.Net.Http.HttpClient())
            {
                return await client.GetByteArrayAsync(url);
            }
        }

        private static readonly System.Net.Http.HttpClient Shared# = new System.Net.Http.HttpClient();

        private readonly System.Net.Http.HttpClient _client# = new();

        public async Task<string> Handler#(string url)
        {
            using var client = new System.Net.Http.HttpClient(new System.Net.Http.HttpClientHandler());
            return await client.GetStringAsync(url);
        }

        public System.Net.Http.HttpClient Create#() => new System.Net.Http.HttpClient();

        public int Timeout#() => new System.Net.Http.HttpClient().Timeout.Seconds;

        public void Initializer#()
        {
            using var client = new System.Net.Http.HttpClient { BaseAddress = new Uri("http://localhost") };
        }

        public async Task<string> Request#(string url)
        {
            using var request = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Get, url);
            using var client = new System.Net.Http.HttpClient();
            using var response = await client.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }
        """,
        """
        private static class TZConvert#
        {
            public static TimeZoneInfo GetTimeZoneInfo(string id) => TimeZoneInfo.Utc;

            public static string IanaToWindows(string id) => id;

            public static string WindowsToIana(string id) => id;

            public static bool TryIanaToWindows(string iana, out string windows)
            {
                windows = iana;
                return true;
            }
        }

        public TimeZoneInfo Convert#(string id) => TZConvert#.GetTimeZoneInfo(id);

        public string ToWindows#(string id) => TZConvert#.IanaToWindows(id);

        public bool TryWindows#(string id) => TZConvert#.TryIanaToWindows(id, out _);

        public TimeZoneInfo BuiltIn#(string id) => TimeZoneInfo.FindSystemTimeZoneById(id);

        public bool TryBuiltIn#(string id) => TimeZoneInfo.TryConvertIanaIdToWindowsId(id, out _);
        """,
    ];

    /// <summary>Statements aimed at PSH1401 to PSH1419.</summary>
    private static readonly string[] Statements =
    [
        "a += new Random().Next(1);",
        """
        var random# = new Random();
        a += random#.Next(2);
        """,
        """
        var epoch# = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        a += epoch#.Year;
        """,
        """
        var assembly# = System.Reflection.Assembly.GetExecutingAssembly();
        a += assembly#.GetName().Name?.Length ?? 0;
        """,
        """
        IList<int> list# = new List<int>();
        list#.Add(a);
        a = list#.Count;
        """,
        """
        ICollection<string> set# = new HashSet<string>();
        set#.Add(s);
        a += set#.Count;
        """,
        """
        var limit# = 5;
        a += limit#;
        """,
        """
        int mutable# = 2;
        mutable#++;
        a += mutable#;
        """,
        """
        using var client# = new System.Net.Http.HttpClient();
        a += (int)client#.Timeout.TotalSeconds;
        """,
        """
        var options# = new System.Text.Json.JsonSerializerOptions();
        a += options#.MaxDepth;
        """,
        """
        if (a < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(a));
        }
        """,
        """
        if (xs is null)
        {
            throw new ArgumentNullException(nameof(xs));
        }
        """,
        """
        if (string.IsNullOrEmpty(s))
        {
            throw new ArgumentException("empty", nameof(s));
        }
        """,
        """
        var timeZone# = TimeZoneInfo.FindSystemTimeZoneById("UTC");
        a += timeZone#.BaseUtcOffset.Hours;
        """,
    ];

    /// <summary>Whole top-level declarations, so a type is derived from or constrained to across a type boundary.</summary>
    private static readonly string[] TopLevelTypes =
    [
        """
        public class Top#Attribute : Attribute { }
        public class TopDerived#Attribute : Top#Attribute { }
        public class TopFree#Attribute : Attribute { }
        """,
        """
        public class Bound#Attribute : Attribute { }
        public class Unbound#Attribute : Attribute { }
        public static class Use#
        {
            public static void Take<T>(T value) where T : Bound#Attribute { }
        }
        """,
        """
        public static partial class TopParts#
        {
            private static readonly int Fixed# = 5;
            private static readonly int Written# = 6;
        }

        public static partial class TopParts#
        {
            static TopParts#() { Written# = 7; }
        }
        """,
        """
        public class Root# { }
        public class Leaf# : Root# { }
        public class Free# { }
        public class Holder#<T> where T : Root# { }
        """,
        """
        public class GenericBase#<T> { }
        public class Closed# : GenericBase#<int> { }
        public class Constrained#<T> where T : GenericBase#<int> { }
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements, TopLevelTypes), Set, cancellationToken);
}
