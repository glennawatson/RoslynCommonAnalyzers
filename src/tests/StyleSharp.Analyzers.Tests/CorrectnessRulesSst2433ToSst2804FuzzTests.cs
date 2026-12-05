// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the Correctness analyzers SST2433 to SST2804 and their code fixes with generated programs.</summary>
public class CorrectnessRulesSst2433ToSst2804FuzzTests
{
    /// <summary>The analyzers and code fixes of SST2433 to SST2804.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst2433CallerInfoParameterOrderAnalyzer),
            typeof(Sst2434ArrayCovarianceAnalyzer),
            typeof(Sst2435ValueEqualityFastPathAnalyzer),
            typeof(Sst2436NullEventRaiseAnalyzer),
            typeof(Sst2437RecursiveGenericInheritanceAnalyzer),
            typeof(Sst2444InvalidRegexPatternAnalyzer),
            typeof(Sst2445CultureSensitiveDateFormatAnalyzer),
            typeof(Sst2447DifferenceComparedToZeroAnalyzer),
            typeof(Sst2448DelegateSubtractionAnalyzer),
            typeof(Sst2449LambdaUnsubscriptionAnalyzer),
            typeof(Sst2450DebugAssertSideEffectAnalyzer),
            typeof(Sst2451UncreatableClassAnalyzer),
            typeof(Sst2452PureVoidMethodAnalyzer),
            typeof(Sst2453NullCoalesceToNullAnalyzer),
            typeof(Sst2456RedeclaredFieldLikeEventAnalyzer),
            typeof(Sst2457UncheckedSequenceSumAnalyzer),
            typeof(Sst2458NonFlagsEnumBitwiseAnalyzer),
            typeof(Sst2459OptionalByRefParameterAnalyzer),
            typeof(Sst2460DefaultValueOnParameterAnalyzer),
            typeof(Sst2461UndefinedFlagInCompositeValueAnalyzer),
            typeof(Sst2462NewMemberReducesAccessibilityAnalyzer),
            typeof(Sst2464EqualityOperatorOnMutableClassAnalyzer),
            typeof(Sst2470FusedSqlKeywordAnalyzer),
            typeof(Sst2479CapturedLoopVariableAnalyzer),
            typeof(Sst2481IdentityHashInValueHashAnalyzer),
            typeof(Sst2485NotImplementedExceptionAnalyzer),
            typeof(Sst2489TypeDecidedComparisonAnalyzer),
            typeof(Sst2491AwaitableReturnedFromTeardownAnalyzer),
            typeof(Sst2492GuardOnNullableParameterAnalyzer),
            typeof(Sst2493NullComparisonOnUnconstrainedGenericAnalyzer),
            typeof(Sst2494ConstantNullCoalesceAnalyzer),
            typeof(Sst2495RedundantFlagsOperandAnalyzer),
            typeof(Sst2496RedundantDisposeAnalyzer),
            typeof(Sst2497SelfRecursiveForwarderAnalyzer),
            typeof(Sst2499ProcessExitStatusAnalyzer),
            typeof(Sst2800ThrowFromFinallyAnalyzer),
            typeof(Sst2801DisposeTaskResultAnalyzer),
            typeof(Sst2803NewArrayIdentityComparisonAnalyzer),
            typeof(Sst2804ForwardTimeProviderToDelayAnalyzer),
        ],
        [
            typeof(Sst2436NullEventRaiseCodeFixProvider),
            typeof(Sst2445CultureSensitiveDateFormatCodeFixProvider),
            typeof(Sst2447DifferenceComparedToZeroCodeFixProvider),
            typeof(Sst2452PureVoidMethodCodeFixProvider),
            typeof(Sst2453NullCoalesceToNullCodeFixProvider),
            typeof(Sst2459OptionalByRefParameterCodeFixProvider),
            typeof(Sst2460DefaultValueOnParameterCodeFixProvider),
            typeof(Sst2470FusedSqlKeywordCodeFixProvider),
            typeof(Sst2491AwaitableReturnedFromTeardownCodeFixProvider),
            typeof(Sst2493NullComparisonOnUnconstrainedGenericCodeFixProvider),
            typeof(Sst2494ConstantNullCoalesceCodeFixProvider),
            typeof(Sst2495RedundantFlagsOperandCodeFixProvider),
            typeof(Sst2496RedundantDisposeCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2433 to SST2804.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public void Write#([System.Runtime.CompilerServices.CallerMemberName] string caller = "", string message = "") { }
        public void Trace#(string message, [System.Runtime.CompilerServices.CallerMemberName] string caller = "", [System.Runtime.CompilerServices.CallerLineNumber] int line = 0) { }
        public void Expr#(int value, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string expression = "", int tail = 0) { }
        """,
        """
        public sealed class Logger#
        {
            public Logger#([System.Runtime.CompilerServices.CallerFilePath] string file = "", int level = 0) { }
            public Logger#(int level, [System.Runtime.CompilerServices.CallerFilePath] string file = "") { }
        }
        """,
        """
        public object[] Widen#(string[] items) => items;
        public int CountAll#(string[] names)
        {
            object[] all = names;
            return all.Length;
        }
        public object[] Copy#(int[] values) => values.Cast<object>().ToArray();
        public IEnumerable<object> Seq#(string[] names) => names;
        """,
        """
        public class EqBase#
        {
            public override bool Equals(object? obj) => ReferenceEquals(this, obj);
            public override int GetHashCode() => 1;
        }
        public sealed class EqDerived# : EqBase#
        {
            public int Value;
            public override bool Equals(object? obj)
            {
                if (base.Equals(obj))
                {
                    return true;
                }

                return obj is EqDerived# other && other.Value == Value;
            }
            public override int GetHashCode() => Value;
        }
        public sealed class EqDerivedOr# : EqBase#
        {
            public int Value;
            public override bool Equals(object? obj) => base.Equals(obj) || (obj is EqDerivedOr# other && other.Value == Value);
            public override int GetHashCode() => Value;
        }
        public sealed class EqObject#
        {
            public override bool Equals(object? obj) => base.Equals(obj);
            public override int GetHashCode() => 2;
        }
        """,
        """
        public event EventHandler? Changed#;
        public event EventHandler<EventArgs>? Generic#;
        public static event EventHandler? StaticEvent#;
        public void Raise#() { Changed#?.Invoke(null, EventArgs.Empty); }
        public void RaiseArgs#() { Changed#?.Invoke(this, null!); }
        public void RaiseGeneric#() { Generic#?.Invoke(null!, EventArgs.Empty); }
        public static void RaiseStatic#() { StaticEvent#?.Invoke(null, EventArgs.Empty); }
        public void RaiseFine#() { Changed#?.Invoke(this, EventArgs.Empty); }
        public void RaisePlain#() { Changed#.Invoke(null, null!); }
        """,
        """
        public class Recursive#<T> : List<Recursive#<T>> { }
        public interface INode#<T> where T : INode#<T> { }
        public class Base#<T> { }
        public sealed class Wrapper#<T> : Base#<Wrapper#<T>> { }
        public sealed class Curious#<T> : IEquatable<Curious#<T>>
        {
            public bool Equals(Curious#<T>? other) => other is not null;
        }
        public sealed class Plain#<T> : Base#<T> { }
        public interface IBox#<T> { }
        public record RecBox#<T>(T Value) : IBox#<RecBox#<T>>;
        """,
        """
        private static readonly System.Text.RegularExpressions.Regex Bad# = new("(?<n>a)\\k<m>");
        private const string Pattern# = "[";
        public bool Check#(string value) => System.Text.RegularExpressions.Regex.IsMatch(value, Pattern#);
        public bool Look#(string value) => System.Text.RegularExpressions.Regex.IsMatch(value, "(?<=a+");
        public bool Good#(string value) => System.Text.RegularExpressions.Regex.IsMatch(value, "^[a-z]+$");
        public bool Ecma#(string value) => System.Text.RegularExpressions.Regex.IsMatch(value, "(?<n>a)", System.Text.RegularExpressions.RegexOptions.ECMAScript);
        public System.Text.RegularExpressions.Regex Timeout#() => new("a{2,1}", System.Text.RegularExpressions.RegexOptions.None, TimeSpan.FromSeconds(1));
        """,
        """
        public static readonly string[] Formats# = ["yyyy/MM/dd", "HH:mm", "yyyy'/'MM", "dd\\/MM"];
        public string Stamp#() => DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        public string StampInvariant#() => DateTime.Now.ToString("yyyy/MM", System.Globalization.CultureInfo.InvariantCulture);
        public string Offset#() => DateTimeOffset.Now.ToString("hh:mm tt");
        public string Only#() => DateOnly.FromDateTime(DateTime.Now).ToString("MM/dd");
        public string Clock#() => TimeOnly.FromDateTime(DateTime.Now).ToString("HH:mm");
        public string Interp#() => $"{DateTime.Now:HH:mm}";
        public string Composite#() => string.Format("{0:dd/MM}", DateTime.Now);
        """,
        """
        public bool Before#(int x, int y) => x - y < 0;
        public bool After#(int x, int y) => 0 >= x - y;
        public bool Wrapped#(int x, int y) => (x - y) != 0;
        public bool Long#(long x, long y) => x - y > 0L;
        public bool Unsigned#(uint x, uint y) => x - y > 0;
        public bool Unchecked#(int x, int y) => unchecked(x - y) == 0;
        public bool Plain#(int x, int y) => x > y;
        public bool Nonzero#(int x, int y) => x - y > 1;
        public bool Doubles#(double x, double y) => x - y > 0;
        """,
        """
        public event Action? Hook#;
        public void Remove#(Action first, Action second)
        {
            Action combined = first + second;
            Action? left = first;
            left -= combined;
            Hook# -= combined;
            var diff = combined - first;
            Hook# -= first;
            Hook# -= diff;
        }
        public Func<int> Funcs#(Func<int> one, Func<int> two)
        {
            var both = one + two;
            both -= one;
            return both - two;
        }
        """,
        """
        public event EventHandler? Changed#;
        public Action? Callback#;
        public Action? Prop# { get; set; }
        public void Detach#(Action? param)
        {
            Changed# -= (_, _) => { };
            Callback# -= () => { };
            Prop# -= delegate { };
            param -= () => { };
            Action? local = null;
            local -= (() => { });
            Callback# -= Detach#Target;
        }
        private void Detach#Target() { }
        """,
        """
        private int _count#;
        public void Assert#(List<int> list)
        {
            System.Diagnostics.Debug.Assert(_count#++ > 0);
            System.Diagnostics.Debug.Assert(list.Remove(1), "removed");
            System.Diagnostics.Debug.Assert((_count# = 3) == 3);
            System.Diagnostics.Debug.Assert(list.Count > 0 && _count# >= 0);
            System.Diagnostics.Debug.Assert(--_count# > 0, "message");
            System.Diagnostics.Debug.Assert(list.Contains(2));
        }
        """,
        """
        public sealed class Hidden# { private Hidden#() { } }
        public sealed class Factory# { private Factory#() { } public static Factory# Create() => new Factory#(); }
        public sealed class Implicit# { Implicit#() { } }
        public class Singleton#
        {
            private static readonly Singleton# Instance = new();
            private Singleton#() { }
            public static Singleton# Get => Instance;
        }
        public sealed class PrivProt# { private protected PrivProt#() { } }
        public sealed class WithNested#
        {
            private WithNested#() { }
            public sealed class Maker { public WithNested# Make() => new WithNested#(); }
        }
        public sealed class StaticAlso# { static StaticAlso#() { } private StaticAlso#() { } }
        public sealed class OverloadOk# { private OverloadOk#() { } public OverloadOk#(int x) { } }
        """,
        """
        [System.Diagnostics.Contracts.Pure] public void Touch#() { }
        [System.Diagnostics.Contracts.Pure] public Task Wait#() => Task.CompletedTask;
        [System.Diagnostics.Contracts.Pure] public ValueTask WaitValue#() => default;
        [System.Diagnostics.Contracts.Pure] public int Square#(int v) => v * v;
        [System.Diagnostics.Contracts.Pure] public async Task Slow#() { await Task.Yield(); }
        [System.Diagnostics.Contracts.Pure] public Task<int> Value#() => Task.FromResult(1);
        [System.Diagnostics.Contracts.Pure] public void Both#(int v) { _ = v; }
        public static void Plain#() { }
        """,
        """
        public string? Name#;
        public int? Number#;
        public string? Same#() => Name# ?? Name#;
        public string? Null#() => Name# ?? null;
        public object? Other#(object? o) => o ?? null;
        public int? Twice#() => Number# ?? Number#;
        public int Fine#() => Number# ?? 0;
        public string Cast#() => (Name# ?? default(string)) ?? "";
        """,
        """
        public class EvBase#
        {
            public virtual event EventHandler? Raised;
            public event EventHandler? Other;
            public void Fire() { Raised?.Invoke(this, EventArgs.Empty); Other?.Invoke(this, EventArgs.Empty); }
        }
        public class EvDerived# : EvBase#
        {
            public override event EventHandler? Raised;
            public new event EventHandler? Other;
            public void FireDerived() { Raised?.Invoke(this, EventArgs.Empty); Other?.Invoke(this, EventArgs.Empty); }
        }
        public class EvAccessors# : EvBase#
        {
            public override event EventHandler? Raised { add { } remove { } }
            public new event EventHandler? Other { add { } remove { } }
        }
        """,
        """
        public static string Mixed#(int[] values)
        {
            var wrapped = unchecked(values.Sum());
            var selector = unchecked(values.Sum(x => x * 2));
            var longs = unchecked(values.Select(x => (long)x).Sum());
            var nullable = unchecked(new int?[] { 1, values.Length }.Sum());
            var plain = values.Sum();
            checked { plain += values.Sum(); }
            unchecked { plain += values.Sum(); }
            return $"{wrapped}{selector}{longs}{nullable}{plain}";
        }
        """,
        """
        public enum Mode# { None, Read, Write }
        [Flags] public enum Bits# { None = 0, A = 1, B = 2 }
        public Mode# Combine#(Mode# x, Mode# y) => x | y;
        public bool Has#(Mode# x) => (x & Mode#.Read) != 0;
        public Bits# Both#(Bits# x) => x | Bits#.B;
        public Mode# Flip#(Mode# x) => ~x;
        public Mode# Xor#(Mode# x) => x ^ Mode#.Write;
        public Mode# Accumulate#(Mode# x)
        {
            var m = x;
            m |= Mode#.Read;
            m &= Mode#.Write;
            m ^= Mode#.Read;
            return m;
        }
        """,
        """
        public void Fill#([System.Runtime.InteropServices.Optional] ref int value) { value++; }
        public void Out#([System.Runtime.InteropServices.Optional] out string text) { text = ""; }
        public void In#([System.Runtime.InteropServices.Optional] in int value) { }
        public void Fine#(
            [System.Runtime.InteropServices.Optional] string text,
            [System.Runtime.InteropServices.Optional, System.Runtime.InteropServices.DefaultParameterValue(3)] int count)
        {
        }
        public delegate void Callback#([System.Runtime.InteropServices.Optional] ref int value);
        """,
        """
        public void Run#([System.ComponentModel.DefaultValue(3)] int count) { }
        public void Opt#([System.ComponentModel.DefaultValue("x")] string text = "x") { }
        public record Point#([System.ComponentModel.DefaultValue(0)] int X, int Y);
        public Action<int> Lam# = ([System.ComponentModel.DefaultValue(1)] int v) => { };
        public void Plain#(int count = 3) { }
        public delegate void Del#([System.ComponentModel.DefaultValue(2)] int x);
        """,
        """
        [Flags] public enum Perm# { None = 0, Read = 1, Write = 2, All = 7 }
        [Flags] public enum Perm2# { None = 0, Read = 1, Write = 2, Both = Read | Write, Odd = Read | 8 }
        [Flags] public enum Perm3# { A = 1, B = 2, C = 4, All = 7, Unknown = 16 | A }
        [Flags] public enum Perm4# : byte { A = 1, B = 2, Mixed = 3 | 128 }
        [Flags] public enum Perm5# { A = 1, B = 2, AB = A | B }
        public enum Alt# { A = 1, B = 2, C = 7 }
        """,
        """
        public class NBase#
        {
            public int Value;
            public void Run() { }
            public string Name { get; set; } = "";
        }
        public class NDerived# : NBase#
        {
            private new int Value;
            private new void Run() { }
            internal new string Name { get; set; } = "";
        }
        public class NProtected# : NBase#
        {
            protected new int Value;
            public new void Run() { }
        }
        """,
        """
        public class Mut#
        {
            public int Count;
            public static bool operator ==(Mut# l, Mut# r) => l?.Count == r?.Count;
            public static bool operator !=(Mut# l, Mut# r) => !(l == r);
            public override bool Equals(object? obj) => obj is Mut# m && m == this;
            public override int GetHashCode() => Count;
        }
        public sealed class Frozen#
        {
            public readonly int Count;
            public int Id { get; init; }
            public Frozen#(int c) { Count = c; }
            public static bool operator ==(Frozen# l, Frozen# r) => l?.Count == r?.Count;
            public static bool operator !=(Frozen# l, Frozen# r) => !(l == r);
            public override bool Equals(object? obj) => obj is Frozen# f && f == this;
            public override int GetHashCode() => Count;
        }
        public class PropMut#
        {
            public string Name { get; set; } = "";
            public static bool operator ==(PropMut# l, PropMut# r) => l?.Name == r?.Name;
            public static bool operator !=(PropMut# l, PropMut# r) => !(l == r);
            public override bool Equals(object? obj) => obj is PropMut# p && p == this;
            public override int GetHashCode() => Name.GetHashCode();
        }
        public partial class Split# { private int _state; }
        public partial class Split#
        {
            public static bool operator ==(Split# l, Split# r) => ReferenceEquals(l, r);
            public static bool operator !=(Split# l, Split# r) => !ReferenceEquals(l, r);
            public override bool Equals(object? obj) => ReferenceEquals(this, obj);
            public override int GetHashCode() => 0;
        }
        """,
        """
        private const string Sql# = "SELECT * FROM t" + "WHERE 1 = 1";
        private const string SqlOk# = "SELECT * FROM t " + "WHERE 1 = 1";
        public string Query#(int id) => "SELECT name" + "FROM users WHERE id = " + id;
        public string Delete#() => "DELETE FROM t" + "WHERE x = 1";
        """,
        """
        public class IdHash#
        {
            public int Value;
            public override int GetHashCode() => base.GetHashCode() ^ Value;
        }
        public class IdHashLocal#
        {
            public int Value;
            public override int GetHashCode()
            {
                var h = base.GetHashCode();
                return (h * 31) + Value;
            }
        }
        public class HashBase# { public override int GetHashCode() => 7; }
        public class IdHashDerived# : HashBase# { public override int GetHashCode() => base.GetHashCode() ^ 1; }
        public class IdHashCombine# { public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), 1); }
        public class IdHashPlain# { public override int GetHashCode() => base.GetHashCode(); }
        """,
        """
        public int Todo#() => throw new NotImplementedException();
        public void Stub#() { throw new NotImplementedException("later"); }
        public int Arrow#(int v) => v > 0 ? v : throw new NotImplementedException();
        public Func<int> Lazy# = () => throw new NotImplementedException();
        public int Prop# => throw new NotImplementedException();
        public void Catches#() { try { } catch (NotImplementedException) { } }
        public Exception Make#() => new NotImplementedException();
        public void Other#() { throw new NotSupportedException(); }
        """,
        """
        public async Task Val#(string? t) { await Task.Yield(); ArgumentNullException.ThrowIfNull(t); }
        public async Task Val2#(string t) { if (t is null) { throw new ArgumentNullException(nameof(t)); } await Task.Yield(); }
        public async Task<int> Val3#(int n)
        {
            await Task.Delay(1);
            if (n < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(n));
            }

            return n;
        }
        public async ValueTask Val4#(string t) { await Task.Yield(); ArgumentException.ThrowIfNullOrEmpty(t); }
        public async Task Val5#(string t)
        {
            var x = await Task.FromResult(1);
            if (x > 0 && t.Length == 0)
            {
                throw new ArgumentException("bad", nameof(t));
            }
        }
        public async IAsyncEnumerable<int> Val6#(string t)
        {
            await Task.Yield();
            if (t == null)
            {
                throw new ArgumentNullException(nameof(t));
            }

            yield return 1;
        }
        public Task Val7#(string t)
        {
            if (t == null)
            {
                throw new ArgumentNullException(nameof(t));
            }

            return Task.CompletedTask;
        }
        public async Task Val8#(string t) { await Task.Yield(); throw new InvalidOperationException(); }
        """,
        """
        public Task Teardown#()
        {
            using (var stream = new MemoryStream())
            {
                return stream.FlushAsync();
            }
        }
        public Task<int> Locked#()
        {
            lock (this)
            {
                return Task.FromResult(1);
            }
        }
        public ValueTask Fin#()
        {
            try
            {
                return default;
            }
            finally
            {
                Console.Write("");
            }
        }
        public Task Ok#() { var t = Task.CompletedTask; return t; }
        public async Task Awaited#() { using var stream = new MemoryStream(); await stream.FlushAsync(); }
        public Task Decl#() { using var stream = new MemoryStream(); return stream.FlushAsync(); }
        public Task Local#()
        {
            Task Inner() { using var w = new StringWriter(); return Task.CompletedTask; }
            return Inner();
        }
        public Task<int> Expr#() { using (new MemoryStream()) return Task.FromResult(2); }
        """,
        """
        public void Guard#(string? text) { if (text is null) { throw new ArgumentNullException(nameof(text)); } }
        public void Guard2#(string? text) { ArgumentNullException.ThrowIfNull(text); }
        public void Guard3#(string? text) { if (text == null) throw new ArgumentNullException(nameof(text)); }
        public void Guard4#<T>(T? value) where T : class { ArgumentNullException.ThrowIfNull(value); }
        public void Fine#(string text) { ArgumentNullException.ThrowIfNull(text); }
        public void Opt#(int? n) { if (!n.HasValue) { throw new ArgumentNullException(nameof(n)); } }
        public void Str#(string? text) { ArgumentException.ThrowIfNullOrEmpty(text); }
        public void Def#(string? text = null) { ArgumentNullException.ThrowIfNull(text); }
        """,
        """
        public bool IsNull#<T>(T value) => value == null;
        public bool NotNull#<T>(T value) => null != value;
        public bool Ok#<T>(T value) where T : class => value == null;
        public bool Is#<T>(T value) => value is null;
        public bool Many#<T>(T? value, T other) => value != null && other != null;
        public bool Struct#<T>(T value) where T : struct => value.Equals(default(T));
        public bool Nullable#<T>(T? value) where T : struct => value == null;
        public bool NotNull2#<T>(T value) where T : notnull => value != null;
        """,
        """
        private const string? None# = null;
        public string Const#(string t) => None# ?? t;
        public string Cast#(string t) => (string?)null ?? t;
        public string Default#(string t) => default(string) ?? t;
        public int Nullable#(int v) => default(int?) ?? v;
        public int Nullable2#(int v) => (int?)null ?? v;
        public string Fine#(string? t) => t ?? "";
        """,
        """
        [Flags] public enum Fl# { None = 0, Read = 1, Write = 2, ReadWrite = Read | Write, Exec = 4 }
        public Fl# Redundant#() => Fl#.ReadWrite | Fl#.Read;
        public Fl# Redundant2#() => Fl#.Read | Fl#.ReadWrite | Fl#.Exec;
        public Fl# Fine#() => Fl#.Read | Fl#.Exec;
        public Fl# Same#() => Fl#.Read | Fl#.Read;
        public Fl# Zero#() => Fl#.None | Fl#.Read;
        public Fl# Cast#() => (Fl#)3 | Fl#.Write;
        public Fl# Assign#(Fl# x)
        {
            x |= Fl#.Read;
            return x | Fl#.Read | Fl#.ReadWrite;
        }
        """,
        """
        public int Loop#(int v) => Loop#(v);
        public string Rec#(string t, int n) => Rec#(t, n);
        public int Swapped#(int x, int y) => Swapped#(y, x);
        public int This#(int v) => this.This#(v);
        public int Fine#(int v) => Fine#(v - 1);
        public int Local#(int v)
        {
            int Inner(int w) => Inner(w);
            return Inner(v);
        }
        public static int Stat#(int v) => Stat#(v);
        public int Over#(int v) => Over#("x".Length + v);
        public void Void#() => Void#();
        """,
        """
        public int Wait#(System.Diagnostics.Process p) { p.WaitForExit(); return p.ExitCode; }
        public async Task<int> WaitAsync#(System.Diagnostics.Process p, CancellationToken ct) { await p.WaitForExitAsync(ct); return p.ExitCode; }
        public int Only#(System.Diagnostics.Process p) => p.ExitCode;
        public bool Timed#(System.Diagnostics.Process p) => p.WaitForExit(100) && p.ExitCode == 0;
        """,
        """
        public async Task<int> Use#(Task<MemoryStream> pending) { using var ms = await pending; return (int)ms.Length; }
        public void Sync#(Task<MemoryStream> pending) { using (pending.Result) { } }
        public void Sync2#(Task<MemoryStream> pending) { using var ms = pending.Result; ms.Flush(); }
        public void Sync3#(Task<StringWriter> pending) { pending.Result.Dispose(); }
        public void Ok#(Task<int> pending) { var v = pending.Result; }
        public async Task Aw#(Task<MemoryStream> p) { (await p).Dispose(); }
        public async Task Aw2#(Task<MemoryStream> p) { using (p) { } }
        """,
        """
        public Task Wait#(TimeProvider time, CancellationToken ct) => Task.Delay(TimeSpan.FromSeconds(1), ct);
        public async Task Wait2#(TimeProvider time) { await Task.Delay(100); }
        public async Task Wait3#(TimeProvider provider, CancellationToken ct) { await Task.Delay(TimeSpan.FromMilliseconds(5), provider, ct); }
        public Task NoProvider#() => Task.Delay(10);
        public Task Field#() => Task.Delay(TimeSpan.Zero, TimeProvider.System, CancellationToken.None);
        public Task Prim#(TimeProvider tp) => Task.Delay(500, CancellationToken.None);
        public Task Lam#(TimeProvider tp)
        {
            Func<Task> f = () => Task.Delay(5);
            return f();
        }
        public Task Stat#(TimeProvider tp)
        {
            static Task Inner() => Task.Delay(1);
            return Inner();
        }
        public sealed class Ticker#
        {
            private readonly TimeProvider _time;
            public Ticker#(TimeProvider time) { _time = time; }
            public Task Tick() => Task.Delay(1000);
            public Task Tick2(CancellationToken c) => Task.Delay(TimeSpan.FromSeconds(1), c);
        }
        """,
    ];

    /// <summary>Statements aimed at SST2433 to SST2804.</summary>
    private static readonly string[] Statements =
    [
        """
        var text# = DateTime.Now.ToString("yyyy/MM/dd");
        var time# = DateTime.UtcNow.ToString("HH:mm:ss");
        var quoted# = DateTime.Now.ToString("yyyy'/'MM");
        var escaped# = DateTime.Now.ToString("yyyy\\/MM");
        var span# = TimeSpan.FromSeconds(a).ToString(@"hh\:mm");
        """,
        """
        var bad# = new System.Text.RegularExpressions.Regex("[abc");
        var group# = new System.Text.RegularExpressions.Regex("(abc");
        var backRef# = System.Text.RegularExpressions.Regex.IsMatch(s, @"(a)\2");
        var good# = System.Text.RegularExpressions.Regex.IsMatch(s, "^[a-z]+$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        """,
        """
        if (a - xs.Length > 0)
        {
            a++;
        }

        var cmp# = (a - xs[0]) < 0;
        var eq# = 0 == a - 3;
        var ok# = a > xs.Length;
        var wide# = (long)a - 5L >= 0;
        var unsigned# = (uint)a - 5u > 0;
        """,
        """
        Action one# = () => a++;
        Action two# = () => a--;
        Action both# = one# + two#;
        Action rest# = both# - one#;
        both# -= one#;
        both# -= both#;
        """,
        """
        EventHandler? handler# = null;
        handler#?.Invoke(null, EventArgs.Empty);
        handler#?.Invoke(handler#, null!);
        Action? remove# = null;
        remove# -= () => { };
        """,
        """
        System.Diagnostics.Debug.Assert(a++ > 0);
        System.Diagnostics.Debug.Assert((a = 3) == 3, "assigned");
        var list# = new List<int> { 1, 2 };
        System.Diagnostics.Debug.Assert(list#.Remove(1));
        System.Diagnostics.Debug.Assert(list#.Count > 0);
        System.Diagnostics.Debug.Assert(xs.Length >= 0 && s != null, "message");
        System.Diagnostics.Debug.Assert(--a > 0);
        """,
        """
        string? t# = s ?? null;
        var u# = xs ?? null;
        var r# = a == 0 ? s : s ?? null;
        const string? c# = null;
        var n# = c# ?? s;
        """,
        """
        var s1# = unchecked(xs.Sum());
        var s2# = unchecked(xs.Sum(x => x * 2));
        unchecked { a += xs.Sum(); }
        var s3# = xs.Sum();
        var s4# = unchecked(xs.Select(x => (long)x).Sum());
        checked { var s5# = xs.Sum(); a += s5#; }
        """,
        """
        var q1# = "SELECT * FROM users" + "WHERE id = 1";
        var q2# = "SELECT name" + "FROM t";
        var q3# = "SELECT * FROM t " + "WHERE x = 1";
        var q4# = "DELETE FROM t WHERE id = " + a;
        var q5# = "SELECT a FROM t" + "ORDER BY a" + " LIMIT 1";
        var q6# = "UPDATE t SET x = 1" + "WHERE y = 2";
        var q7# = "SELECT * FROM t WHERE name = '" + s + "'AND x = 1";
        """,
        """
        var actions# = new List<Action>();
        for (var i# = 0; i# < 3; i#++)
        {
            actions#.Add(() => a += i#);
        }

        var k# = 0;
        while (k# < 3)
        {
            var copy# = k#;
            actions#.Add(() => a += k#);
            k#++;
        }

        do
        {
            Func<int> f# = () => a + 1;
            a = f#();
        }
        while (a < 0);

        for (var j# = 0; j# < 2; j#++)
        {
            var local# = j#;
            actions#.Add(() => a += local#);
        }

        for (var n# = 0; n# < 2; n#++)
        {
            void Local#() { a += n#; }
            Local#();
        }

        for (var m# = 0; m# < 2; m#++)
        {
            ThreadPool.QueueUserWorkItem(delegate { a += m#; });
        }

        foreach (var x# in xs)
        {
            actions#.Add(() => a += x#);
        }
        """,
        """
        if (a < -5)
        {
            throw new NotImplementedException();
        }

        if (a < -6)
        {
            throw new NotImplementedException("later");
        }
        """,
        """
        var c1# = a < int.MinValue;
        var c2# = a >= int.MinValue;
        var c3# = a > int.MaxValue;
        var c4# = a <= int.MaxValue;
        var c5# = (byte)a >= 0;
        var c6# = (uint)a < 0u;
        var c7# = (long)a > long.MaxValue;
        var c8# = (char)a >= char.MinValue;
        var c9# = (short)a <= short.MaxValue;
        var c10# = a < int.MaxValue;
        var c11# = a == int.MaxValue;
        """,
        """
        using var w# = new StringWriter();
        w#.Dispose();
        using (var r# = new StringReader("x"))
        {
            r#.Close();
            r#.Dispose();
        }

        using var st# = new MemoryStream();
        st#.Close();
        var p# = new MemoryStream();
        p#.Dispose();
        """,
        """
        try
        {
            a++;
        }
        finally
        {
            if (a > 100)
            {
                throw new InvalidOperationException();
            }
        }

        try
        {
            a++;
        }
        finally
        {
            try
            {
                throw new InvalidOperationException();
            }
            catch (InvalidOperationException)
            {
            }
        }

        try
        {
            a++;
        }
        finally
        {
            Action fail# = () => throw new InvalidOperationException();
            if (a > 200)
            {
                fail#();
            }
        }
        """,
        """
        var arr# = new[] { 1, 2 };
        var e1# = xs == new[] { 1, 2 };
        var e2# = new int[] { 1 } == xs;
        var e3# = ReferenceEquals(xs, new int[0]);
        var e4# = xs.Equals(new[] { 1 });
        var e5# = object.Equals(xs, new int[] { });
        var e6# = xs != new int[2];
        var e7# = xs.SequenceEqual(new[] { 1, 2 });
        var e8# = new[] { 1 }.Equals(xs);
        """,
        """
        using var parsed# = Task.FromResult(new MemoryStream()).Result;
        using (Task.Run(() => a))
        {
            a++;
        }
        """,
        """
        if (a < -100)
        {
            Environment.Exit(2);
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
