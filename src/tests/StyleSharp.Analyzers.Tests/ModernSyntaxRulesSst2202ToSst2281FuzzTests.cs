// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the modern syntax analyzers SST2202 to SST2281 and their code fixes with generated programs.</summary>
public class ModernSyntaxRulesSst2202ToSst2281FuzzTests
{
    /// <summary>The modern syntax analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(EnumSwitchCoverageAnalyzer),
            typeof(ExpressionBodyAnalyzer),
            typeof(ModernSyntaxFlowAnalyzer),
            typeof(ModernSyntaxPreferenceAnalyzer),
            typeof(ModernSyntaxReadabilityAnalyzer),
            typeof(ModernSyntaxStyleAnalyzer),
            typeof(ModernSyntaxValueAnalyzer),
            typeof(NullableSyntaxCleanupAnalyzer),
            typeof(Sst2234NullableShorthandAnalyzer),
            typeof(Sst2239MethodGroupAnalyzer),
            typeof(Sst2240ConditionalDelegateInvocationAnalyzer),
            typeof(Sst2241PrimaryConstructorStorageAnalyzer),
            typeof(Sst2242EnumSwitchStatementMappingAnalyzer),
            typeof(Sst2243UseRawStringLiteralAnalyzer),
            typeof(Sst2247MemberCopyDeconstructionAnalyzer),
            typeof(Sst2248UseComparisonPatternAnalyzer),
            typeof(Sst2249UseInterpolatedStringAnalyzer),
            typeof(Sst2252NestedSwitchAnalyzer),
            typeof(Sst2254ExplicitObjectCreationTypeAnalyzer),
            typeof(Sst2255UseIsNullOrEmptyAnalyzer),
            typeof(Sst2256UseInstanceExtensionInvocationAnalyzer),
            typeof(Sst2257SimplifyLambdaBodyAnalyzer),
            typeof(Sst2258RemoveRedundantDelegateCreationAnalyzer),
        ],
        [
            typeof(EnumSwitchCoverageCodeFixProvider),
            typeof(ExpressionBodyCodeFixProvider),
            typeof(ModernSyntaxFlowCodeFixProvider),
            typeof(ModernSyntaxPreferenceCodeFixProvider),
            typeof(ModernSyntaxReadabilityCodeFixProvider),
            typeof(ModernSyntaxStyleCodeFixProvider),
            typeof(ModernSyntaxValueCodeFixProvider),
            typeof(NullableSyntaxCleanupCodeFixProvider),
            typeof(Sst2234NullableShorthandCodeFixProvider),
            typeof(Sst2239MethodGroupCodeFixProvider),
            typeof(Sst2241PrimaryConstructorStorageCodeFixProvider),
            typeof(Sst2243UseRawStringLiteralCodeFixProvider),
            typeof(Sst2247MemberCopyDeconstructionCodeFixProvider),
            typeof(Sst2248UseComparisonPatternCodeFixProvider),
            typeof(Sst2249UseInterpolatedStringCodeFixProvider),
            typeof(Sst2254ExplicitObjectCreationTypeCodeFixProvider),
            typeof(Sst2255UseIsNullOrEmptyCodeFixProvider),
            typeof(Sst2256UseInstanceExtensionInvocationCodeFixProvider),
            typeof(Sst2257SimplifyLambdaBodyCodeFixProvider),
            typeof(Sst2258RemoveRedundantDelegateCreationCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2202 to SST2281.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        private List<int> _list# = new List<int>();
        public Dictionary<string, List<int>> Map# { get; } = new Dictionary<string, List<int>>();
        public StringBuilder Make#() => new StringBuilder();
        public List<int> Take#(List<int> input) => input;
        public List<int> Pass#() => Take#(new List<int>());
        public List<int> Cond#(bool flag) => flag ? new List<int>() : new List<int>(1);
        public List<int> Coalesce#(List<int>? input) => input ?? new List<int>();
        public List<int> Init#() => new List<int> { 1, 2 };
        public object Obj#() { object o = new object(); return o; }
        public int Number#() { int i = new int(); return i; }
        public KeyValuePair<int, int> Pair#() { KeyValuePair<int, int> kv = new KeyValuePair<int, int>(1, 2); return kv; }
        public (int, string) Tuple#() { (int, string) t = new ValueTuple<int, string>(1, "x"); return t; }
        public int? Nullable#() { int? n = new int?(1); return n; }
        public IDisposable Other#() { IDisposable d = new MemoryStream(); return d; }
        public Action Del#() { Action act = new Action(() => { }); return act; }
        public string Str#() { string text = new string('a', 2); return text; }
        """,
        """
        private List<int> _target# = new();
        public List<int> Items# { get; } = new();
        public List<int> Make#() => new();
        public void Take#(List<int> v) { }
        public void Pass#() { Take#(new()); }
        public List<int> Cond#(bool f) => f ? new() : new(1);
        public (int, List<int>) Tup#() => (1, new());
        public List<int>[] Arr#() => new List<int>[] { new(), new() };
        public StringWriter Writer#() { using StringWriter w = new(); return w; }
        public object Obj#() { object o = new(); return o; }
        public IList<int> Iface#() => new List<int>();
        public List<int> Init#() { List<int> l = new() { 1, 2 }; return l; }
        public Dictionary<string, int> Cmp#() => new(StringComparer.Ordinal);
        public int Const#() { int i = new(); return i; }
        public Action Del#() { Action act = new(() => { }); return act; }
        """,
        """
        private int _f#;
        private int _g#;
        private int _h#;

        public int Block#() { return 1; }
        public void BlockVoid#() { Console.WriteLine(1); }
        public void Assign#(int v) { _f# = v; }
        public int Prop# { get { return _f#; } }
        public %(string text#) { _g# = text#.Length; }
        public static % operator +(% l, % r) { return l; }
        public int this[string key#] { get { return key#.Length; } }
        public void Local#() { int Inner#() { return 1; } _ = Inner#(); }
        public async Task<int> AsyncBlock#() { return await Task.FromResult(1); }
        public async Task AsyncVoid#() { await Task.Yield(); }
        public int Multi#() { var x = 1; return x; }
        public int Throws#() { throw new NotSupportedException(); }
        public void Throws2#() { throw new NotSupportedException(); }
        public IEnumerable<int> Iter#() { yield return 1; }
        public int WithComments#()
        {
            // leading
            return 1; // trailing
        }

        public int GetSet# { get { return _f#; } set { _f# = value; } }
        public event EventHandler? Ev# { add { } remove { } }
        public int Nested#() { { return 1; } }
        public ref int RefReturn#() { return ref _h#; }
        public ref readonly int RefReadonly#() { return ref _h#; }
        public int Lambda#() { return new Func<int>(() => { return 1; })(); }
        public (int, string) Tup#() { return (1, "x"); }
        public T Gen#<T>(T value) where T : class { return value; }
        public int Cast#(object o) { return (int)o; }
        public string Cond#(bool b) { return b ? "x" : "y"; }
        public static implicit operator int(% value) { return 1; }
        """,
        """
        private int _e#;

        public int Expr# => 1;
        public void Expr2#() => Console.WriteLine(1);
        public %(char c#) => _e# = c#;
        public static % operator -(% l, % r) => l;
        public static explicit operator long(% v) => 1;
        public int this[char c#] => c#;
        public int Both# { get => 1; set => _e# = value; }
        public async Task<int> AsyncExpr#() => await Task.FromResult(1);
        public void Local#() { int Inner#() => 1; _ = Inner#(); }
        """,
        """
        private int _p#;

        public int P# { get { return _p#; } set { _p# = value; } }
        public int Init# { get { return _p#; } init { _p# = value; } }
        public int this[byte index#] { get { return _p# + index#; } set { _p# = index#; } }
        public int Multi# { get { var x = _p#; return x; } set { _p# = value; _p#++; } }
        public int Mixed# { get => _p#; set { _p# = value; } }
        public int SetCall# { set { Console.WriteLine(value); } }
        public int Auto# { get; set; }
        public int Throws# { get { throw new NotSupportedException(); } }
        public int ThrowSet# { get => 1; set { throw new NotSupportedException(); } }
        private EventHandler? _e#;
        public event EventHandler? E# { add { _e# += value; } remove { _e# -= value; } }
        """,
        """
        public Func<int, int, int> Add# = (int l, int r) => l + r;
        public int Run#() { Func<int, int> f = (int x) => x; return f(1); }
        public IEnumerable<int> Select#(int[] xs) => xs.Select((int x) => x + 1);
        public IEnumerable<int> Indexed#(int[] xs) => xs.Select((int x, int i) => x + i);
        public Delegate Typed#() => (int x) => x;
        public object Cast#() => (Func<int, int>)((int x) => x);
        public Comparison<string> Compare#() => (string l, string r) => string.Compare(l, r, StringComparison.Ordinal);
        public Func<int, int> Discard#() => (int _) => 1;
        public void Take#(Func<int, int> f) { }
        public void Take#(Func<string, int> f) { }
        public void CallTake#() { Take#((int x) => x); }
        public T Apply#<T>(Func<T, T> f, T v) => f(v);
        public int CallApply#() => Apply#((int x) => x + 1, 1);
        public Action<string> Write# = (string t) => Console.WriteLine(t);
        """,
        """
        public Nullable<int> A#() { Nullable<int> n = 1; return n; }
        public System.Nullable<DateTime> B#() => null;
        public List<Nullable<int>> C#() => new List<Nullable<int>>();
        public Nullable<int>[] D#() => new Nullable<int>[1];
        public Type E#() => typeof(Nullable<>);
        public int? F#() => new Nullable<int>(5);
        public Nullable<int> G#(object o) => (Nullable<int>)(int)o;
        public Nullable<int> H#() => default(Nullable<int>);
        public Type I#() => typeof(Nullable<int>);
        public T? J#<T>(T value) where T : struct => new Nullable<T>(value);
        public Nullable<T> K#<T>(T value) where T : struct { Nullable<T> r = value; return r; }
        public Nullable<int> L#(Nullable<int> input) => input;
        public bool M#(object o) => o is Nullable<int>;
        public Func<Nullable<int>> N#() => () => 1;
        """,
        """
        public int Square#(int v) => v * v;
        public IEnumerable<int> Squares#(int[] xs) => xs.Select(x => Square#(x));
        public Func<int, int> Alias#() => x => Square#(x);
        public Func<int, long> Widen#() => x => Square#(x);
        public void Opt#(int v, int extra = 0) { }
        public Action<int> UseOpt#() => v => Opt#(v);
        public void Params#(params int[] vs) { }
        public Action<int> UseParams#() => v => Params#(v);
        public void Over#(int v) { }
        public void Over#(string t) { }
        public Action<int> UseOver#() => v => Over#(v);
        public void Work#() { }
        public Task Run#() => Task.Run(() => Work#());
        public Thread Make#() => new Thread(() => Work#());
        public IEnumerable<string> Text#(IEnumerable<int> xs) => xs.Select(x => Convert.ToString(x)!);
        public IEnumerable<int> Parse#(IEnumerable<string> xs) => xs.Select(x => int.Parse(x));
        public int Len#(object o) => o.GetHashCode();
        public Func<string, int> Contra#() => t => Len#(t);
        public T Echo#<T>(T value) => value;
        public IEnumerable<int> Echoes#(int[] xs) => xs.Select(x => Echo#(x));
        public void Log#(string t) { }
        public void Each#(List<string> l) { l.ForEach(t => Log#(t)); }
        public Func<int, int> Stat#() => static x => Math.Abs(x);
        public Action<string> Console#() => t => System.Console.WriteLine(t);
        """,
        """
        public event EventHandler? Raised#;
        public Action? Callback#;
        public Func<int, int>? Mapper#;

        public void Fire#() { if (Raised# != null) { Raised#(this, EventArgs.Empty); } }
        public void Invoke#() { if (Raised# != null) Raised#.Invoke(this, EventArgs.Empty); }
        public void Yoda#() { if (null != Callback#) { Callback#(); } }
        public void Pattern#() { if (Callback# is not null) { Callback#(); } }
        public void Result#() { if (Mapper# != null) { Mapper#(1); } }
        public void Else#() { if (Callback# != null) { Callback#(); } else { Console.WriteLine(1); } }
        public void More#() { if (Callback# != null) { Callback#(); Console.WriteLine(1); } }
        public void Copy#() { var handler = Raised#; if (handler != null) { handler(this, EventArgs.Empty); } }
        public void Invoke2#() { if (Callback# != null) { Callback#.Invoke(); } }
        public void Other#() { if (Callback# != null) { Mapper#?.Invoke(1); } }
        """,
        """
        private class Store#
        {
            private readonly int _a;
            private readonly string _b;

            public Store#(int a, string b) { _a = a; _b = b; }

            public int Sum() => _a + _b.Length;
        }

        private sealed class StoreProps#
        {
            public int A { get; }
            public string B { get; set; }

            public StoreProps#(int a, string b) { A = a; B = b; }
        }

        private sealed class Mixed#
        {
            private readonly int _a;

            public Mixed#(int a, int b) { _a = a; if (b > 0) { _a++; } }
        }

        private sealed class WithThis#
        {
            private readonly int _a;

            public WithThis#(int a) { this._a = a; }
        }

        private sealed class Twice#
        {
            private readonly int _a;

            public Twice#(int a) { _a = a; }

            public Twice#() : this(1) { }
        }

        private sealed class Chain# : Store#
        {
            private readonly int _extra;

            public Chain#(int a, string b, int extra) : base(a, b) { _extra = extra; }
        }

        private struct StructStore#
        {
            private int _x;

            public StructStore#(int x) { _x = x; }

            public int X => _x;
        }

        private sealed class Mutable#
        {
            private int _count;

            public Mutable#(int count) { _count = count; }

            public void Inc() { _count++; }
        }

        private sealed class GenericStore#<T>
        {
            private readonly T _v;

            public GenericStore#(T v) { _v = v; }
        }

        private sealed class ThisStore#
        {
            private int value;

            public ThisStore#(int value) { this.value = value; }

            public int Get() => value;
        }

        private sealed class Documented#
        {
            private readonly int _a;

            /// <summary>Creates it.</summary>
            /// <param name="a">The value.</param>
            public Documented#(int a) { _a = a; }

            public int A => _a;
        }
        """,
        """
        public enum Color# { Red, Green, Blue }

        [Flags]
        public enum Flag# { None = 0, A = 1, B = 2 }

        public string Name#(Color# c) { switch (c) { case Color#.Red: return "r"; case Color#.Green: return "g"; } return ""; }
        public string Full#(Color# c) { switch (c) { case Color#.Red: return "r"; case Color#.Green: return "g"; case Color#.Blue: return "b"; } return ""; }
        public string WithDefault#(Color# c) { switch (c) { case Color#.Red: return "r"; default: return "d"; } }
        public string Expr#(Color# c) => c switch { Color#.Red => "r", Color#.Green => "g" };
        public string Full2#(Color# c) => c switch { Color#.Red => "r", Color#.Green => "g", Color#.Blue => "b" };
        public string Discard#(Color# c) => c switch { Color#.Red => "r", _ => "o" };
        public string Nullable#(Color#? c) => c switch { Color#.Red => "r", null => "n" };
        public string Flags#(Flag# f) { switch (f) { case Flag#.A: return "a"; } return ""; }
        public string Combined#(Color# c) { switch (c) { case Color#.Red: case Color#.Green: return "a"; } return ""; }
        public string Pattern#(Color# c) => c switch { Color#.Red or Color#.Green => "a", Color#.Blue => "b" };
        public string Cast#(Color# c) { switch (c) { case (Color#)0: return "x"; } return ""; }
        public int Assign#(Color# c) { var r = 0; switch (c) { case Color#.Red: r = 1; break; case Color#.Blue: r = 2; break; } return r; }
        public string Day#(DayOfWeek day) { switch (day) { case DayOfWeek.Monday: return "m"; case DayOfWeek.Tuesday: return "t"; } return "x"; }
        public int DayAssign#(DayOfWeek day) { var r = 0; switch (day) { case DayOfWeek.Sunday: r = 1; break; case DayOfWeek.Saturday: r = 2; break; } return r; }
        """,
        """"
        public string Quoted# => @"say ""hi""";
        public string Multi# => @"line one
        line two";
        public string Path# => @"C:\temp\file";
        public string Interp# => $@"value ""{1}""";
        public string Braces# => $@"{{ ""x"" }}";
        public string Empty# => @"";
        public string Plain# => @"just text";
        public string Trailing# => @"ends with quote""";
        public string Regular# => "regular ";
        """",
        """
        public sealed record Person#(string Name, int Age);

        public readonly struct Pt#
        {
            public int X { get; }
            public int Y { get; }

            public Pt#(int x, int y) { X = x; Y = y; }

            public void Deconstruct(out int x, out int y) { x = X; y = Y; }
        }

        public int Use#(Person# p) { var name = p.Name; var age = p.Age; return name.Length + age; }
        public int Sum#(Pt# p) { var x = p.X; var y = p.Y; return x + y; }
        public int Reversed#(Pt# p) { var second = p.Y; var first = p.X; return second - first; }
        public int Typed#(Pt# p) { int x = p.X; int y = p.Y; return x * y; }
        public long Mixed#(Pt# p) { long x = p.X; var y = p.Y; return x + y; }
        public int Modified#(Pt# p) { var x = p.X; var y = p.Y; x++; return x + y; }
        public int Single#(Pt# p) { var x = p.X; return x; }
        public int Tuple#((int, string) t) { var one = t.Item1; var two = t.Item2; return one + two.Length; }
        public int Pair#(KeyValuePair<string, int> kv) { var key = kv.Key; var value = kv.Value; return key.Length + value; }
        """,
        """
        private int _n#;
        private int Next#() => _n#++;

        public bool Between#(int v) => v > 1 && v < 10;
        public bool Either#(int v) => v == 1 || v == 2 || v == 3;
        public bool Range#(string t) => t.Length > 1 && t.Length < 5;
        public bool Effects#() => Next#() > 1 && Next#() < 5;
        public bool Reversed#(int v) => 1 < v && v < 5;
        public bool Nullable#(int? v) => v > 1 && v < 5;
        public bool Char#(char c) => c == 'a' || c == 'b';
        public bool Enum#(DayOfWeek d) => d == DayOfWeek.Monday || d == DayOfWeek.Friday;
        public bool Not#(int v) => v != 1 && v != 2;
        public bool Outside#(int v) => v < 0 || v > 10;
        public bool Mixed#(int v) => v > 1 && v < 5 || v == 9;
        public bool Text#(string t) => t == "x" || t == "y";
        public bool Double#(double d) => d > 1.0 && d < 2.0;
        """,
        """
        private const string K# = "a" + "b";
        public const string Greeting# = "hi " + K#;

        [Obsolete("x" + "y")]
        public int Old#() => 1;

        private int _n#;
        private int Next#() => _n#++;

        public string Ternary#(int v) => string.Format("{0}", v > 1 ? "x" : "y");
        public string Concat#(int v) => "x" + (v > 1 ? "y" : "z");
        public string Join#(int v, string t) => "x" + v + t + "z";
        public string Num#(int v) => v + 1 + "x";
        public string Add#(int v) => "x" + v + 1;
        public string Fmt#(double d) => string.Format("{0:N2}|{0,8}", d);
        public string Brace#(int v) => string.Format("{{{0}}}", v);
        public string Concat2#(string t) => string.Concat("a", t, "b");
        public string Quote#(string t) => "q\"" + t + "\"";
        public string Verbatim#(string t) => @"c:\" + t;
        public string Newline#(string t) => t + "\n" + t;
        public string Same#(int v) => string.Format("{0}{0}", v);
        public string Side#() => string.Format("{0}{0}", Next#());
        public string Nul#(string? t) => "x" + t;
        public string Fallback#(string? t) => "x" + (t ?? "none");
        public string Call#(string t) => "x" + t.Replace("a", "b");
        public string Char#(char c) => "x" + c;
        public string Quoted#(int v) => string.Format("a{0}\"b\"", v);
        public string Provider#(IFormatProvider p, int v) => string.Format(p, "{0}", v);
        public string Nested#(int v) => string.Format("{0}", $"{v}");
        """,
        """
        public string? Name#;

        public bool Empty#() => Name# == null || Name#.Length == 0;
        public bool This#() => this.Name# == null || this.Name#.Length == 0;
        public bool Call#() => Get#() == null || Get#().Length == 0;
        public string Get#() => "x";
        public bool Str#() => Name# == null || Name# == "";
        public bool Eq#() => Name# == null || Name# == string.Empty;
        public bool Not#() => Name# != null && Name# != "";
        public bool Len#() => Name# != null && Name#.Length != 0;
        public bool Is#() => Name# is null || Name#.Length == 0;
        public bool Reversed#() => null == Name# || 0 == Name#.Length;
        public bool Extra#(int v) => Name# == null || Name#.Length == 0 || v > 1;
        public int Ternary#() => Name# != null && Name#.Length != 0 ? 1 : 0;
        public bool Negated#() => !(Name# == null || Name#.Length == 0);
        public bool Plain#(string t) => string.IsNullOrEmpty(t);
        """,
        """
        public Func<int, int> A#() => x => { return x + 1; };
        public IEnumerable<int> B#(int[] xs) => xs.Select(x => { return x * 2; });
        public Func<int> C#(int v) => () => { return v; };
        public Func<int, int> D#() => (int x) => { return x; };
        public Func<Task<int>> E#() => async () => { return 1; };
        public Func<int, Func<int, int>> F#() => x => { return y => { return x + y; }; };
        public Func<(int, int)> G#() => () => { return (1, 2); };
        public Func<int, int> H#() => x => { return x > 1 ? 1 : 2; };
        public Func<int, int> I#() => static x => { return x; };
        public Func<int, int> J#() => x =>
        {
            // comment
            return x; // trailing
        };
        public Func<string?> K#() => () => { return default; };
        public Func<int, int> L#() => x => { return checked(x + 1); };
        public Action M#() => () => { Console.WriteLine(1); };
        public Func<int> N#() => () => { throw new NotSupportedException(); };
        """,
        """
        public event EventHandler? Raised#;
        public int Num#() => 1;
        public void Work#() { }
        private void OnRaised#(object? sender, EventArgs e) { }
        public int Square#(int v) => v;
        public async Task AsyncWork#() { await Task.Yield(); }
        public void Take#(Action a) { }
        public void Over#(Action a) { }
        public void Over#(Func<int> f) { }

        public void Wire#() { Raised# += new EventHandler(OnRaised#); Raised# -= new EventHandler(OnRaised#); }
        public Action Make#() => new Action(Work#);
        public Func<int, int> Sq#() => new Func<int, int>(Square#);
        public object Obj#() => new Action(Work#);
        public string Text#() => new Action(Work#).ToString()!;
        public Delegate Del#() => new Action(Work#);
        public Task Run#() => Task.Run(new Action(Work#));
        public Thread Th#() => new Thread(new ThreadStart(Work#));
        public Action Lam#() => new Action(() => { });
        public Action Anon#() => new Action(delegate { });
        public Func<int, int> Id#() => new Func<int, int>(x => x);
        public void Pass#() { Take#(new Action(Work#)); }
        public void Pass2#() { Over#(new Func<int>(Num#)); Over#(new Action(Work#)); }
        public EventHandler Ev#() { EventHandler h = new EventHandler(OnRaised#); return h; }
        public Func<Task> Fa#() => new Func<Task>(AsyncWork#);
        """,
        """
        private sealed class Hashed#
        {
            public int Id;
            public int Age;
            public string? Name;

            public override bool Equals(object? obj) => ReferenceEquals(this, obj);

            public override int GetHashCode() => (Id.GetHashCode() * 397) ^ Age.GetHashCode();
        }

        private sealed class Hashed2#
        {
            public int A;
            public int B;
            public int C;

            public override bool Equals(object? o) => false;

            public override int GetHashCode()
            {
                unchecked
                {
                    var hash = 17;
                    hash = hash * 31 + A.GetHashCode();
                    hash = hash * 31 + B.GetHashCode();
                    hash = hash * 31 + C.GetHashCode();
                    return hash;
                }
            }
        }

        private sealed class Hashed3#
        {
            public int A;
            public string? S;

            public override bool Equals(object? o) => false;

            public override int GetHashCode()
            {
                unchecked
                {
                    return (A.GetHashCode() * 397) ^ (S != null ? S.GetHashCode() : 0);
                }
            }
        }

        private sealed class Hashed4#
        {
            public int A;
            public int B;

            public override bool Equals(object? o) => false;

            public override int GetHashCode() => A.GetHashCode() * 31 + B.GetHashCode();
        }

        private sealed class Hashed5#
        {
            public int A;
            public int B;

            public override bool Equals(object? o) => false;

            public override int GetHashCode() => unchecked((A.GetHashCode() * 397) ^ B.GetHashCode());
        }
        """,
        """
        public int Age# { get; set; }

        public (string name, int Age#) Describe#(string name) => (name: name, Age#: this.Age#);
        public (string name, int Other) Mixed#(string name) => (name: name, Other: Age#);
        public (string name, int Age#) Plain#(string name) => (name, Age#);
        public (int, int) Partial#(int v) => (Item1: v, Item2: v);
        """,
        """
        public ReadOnlySpan<byte> Header#() => Encoding.UTF8.GetBytes("GET");
        public byte[] Copy#() => Encoding.UTF8.GetBytes("POST");
        public static ReadOnlySpan<byte> Prop# => Encoding.UTF8.GetBytes("x");
        public byte[] Empty#() => Encoding.UTF8.GetBytes("");
        public byte[] Ascii#() => Encoding.ASCII.GetBytes("x");
        public byte[] Dynamic#(string t) => Encoding.UTF8.GetBytes(t);
        public byte[] Concat#(int v) => Encoding.UTF8.GetBytes("x" + v);
        public byte[] Unicode#() => Encoding.UTF8.GetBytes("caf\u00e9");
        public byte[] Surrogate#() => Encoding.UTF8.GetBytes("\ud800");
        public byte[] Escapes#() => Encoding.UTF8.GetBytes("a\r\n\t\"b");
        public byte[] Verbatim#() => Encoding.UTF8.GetBytes(@"a\b");
        public IReadOnlyList<byte> List#() => Encoding.UTF8.GetBytes("x");
        public int Count#() => Encoding.UTF8.GetByteCount("abc");
        private const string Const# = "abc";
        public byte[] FromConst#() => Encoding.UTF8.GetBytes(Const#);
        """,
        """
        public bool IsInteger#(object value) => value is int _;
        public int Switch#(object o) => o switch { int _ => 1, string _ => 2, _ => 0 };
        public bool Both#(object o) => o is int _ || o is string _;
        public int Case#(object o) { switch (o) { case int _: return 1; case string _: return 2; default: return 0; } }
        public bool VarDiscard#(object o) => o is var _;
        public bool Kept#(object o) => o is int number && number > 1;
        public bool Generic#(object o) => o is List<int> _;
        public bool Ns#(object o) => o is System.Text.StringBuilder _;
        """,
        """
        public bool Obj#(string? t) => t is object;
        public bool NotObj#(string? t) => !(t is object);
        public bool IsNot#(string? t) => t is not object;
        public bool Both#(string? t, int[]? u) => t is object && u is object;
        public int Cond#(string? t) => t is object ? 1 : 2;
        """,
        """
        public int Out#(string t) { int parsed; if (int.TryParse(t, out parsed)) { return parsed; } return 0; }
        public int OutAfter#(string t) { int parsed; if (!int.TryParse(t, out parsed)) { return 0; } return parsed; }
        public int OutStatement#(string t) { int parsed; int.TryParse(t, out parsed); return parsed; }
        public int OutDictionary#(Dictionary<string, int> d, string k) { int value; if (d.TryGetValue(k, out value)) { return value; } return 0; }
        public string ReqA#(string? value) { if (value == null) { throw new ArgumentNullException(nameof(value)); } return value; }
        public string ReqB#(string? value) { if (value is null) throw new ArgumentNullException(nameof(value)); return value; }
        public string ReqC#(string? value) { if (null == value) { throw new ArgumentNullException(nameof(value)); } return value; }
        public string ReqD#(string? value) { if (value == null) { throw new ArgumentNullException(nameof(value), "msg"); } return value; }
        public int ReqE#(int? value) { if (value == null) { throw new InvalidOperationException(); } return value.Value; }
        public string ReqF#(string? value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            // comment
            return value;
        }

        public string ReqG#(string? value) { if (value == null) { Console.WriteLine(1); throw new ArgumentNullException(nameof(value)); } return value; }
        public string ReqH#(string? value) { if (value != null) { return value; } throw new ArgumentNullException(nameof(value)); }
        private string _s# = "";
        public void ReqI#(string? value) { if (value == null) { throw new ArgumentNullException(nameof(value)); } _s# = value; }
        """,
        """
        private string? _lazy#;
        private List<int>? _items#;

        public string Lazy#() { if (_lazy# == null) { _lazy# = "x"; } return _lazy#; }
        public List<int> Items#() { if (_items# == null) { _items# = new List<int>(); } return _items#; }
        public string? Prop# { get; set; }
        public string Coalesce#() { if (Prop# == null) { Prop# = "y"; } return Prop#; }
        public string Pattern#() { if (_lazy# is null) _lazy# = "z"; return _lazy#; }
        public string Yoda#() { if (null == _lazy#) { _lazy# = "w"; } return _lazy#; }
        public string Else#() { if (_lazy# == null) { _lazy# = "v"; } else { Console.WriteLine(1); } return _lazy#; }
        public string Expr#() => _lazy# ?? (_lazy# = "u");
        public string Indexed#(string?[] arr) { if (arr[0] == null) { arr[0] = "x"; } return arr[0]!; }
        public string Dict#(Dictionary<string, string?> d) { if (d["k"] == null) { d["k"] = "v"; } return d["k"]!; }
        """,
        """
        public class Animal# { }
        public class Dog# : Animal# { }
        public class Box# { public static implicit operator Animal#(Box# b) => new Dog#(); }

        public Dog# Unbox#(Box# b) => (Dog#)b;
        public Dog# Unbox2#(Box# b) { return (Dog#)b; }
        public Dog# Visible#(Box# b) => (Dog#)(Animal#)b;
        public Animal# Up#(Box# b) => (Animal#)b;
        """,
        """
        public string Digits#(int a) => $"v: {a.ToString()}";
        public string Hex#(int a) => $"{a.ToString("X")}";
        public string Same#(string s) => $"{s.ToString()}";
        public string Align#(int a) => $"{a.ToString("D2"),5}";
        public string Pad#(string s) => $"{s.PadLeft(5)}";
        public string PadRight#(string s) => $"{s.PadRight(5)}";
        public string PadVariable#(string s, int w) => $"{s.PadLeft(w)}";
        public string Provider#(int a) => $"{a.ToString("x", System.Globalization.CultureInfo.InvariantCulture)}";
        public string Cond#(int a) => $"{(a > 1 ? "x" : "y").ToString()}";
        public string Quote#(int a) => $"{a.ToString("0\"0")}";
        public string Brace#(int a) => $"{a.ToString("0{0")}";
        public string Chain#(string s) => $"{s.ToString().PadLeft(5)}";
        public string Existing#(int a) => $"{a.ToString():X}";
        """,
        """
        public bool NullableEquals#(Nullable<int> a, Nullable<int> b) => System.Nullable<int>.Equals(a, b);
        public bool NullableReference#(Nullable<int> a) => Nullable<int>.ReferenceEquals(a, null);
        public Type? Underlying#() => Nullable.GetUnderlyingType(typeof(Nullable<int>));
        public int? Made#() => new int?(5);
        public T? Wrapped#<T>(T value) where T : struct => new System.Nullable<T>(value);
        public Nullable<DateTime> Moment#() => new Nullable<DateTime>(DateTime.UnixEpoch);
        public List<int> Listed#() { List<int> items = new List<int>(2); return items; }
        public StringBuilder Built#() => new StringBuilder("x");
        """,
        """
        public int Positions#() { var p = new { Item1 = 1, Item2 = 2 }; return p.Item1 + p.Item2; }
        public int Swapped#() { var p = new { Item2 = 1, Item1 = 2 }; return p.Item1; }
        public int Skipped#() { var p = new { Item3 = 1, Item1 = 2 }; return p.Item3; }
        public int RestName#() { var p = new { Rest = 1, Other = 2 }; return p.Rest + p.Other; }
        public string ObjectName#() { var p = new { ToString = 1, A = 2 }; return p.A.ToString(); }
        public int Members#() { var p = new { Equals = 1, GetHashCode = 2 }; return p.Equals + p.GetHashCode; }
        public int Plain#() { var p = new { First = 1, Second = 2 }; return p.First + p.Second; }
        """,
        """
        public int NaturalVar#() { var identity = (int value) => value; return identity(1); }
        public object NaturalObject#() => (int value) => value;
        public int Targeted#() { Func<int, int> identity = (int value) => value; return identity(1); }
        public System.Linq.Expressions.Expression<Func<int, int>> Tree#() => (int value) => value;
        public int DiscardParameter#() { var ignore = (int _) => 1; return ignore(0); }
        public int Inferred#() { var sum = (int left, int right) => left + right; return sum(1, 2); }
        """,
        """
        public enum Level# { Low, Mid, High }

        public string Parenthesized#(Level# l) => l switch { (Level#.Low) => "l", (Level#.Mid) or (Level#.High) => "h" };
        public string OrLabel#(Level# l) { switch (l) { case Level#.Low or Level#.Mid: return "a"; } return ""; }
        public string CastFirst#(Level# l) { switch (l) { case (Level#)0: return "x"; case Level#.Mid: return "m"; } return ""; }
        public string Partial#(Level# l) => l switch { Level#.Low or Level#.Mid => "a" };
        public string CastPair#(Level# l) { switch (l) { case (Level#)1: case (Level#)2: return "x"; } return ""; }
        public string Optional#(Level#? l) => l switch { Level#.Low => "l", null => "n" };
        public string Grouped#(Level# l) { switch (l) { case (Level#)(0): return "z"; } return ""; }
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, [], []), Set, cancellationToken);
}
