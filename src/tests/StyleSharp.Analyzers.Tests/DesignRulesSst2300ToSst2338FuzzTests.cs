// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the Design analyzers SST2300 to SST2338 and their code fixes with generated programs.</summary>
public class DesignRulesSst2300ToSst2338FuzzTests
{
    /// <summary>The analyzers and code fixes of SST2300 to SST2338.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst2300DisposePatternAnalyzer),
            typeof(Sst2301EquatableTypeShouldBeSealedAnalyzer),
            typeof(Sst2302InconsistentOperatorOverloadsAnalyzer),
            typeof(Sst2303MisusedFlagsAttributeAnalyzer),
            typeof(Sst2304EventHandlerSignatureAnalyzer),
            typeof(Sst2305CollectionPropertyShouldBeReadOnlyAnalyzer),
            typeof(Sst2306ReturnEmptyCollectionNotNullAnalyzer),
            typeof(Sst2307InferableTypeParameterAnalyzer),
            typeof(Sst2309OptionalParameterAnalyzer),
            typeof(Sst2313EnumStorageAnalyzer),
            typeof(Sst2314ObsoleteWithoutDiagnosticIdAnalyzer),
            typeof(Sst2316DisposeWithoutInterfaceAnalyzer),
            typeof(Sst2317NativeResourceWithoutSafeHandleAnalyzer),
            typeof(Sst2319UnreachableOptionalDefaultAnalyzer),
            typeof(Sst2320AmbiguousInheritedInterfaceMemberAnalyzer),
            typeof(Sst2321LibraryProcessTerminationAnalyzer),
            typeof(Sst2324MemberMoreAccessibleThanContainingTypeAnalyzer),
            typeof(Sst2325AsyncValidatesAfterAwaitAnalyzer),
            typeof(Sst2326InterfaceToConcreteCastAnalyzer),
            typeof(Sst2330FlagsCombinationLiteralAnalyzer),
            typeof(Sst2332PrivateSetterOnlyWrittenDuringConstructionAnalyzer),
            typeof(Sst2333NonGenericContractAnalyzer),
            typeof(Sst2336MissingAttributeUsageAnalyzer),
            typeof(Sst2338PreferUnionAnalyzer),
        ],
        [
            typeof(Sst2300DisposePatternCodeFixProvider),
            typeof(Sst2301SealEquatableTypeCodeFixProvider),
            typeof(Sst2305CollectionPropertyShouldBeReadOnlyCodeFixProvider),
            typeof(Sst2306ReturnEmptyCollectionNotNullCodeFixProvider),
            typeof(Sst2316DisposeWithoutInterfaceCodeFixProvider),
            typeof(Sst2324MemberMoreAccessibleThanContainingTypeCodeFixProvider),
            typeof(Sst2330FlagsCombinationLiteralCodeFixProvider),
            typeof(Sst2332PrivateSetterOnlyWrittenDuringConstructionCodeFixProvider),
            typeof(Sst2333NonGenericContractCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2300 to SST2338.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public class Res# : IDisposable
        {
            public void Dispose() { }
        }
        public class Res2# : IDisposable
        {
            private bool _disposed;
            public void Dispose()
            {
                Dispose(true);
                GC.SuppressFinalize(this);
            }
            protected virtual void Dispose(bool disposing)
            {
                if (!_disposed)
                {
                    _disposed = true;
                }
            }
        }
        public class Res3# : IDisposable
        {
            ~Res3#() { }
            public void Dispose() { }
        }
        public sealed class Res4# : IDisposable
        {
            public void Dispose() { }
        }
        public class Res5# : Res2#
        {
            protected override void Dispose(bool disposing) { base.Dispose(disposing); }
        }
        public class Res6# : IDisposable
        {
            void IDisposable.Dispose() { }
        }
        public class Res7# : IDisposable
        {
            public void Dispose() { GC.SuppressFinalize(this); }
        }
        public class AsyncRes# : IAsyncDisposable
        {
            public ValueTask DisposeAsync() => default;
        }
        public class Both# : IDisposable, IAsyncDisposable
        {
            public void Dispose() { }
            public ValueTask DisposeAsync() => default;
        }
        """,
        """
        public class Box# : IEquatable<Box#>
        {
            public int V;
            public bool Equals(Box#? other) => other is not null && other.V == V;
            public override bool Equals(object? obj) => Equals(obj as Box#);
            public override int GetHashCode() => V;
        }
        public class GBox#<T> : IEquatable<GBox#<T>>
        {
            public T? V;
            public bool Equals(GBox#<T>? other) => other is not null;
            public override bool Equals(object? o) => Equals(o as GBox#<T>);
            public override int GetHashCode() => 1;
        }
        public sealed class SealedBox# : IEquatable<SealedBox#>
        {
            public bool Equals(SealedBox#? other) => other is not null;
        }
        public abstract class AbstractBox# : IEquatable<AbstractBox#>
        {
            public bool Equals(AbstractBox#? other) => other is not null;
        }
        public struct StructBox# : IEquatable<StructBox#>
        {
            public bool Equals(StructBox# other) => true;
        }
        public class OtherBox# : IEquatable<int>
        {
            public bool Equals(int other) => true;
        }
        """,
        """
        public class Ops#
        {
            public int V;
            public static bool operator ==(Ops# l, Ops# r) => l.V == r.V;
            public static bool operator !=(Ops# l, Ops# r) => l.V != r.V;
        }
        public class Ops2# : IComparable<Ops2#>
        {
            public int V;
            public int CompareTo(Ops2#? o) => 0;
            public static bool operator <(Ops2# l, Ops2# r) => true;
            public static bool operator >(Ops2# l, Ops2# r) => false;
        }
        public struct Ops3#
        {
            public int V;
            public static Ops3# operator +(Ops3# l, Ops3# r) => l;
        }
        public struct Ops4# : IEquatable<Ops4#>
        {
            public bool Equals(Ops4# o) => true;
            public override bool Equals(object? o) => true;
            public override int GetHashCode() => 0;
            public static bool operator ==(Ops4# l, Ops4# r) => true;
            public static bool operator !=(Ops4# l, Ops4# r) => false;
        }
        public class Ops5#
        {
            public static bool operator true(Ops5# v) => true;
            public static bool operator false(Ops5# v) => false;
        }
        public class Ops6#
        {
            public static bool operator <=(Ops6# l, Ops6# r) => true;
            public static bool operator >=(Ops6# l, Ops6# r) => true;
        }
        """,
        """
        [Flags] public enum Fl# { None = 0, A = 1, B = 2, AB = 3, Six = 6 }
        [Flags] public enum Fl2# { A, B, C }
        [Flags] public enum Fl3# { A = 1, B = 2, C = 4, D = 5 }
        [Flags] public enum Fl4# : long { A = 1L, Big = 1L << 40, Mix = 3 }
        [Flags] public enum Fl5# { A = 1 << 0, B = 1 << 1, All = A | B }
        """,
        """
        public delegate void Custom#(object sender, EventArgs e);
        public delegate void Weird#(int value);
        public delegate int NonVoid#(object sender, EventArgs e);
        public event Custom#? Evt#;
        public event Weird#? Evt2#;
        public event Action? Evt3#;
        public event Action<int>? Evt4#;
        public event EventHandler? Good#;
        public event EventHandler<EventArgs>? Good2#;
        public event Func<int>? Evt5#;
        public event NonVoid#? Evt6#;
        public event Custom#? Explicit# { add { } remove { } }
        public static event Custom#? StaticEvt#;
        """,
        """
        public List<int> Items# { get; set; } = new();
        public Dictionary<string, int> Map# { get; set; } = new();
        public int[] Arr# { get; set; } = [];
        public List<int> Ok# { get; } = new();
        public IList<int> Iface# { get; set; } = new List<int>();
        public ICollection<string> Coll# { get; init; } = new List<string>();
        public string Text# { get; set; } = "";
        public HashSet<int> Priv# { get; private set; } = new();
        public List<int> Field# = new();
        public IReadOnlyList<int> ReadOnlyList# { get; set; } = Array.Empty<int>();
        public byte[] Bytes# { get; set; } = [];
        public List<int> Expr# { get => _x#; set => _x# = value; }
        private List<int> _x# = new();
        public System.Collections.ObjectModel.Collection<int> Col# { get; set; } = new();
        """,
        """
        public List<int> Null#() { return null; }
        public IEnumerable<int> Null2#() => null;
        public int[] Null3#(bool f) { if (f) { return null; } return []; }
        public IReadOnlyList<string> Prop# => null;
        public Dictionary<int, int> Cond#(int v) => v > 0 ? null : new();
        public string Str#() => null;
        public List<int>? Nullable#() => null;
        public async Task<List<int>> Async#() { await Task.Yield(); return null; }
        public int[] Local#()
        {
            List<int> Inner() { return null; }
            return Inner().ToArray();
        }
        public sealed class Holder#
        {
            public List<int> this[int i] => null;
            public List<int> Items { get { return null; } }
        }
        """,
        """
        public T Make#<T>() where T : new() => new T();
        public void Take#<T>(T value) { }
        public void Take2#<T, U>(T value) { }
        public static void Ext#<T>(IEnumerable<T> items) { }
        public void Nested#<T>(List<Dictionary<string, T>> map) { }
        public TResult Conv#<TSource, TResult>(TSource v, Func<TSource, TResult> f) => f(v);
        private void Priv#<T>() { }
        public Task<T> Async#<T>() => Task.FromException<T>(new Exception());
        public void ByRef#<T>(ref T v) { }
        public void Arr#<T>(T[] v) { }
        public void Where#<T, U>(T v) where U : T { }
        public class G#<T> { public void M#<U>() { } }
        """,
        """
        public void Opt#(int a1 = 0) { }
        public void Opt2#(string x, int y = 5, bool z = false) { }
        private void Priv#(int a1 = 1) { }
        public void Attr#([System.Runtime.InteropServices.Optional] int a1) { }
        public void Attr2#([System.Runtime.InteropServices.Optional, System.Runtime.InteropServices.DefaultParameterValue(1)] int a1) { }
        public class WithCtor# { public WithCtor#(int x = 3) { } }
        public void Nul#(string? t = null, CancellationToken ct = default) { }
        public void Params#(params int[] v) { }
        public void Over#(int x) { }
        public void Over#(int x, int y) { }
        public delegate void Del#(int x = 1);
        public void Caller#([System.Runtime.CompilerServices.CallerMemberName] string name = "") { }
        """,
        """
        public enum Small# : byte { A, B }
        public enum Wide# : long { A, B }
        public enum Short# : short { A = 1 }
        public enum Unsigned# : uint { A }
        public enum Default# { A, B }
        public enum Int# : int { A }
        public enum ULong# : ulong { A = 1UL << 40 }
        public enum SByte# : sbyte { A = -1 }
        [Flags] public enum FlagsByte# : byte { A = 1 }
        [Flags] public enum FlagsLong# : long { A = 1 }
        """,
        """
        [Obsolete("Use the replacement")] public void Old#() { }
        [Obsolete("Use the replacement", DiagnosticId = "XX0001")] public void Old2#() { }
        [Obsolete] public void Old3#() { }
        [Obsolete("Gone", true)] public int Old4#;
        [Obsolete("Use the link", UrlFormat = "https://example.com/{0}")] public int Old5# { get; set; }
        [Obsolete("Old type", DiagnosticId = "XX0002")] public class OldType# { }
        [Obsolete("Old type")] public enum OldEnum# { A }
        [Obsolete("Old event")] public event EventHandler? OldEvent#;
        """,
        """
        public class NoIface# { public void Dispose() { } }
        public class NoIface2# { public void Dispose(bool disposing) { } }
        public class NoIface3# { public ValueTask DisposeAsync() => default; }
        public class NoIface4# { public void Close() { } public void Dispose() { } }
        public sealed class Ok# : IDisposable { public void Dispose() { } }
        public class NoIface5# { private void Dispose() { } }
        public class NoIface6# { public static void Dispose() { } }
        public struct NoIface7# { public void Dispose() { } }
        public class NoIface8# { public int Dispose() => 0; }
        public ref struct RefDisp# { public void Dispose() { } }
        """,
        """
        public class Native# { private IntPtr _handle; public void Free() { } }
        public class Native2# : IDisposable
        {
            private IntPtr _h;
            private nint _n;
            public void Dispose() { }
            ~Native2#() { }
        }
        public class Native3# { private UIntPtr _u; private System.Runtime.InteropServices.SafeHandle? _safe; }
        public class Native4# { public IntPtr Handle { get; set; } }
        public sealed class Native5# : IDisposable
        {
            private readonly IntPtr _p = IntPtr.Zero;
            public void Dispose() { }
        }
        public struct Native6# { public IntPtr Ptr; }
        public class Native7#
        {
            private IntPtr _x;
            public Native7#(IntPtr x) { _x = x; }
            ~Native7#() { }
        }
        public class Native8# { private nuint _n; }
        public class Native9#
        {
            public IntPtr Alloc() => System.Runtime.InteropServices.Marshal.AllocHGlobal(8);
            public void Free(IntPtr p) => System.Runtime.InteropServices.Marshal.FreeHGlobal(p);
        }
        public class Safe# : IDisposable
        {
            private Microsoft.Win32.SafeHandles.SafeFileHandle? _h;
            public void Dispose() { _h?.Dispose(); }
        }
        """,
        """
        public void Unreach#() { }
        public void Unreach#(int x = 1) { }
        public void Unreach2#(int x) { }
        public void Unreach2#(int x, int y = 2) { }
        public void Unreach3#(int x, params int[] rest) { }
        public void Unreach3#(int x = 0) { }
        public void Unreach4#(string s = "") { }
        public void Unreach4#(string s, int n = 1) { }
        """,
        """
        public interface IA# { void M(); int P { get; } }
        public interface IB# { void M(); int P { get; } }
        public interface IC# : IA#, IB# { }
        public interface ID# : IA#, IB# { new void M(); }
        public class Impl# : IC#
        {
            public void M() { }
            public int P => 0;
        }
        public interface IE# { void N(); void N(int x); }
        public interface IF# : IA#, IE# { }
        public interface IG# : IA# { }
        public interface IH# : IG#, IA# { }
        public interface IGen#<T> { T Get(); }
        public interface IGenA# : IGen#<int>, IGen#<string> { }
        """,
        """
        public void Quit#() { Environment.Exit(1); }
        public void Fail#() { Environment.FailFast("x"); }
        public void Kill#() { System.Diagnostics.Process.GetCurrentProcess().Kill(); }
        public int Main#() => 0;
        public void Env#() { Environment.ExitCode = 2; }
        public static void Entry#(string[] args) { Environment.Exit(0); }
        public void Inner#() { try { } finally { Environment.Exit(3); } }
        public Action Lam# = () => Environment.Exit(4);
        public void Fail2#() { Environment.FailFast("x", new Exception()); }
        """,
        """
        internal class Hidden#
        {
            public int Value;
            public void Run() { }
            public Hidden#? Self => null;
            public event EventHandler? Fired;
            public class Inner { }
            public const int K = 1;
            public static int S;
        }
        private class Hidden2#
        {
            public Hidden2#() { }
            public int P { get; set; }
            public Hidden2# Self() => this;
        }
        private protected class Hidden3#
        {
            public int F;
            protected internal int G;
        }
        internal static class HiddenStatic#
        {
            public static void Run() { }
            public static int Get => 1;
        }
        internal sealed class HiddenOverride#
        {
            public override string ToString() => "";
            public override int GetHashCode() => 1;
            public override bool Equals(object? o) => false;
        }
        internal sealed class HiddenExplicit# : IDisposable
        {
            public void Dispose() { }
        }
        internal enum HiddenEnum# { A }
        internal struct HiddenStruct#
        {
            public int X;
            public HiddenStruct#(int x) { X = x; }
        }
        internal record HiddenRecord#(int X) { public int Y { get; init; } }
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
        public async Task Val6#(string t, CancellationToken ct) { await Task.Delay(1, ct); ArgumentNullException.ThrowIfNull(t); }
        public async IAsyncEnumerable<int> Val7#(string t)
        {
            await Task.Yield();
            if (t == null)
            {
                throw new ArgumentNullException(nameof(t));
            }

            yield return 1;
        }
        public Task Val8#(string t)
        {
            if (t == null)
            {
                throw new ArgumentNullException(nameof(t));
            }

            return Task.CompletedTask;
        }
        public async Task Val9#(string t) { await Task.Yield(); throw new InvalidOperationException(); }
        """,
        """
        public int Cast#(IEnumerable<int> items) { var list = (List<int>)items; return list.Count; }
        public int As#(IEnumerable<int> items) { var list = items as List<int>; return list?.Count ?? 0; }
        public bool Is#(IList<int> items) => items is List<int>;
        public int Pat#(IReadOnlyList<int> items) => items is int[] arr ? arr.Length : 0;
        public int Ok#(IDisposable d) => d is IFormattable ? 1 : 0;
        public int Sw#(ICollection<int> c) => c switch { List<int> l => l.Count, HashSet<int> h => h.Count, _ => 0 };
        public int Neg#(IEnumerable<int> items) => items is not List<int> ? 0 : 1;
        public T Gen#<T>(IEnumerable<T> items) => ((List<T>)items)[0];
        public IDisposable Same#(IDisposable d) => (MemoryStream)d;
        public int Own#(IComparable c) => (int)c;
        public sealed class Local# : IDisposable { public void Dispose() { } }
        public Local# Own2#(IDisposable d) => (Local#)d;
        public int Is2#(object o) => o is List<int> ? 1 : 0;
        """,
        """
        [Flags] public enum Fc# { None = 0, A = 1, B = 2, C = 4 }
        public enum NoFlags# { A, B }
        public Fc# Lit#() => (Fc#)3;
        public Fc# Lit2#() => (Fc#)(1 | 4);
        public Fc# Lit3#() => (Fc#)7;
        public Fc# Zero#() => (Fc#)0;
        public Fc# One#() => (Fc#)1;
        public Fc# Ok#() => Fc#.A | Fc#.B;
        public Fc# Var#(int n) => (Fc#)n;
        public Fc# Assign#() { Fc# f = (Fc#)6; return f; }
        public const Fc# Const# = (Fc#)5;
        public NoFlags# NoFl#() => (NoFlags#)1;
        public Fc# Unk#() => (Fc#)64;
        """,
        """
        public class Ps# { public int V { get; private set; } public Ps#(int v) { V = v; } }
        public class Ps2# { public int V { get; private set; } public void Set(int v) { V = v; } }
        public class Ps3# { public string Name { get; private set; } = ""; public Ps3#(string n) { Name = n; } }
        public class Ps4# { public int V { get; protected set; } public Ps4#() { V = 1; } }
        public class Ps5# { public int V { get; private set; } public Ps5#() { V = 1; V++; } }
        public struct Ps6# { public int V { get; private set; } public Ps6#(int v) { V = v; } }
        public class Ps7#
        {
            public int V { get; private set; }
            public Ps7#(int v) { V = v; }
            public Ps7# With(int v) { var c = new Ps7#(0); c.V = v; return c; }
        }
        public class Ps8# { public int V { get; private set; } public Ps8#() => V = 1; public void Reset() => V = 0; }
        public partial class Ps9# { public int V { get; private set; } public Ps9#() { V = 1; } }
        public partial class Ps9# { }
        public class Ps10# { public int V { get; private set; } static Ps10#() { } public Ps10#(int v) { V = v; } }
        public record Ps11#(int X) { public int Y { get; private set; } = 1; }
        public class Ps12# { public int V { get; private set; } public Ps12#(int v) { Init(v); } private void Init(int v) { V = v; } }
        """,
        """
        public class Nc# : System.Collections.IEnumerable
        {
            public System.Collections.IEnumerator GetEnumerator() { yield break; }
        }
        public class Nc2# : IComparable { public int CompareTo(object? o) => 0; }
        public class Nc3# : IComparable, IComparable<Nc3#>
        {
            public int CompareTo(object? o) => 0;
            public int CompareTo(Nc3#? o) => 0;
        }
        public class Nc4# : IEquatable<Nc4#>
        {
            public bool Equals(Nc4#? o) => true;
            public override bool Equals(object? o) => true;
            public override int GetHashCode() => 1;
        }
        public class Nc5# : System.Collections.ICollection
        {
            public int Count => 0;
            public bool IsSynchronized => false;
            public object SyncRoot => this;
            public void CopyTo(Array a, int i) { }
            public System.Collections.IEnumerator GetEnumerator() { yield break; }
        }
        public class Nc6# : System.Collections.IEnumerable, IEnumerable<int>
        {
            public IEnumerator<int> GetEnumerator() { yield break; }
            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
        }
        public class Nc8# : System.Collections.IComparer { public int Compare(object? x, object? y) => 0; }
        public class Nc9# : System.Collections.IEqualityComparer
        {
            public new bool Equals(object? x, object? y) => true;
            public int GetHashCode(object o) => 0;
        }
        """,
        """
        public class MyAttr# : Attribute { }
        public class MyAttr2#Attribute : Attribute { }
        [AttributeUsage(AttributeTargets.Class)] public class Used# : Attribute { }
        public abstract class AbsAttr# : Attribute { }
        public sealed class SubAttr# : Used# { }
        public class ParamAttr# : Attribute
        {
            public ParamAttr#(int x) { }
            public int Prop { get; set; }
        }
        public class GenAttr#<T> : Attribute { }
        [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)] public class Multi# : Attribute { }
        """,
        """
        public abstract class Shape#
        {
            private Shape#() { }
            public sealed class Circle : Shape# { public double R; }
            public sealed class Square : Shape# { public double S; }
        }
        public abstract record Expr#;
        public sealed record Lit#(int V) : Expr#;
        public sealed record Add#(Expr# L, Expr# R) : Expr#;
        public readonly struct Either#<TLeft, TRight>
        {
            private readonly TLeft? _left;
            private readonly TRight? _right;
            private readonly bool _isLeft;
            public Either#(TLeft left) { _left = left; _right = default; _isLeft = true; }
            public Either#(TRight right) { _left = default; _right = right; _isLeft = false; }
            public bool IsLeft => _isLeft;
            public TLeft? Left => _left;
            public TRight? Right => _right;
        }
        public enum Tag# { A, B }
        public struct Tagged# { public Tag# Kind; public int A; public string? B; }
        public class Result# { public bool Ok; public int Value; public string? Error; }
        """,

        // SST2338's reported shape: each constructor sets one constant tag and one payload from its parameter.
        """
        public enum PayloadKind# { Text, Bytes, Empty }
        public sealed class Payload#
        {
            public Payload#(string text) { Kind = PayloadKind#.Text; Text = text; }
            public Payload#(byte[] bytes) { Kind = PayloadKind#.Bytes; Bytes = bytes; }
            public PayloadKind# Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }
        """,

        // SST2338 edge cases: a settable payload, a third constructor, the same tag twice, the same payload type,
        // constructors split across partial parts, and a record with its implicit copy constructor.
        """
        public enum MissKind# { Text, Bytes }
        public sealed class SettablePayload#
        {
            public SettablePayload#(string text) { Kind = MissKind#.Text; Text = text; }
            public SettablePayload#(byte[] bytes) { Kind = MissKind#.Bytes; Bytes = bytes; }
            public MissKind# Kind { get; }
            public string? Text { get; set; }
            public byte[]? Bytes { get; }
        }
        public sealed class ThreeWays#
        {
            public ThreeWays#() { }
            public ThreeWays#(string text) { Kind = MissKind#.Text; Text = text; }
            public ThreeWays#(byte[] bytes) { Kind = MissKind#.Bytes; Bytes = bytes; }
            public MissKind# Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }
        public sealed class SameTag#
        {
            public SameTag#(string text) { Kind = MissKind#.Text; Text = text; }
            public SameTag#(byte[] bytes) { Kind = MissKind#.Text; Bytes = bytes; }
            public MissKind# Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }
        public sealed class SamePayloadType#
        {
            public SamePayloadType#(string text, int _) { Kind = MissKind#.Text; Text = text; }
            public SamePayloadType#(string name) { Kind = MissKind#.Bytes; Name = name; }
            public MissKind# Kind { get; }
            public string? Text { get; }
            public string? Name { get; }
        }
        public sealed partial class SplitPayload#
        {
            public SplitPayload#(string text) { Kind = MissKind#.Text; Text = text; }
            public MissKind# Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }
        public sealed partial class SplitPayload#
        {
            public SplitPayload#(byte[] bytes) { Kind = MissKind#.Bytes; Bytes = bytes; }
        }
        public sealed record RecordPayload#
        {
            public RecordPayload#(string text) { Kind = MissKind#.Text; Text = text; }
            public RecordPayload#(byte[] bytes) { Kind = MissKind#.Bytes; Bytes = bytes; }
            public MissKind# Kind { get; }
            public string? Text { get; }
            public byte[]? Bytes { get; }
        }
        """,
    ];

    /// <summary>Statements aimed at SST2300 to SST2338.</summary>
    private static readonly string[] Statements =
    [
        """
        var list# = (List<int>)(IEnumerable<int>)xs.ToList();
        var seq# = (IEnumerable<int>)xs;
        var arr# = seq# as int[];
        var check# = seq# is List<int>;
        var disposable# = (IDisposable)new MemoryStream();
        var stream# = (MemoryStream)disposable#;
        """,
        """
        var attributes# = (FileAttributes)3;
        var share# = (FileShare)5;
        var mode# = (FileAccess)3;
        var ok# = FileShare.Read | FileShare.Write;
        """,
        """
        if (a < -100)
        {
            Environment.Exit(2);
        }
        """,
        """
        var items# = new List<int>();
        items# = null!;
        a += items#?.Count ?? 0;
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
