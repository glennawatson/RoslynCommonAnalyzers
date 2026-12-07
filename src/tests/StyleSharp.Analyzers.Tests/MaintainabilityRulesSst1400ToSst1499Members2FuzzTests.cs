// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the same analyzers as <see cref="MaintainabilityRulesSst1400ToSst1499FuzzTests"/> with a further set of generated snippets.</summary>
public class MaintainabilityRulesSst1400ToSst1499Members2FuzzTests
{
    /// <summary>The maintainability analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(ExceptionConstructorAnalyzer),
            typeof(ExceptionHandlingAnalyzer),
            typeof(FileTypeNamespaceAnalyzer),
            typeof(FunctionComplexityAnalyzer),
            typeof(GlobalSuppressionTargetAnalyzer),
            typeof(IdenticalBranchesAnalyzer),
            typeof(NonShortCircuitOperatorAnalyzer),
            typeof(PrecedenceAnalyzer),
            typeof(RedundantModifierAnalyzer),
            typeof(SingleIterationLoopAnalyzer),
            typeof(Sst1400AccessModifierAnalyzer),
            typeof(Sst1401FieldVisibilityAnalyzer),
            typeof(Sst1404SuppressionJustificationAnalyzer),
            typeof(Sst1413TrailingCommaAnalyzer),
            typeof(Sst1416NoPublicOnInternalTypeAnalyzer),
            typeof(Sst1420TrivialAutoPropertyAnalyzer),
            typeof(Sst1421WriteOnlyPropertyAnalyzer),
            typeof(Sst1423TooManySwitchLabelsAnalyzer),
            typeof(Sst1425PrimaryConstructorParameterMutationAnalyzer),
            typeof(Sst1440PrivateMemberUsageAnalyzer),
            typeof(Sst1445UnnecessaryUsingDirectiveAnalyzer),
            typeof(Sst1446InheritanceDepthAnalyzer),
            typeof(Sst1456ReadonlyMutableStructFieldAnalyzer),
            typeof(Sst1448CallerInfoArgumentAnalyzer),
            typeof(Sst1449NoConsoleOutputAnalyzer),
            typeof(Sst1451DateTimeKindAnalyzer),
            typeof(Sst1452UnusedTypeParameterAnalyzer),
            typeof(Sst1454CompositeFormatStringAnalyzer),
            typeof(Sst1459UnnecessaryParenthesesAnalyzer),
            typeof(Sst1460ReadonlyStructMemberAnalyzer),
            typeof(Sst1461UnusedParameterAnalyzer),
            typeof(Sst1462DisabledDiagnosticSuppressionAnalyzer),
            typeof(Sst1463NameofLiteralAnalyzer),
            typeof(Sst1464UnwrapElseAfterJumpAnalyzer),
            typeof(Sst1466RemoveCaseBesideDefaultAnalyzer),
            typeof(Sst1469ValueTypeNullComparisonAnalyzer),
            typeof(Sst1470RemoveRethrowOnlyCatchAnalyzer),
            typeof(Sst1471MagicNumberAnalyzer),
            typeof(Sst1472TooManyParametersAnalyzer),
            typeof(Sst1475DuplicateConditionAnalyzer),
            typeof(Sst1477IntegerDivisionAsFloatingPointAnalyzer),
            typeof(Sst1479MeaninglessCountComparisonAnalyzer),
            typeof(Sst1481RedundantBitwiseOperationAnalyzer),
            typeof(Sst1483VirtualCallInConstructorAnalyzer),
            typeof(Sst1484ShadowedDeclarationAnalyzer),
            typeof(Sst1485UnexpectedThrowAnalyzer),
            typeof(Sst1486DuplicatedStringLiteralAnalyzer),
            typeof(Sst1487OverwrittenCollectionElementAnalyzer),
            typeof(Sst1490RedundantBaseListEntryAnalyzer),
            typeof(Sst1492SelfAssignmentGuardAnalyzer),
            typeof(Sst1493MethodReturnsConstantAnalyzer),
            typeof(Sst1494RedundantDefaultArgumentAnalyzer),
            typeof(Sst1495ReferenceEqualityOnValueEqualTypeAnalyzer),
            typeof(Sst1496AbstractTypeWithoutAbstractMembersAnalyzer),
            typeof(Sst1497UnusedLocalAnalyzer),
            typeof(Sst1499MutableStaticFieldAnalyzer),
            typeof(TypeDesignAnalyzer),
        ],
        [
            typeof(AbstractTypePublicConstructorCodeFixProvider),
            typeof(MakeClassStaticCodeFixProvider),
            typeof(PrecedenceCodeFixProvider),
            typeof(PreserveStackTraceCodeFixProvider),
            typeof(RemoveModifierCodeFixProvider),
            typeof(Sst1400AccessModifierCodeFixProvider),
            typeof(Sst1402MoveTypeToFileCodeFixProvider),
            typeof(Sst1413TrailingCommaCodeFixProvider),
            typeof(Sst1416NoPublicOnInternalTypeCodeFixProvider),
            typeof(Sst1420TrivialAutoPropertyCodeFixProvider),
            typeof(Sst1440PrivateMemberUsageCodeFixProvider),
            typeof(Sst1445UnnecessaryUsingDirectiveCodeFixProvider),
            typeof(Sst1448CallerInfoArgumentCodeFixProvider),
            typeof(Sst1463NameofLiteralCodeFixProvider),
            typeof(Sst1464UnwrapElseAfterJumpCodeFixProvider),
            typeof(Sst1466RemoveCaseBesideDefaultCodeFixProvider),
            typeof(Sst1468UseShortCircuitOperatorCodeFixProvider),
            typeof(Sst1470RemoveRethrowOnlyCatchCodeFixProvider),
            typeof(Sst1477IntegerDivisionAsFloatingPointCodeFixProvider),
            typeof(Sst1479MeaninglessCountComparisonCodeFixProvider),
            typeof(Sst1481RedundantBitwiseOperationCodeFixProvider),
            typeof(Sst1488ExceptionStandardConstructorsCodeFixProvider),
            typeof(Sst1489ObsoleteSerializationMemberCodeFixProvider),
            typeof(Sst1490RedundantBaseListEntryCodeFixProvider),
            typeof(Sst1492SelfAssignmentGuardCodeFixProvider),
            typeof(Sst1493MethodReturnsConstantCodeFixProvider),
            typeof(Sst1494RedundantDefaultArgumentCodeFixProvider),
            typeof(Sst1495ReferenceEqualityOnValueEqualTypeCodeFixProvider),
            typeof(Sst1496AbstractTypeWithoutAbstractMembersCodeFixProvider),
            typeof(Sst1497UnusedLocalCodeFixProvider),
            typeof(Sst1499MutableStaticFieldCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1400 to SST1499.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public int RedundantOr#(int v) => v | 0;
        public int RedundantAnd#(int v) => v & -1;
        public int Zero#(int v) => v & 0;
        public int Xor#(int v) => v ^ 0;
        public int Shift#(int v) => v << 0;
        public int Left#(int v) => 0 | v;
        public int Same#(int v) => v & v;
        public bool Flag#(bool b) => b & true;
        public DayOfWeek Enum#(DayOfWeek d) => d | 0;
        public uint Max#(uint u) => u & uint.MaxValue;
        public long Wide#(long l) => l | 0L;
        public int Assign#(int v) { v |= 0; v &= -1; v ^= 0; v <<= 0; return v; }
        """,
        """
        private class Base#
        {
            public Base#()
            {
                Init#();
                this.Init#();
                Value# = 1;
                _ = Value#;
                Changed# += (s, e) => { };
            }

            public virtual int Value# { get; set; }

            public virtual event EventHandler? Changed#;

            protected virtual void Init#() { }
        }

        private class Derived# : Base#
        {
            public Derived#() { Init#(); Value# = 2; }

            protected override void Init#() { }
        }

        private class SealedChild# : Base#
        {
            public SealedChild#() { Init#(); }

            protected sealed override void Init#() { }
        }

        private abstract class Abs#
        {
            protected Abs#() { Run#(); }

            protected abstract void Run#();

            public abstract int Size# { get; }
        }

        private class Other#
        {
            public Other#() { var t = ToString(); var h = GetHashCode(); Action a = () => ToString(); a(); void Local() { _ = ToString(); } Local(); _ = t + h; }

            public Other#(int x) : this() { }
        }
        """,
        """
        public %(char c#) { var t# = ToString(); _ = GetHashCode(); _ = t# + c#; }
        """,
        """
        private int shadowed#;

        public void Method#(int shadowed#) { }
        public int Local#() { var shadowed# = 1; return shadowed#; }
        public int Lambda#() { Func<int, int> f = shadowed# => shadowed#; return f(1); }
        public int ForEach#() { var t# = 0; foreach (var shadowed# in new[] { 1 }) { t# += shadowed#; } return t#; }
        public int Pattern#(object o) { if (o is int shadowed#) { return shadowed#; } return 0; }
        public int Out#(string t) { return int.TryParse(t, out var shadowed#) ? shadowed# : 0; }
        public static int StaticShadow#(int shadowed#) => shadowed#;
        public int Catch#() { try { return 1; } catch (Exception shadowed#) { return shadowed#.Message.Length; } }
        public int Inner#() { int Func#(int shadowed#) => shadowed#; return Func#(1); }
        """,
        """
        public int Prop#Value { get; set; }

        public void WithProp#(int Prop#Value) { }
        """,
        """
        private sealed class Thrower#
        {
            public override string ToString() => throw new NotSupportedException();
            public override int GetHashCode() { throw new InvalidOperationException(); }
            public override bool Equals(object? obj) { if (obj == null) { throw new ArgumentNullException(nameof(obj)); } return true; }
            ~Thrower#() { throw new InvalidOperationException(); }
            public static bool operator ==(Thrower# l, Thrower# r) => throw new NotImplementedException();
            public static bool operator !=(Thrower# l, Thrower# r) => throw new NotImplementedException();
            public static implicit operator int(Thrower# t) => throw new NotSupportedException();
        }

        private sealed class Disp# : IDisposable
        {
            public void Dispose() { throw new ObjectDisposedException("x"); }
        }

        private sealed class Eq# : IEquatable<Eq#>
        {
            public bool Equals(Eq#? other) => throw new NotImplementedException();
            public override bool Equals(object? obj) => false;
            public override int GetHashCode() => 0;
        }

        private sealed class Async# : IAsyncDisposable
        {
            public ValueTask DisposeAsync() => throw new NotSupportedException();
        }

        private sealed class Guarded#
        {
            public override string ToString() { try { return "x"; } catch (Exception) { throw; } }
            public override int GetHashCode() { Action a = () => throw new Exception(); return a.GetHashCode(); }
            public override bool Equals(object? obj) => false;
        }
        """,
        """
        public string A#() => "member literal";
        public string B#() => "member literal";
        public string C#() => "member literal";
        private const string K# = "const literal";
        public string D#() => K# + "const literal" + "const literal";
        public string E#() => $"interpolated literal";
        public string F#() => @"verbatim literal";
        public string G#() => @"verbatim literal";
        public string H#() => "verbatim literal";
        """,
        """
        private int _field#;
        private string? _str#;
        private DateTime _dt#;

        public void Set#(int value) { if (_field# != value) { _field# = value; } }
        public int Prop# { get => _field#; set { if (_field# != value) { _field# = value; } } }
        public void Reverse#(int value) { if (value != _field#) { _field# = value; } }
        public void Double#(int value) { if (_field# != value) { _field# = value; Touch#(); } }
        public void Text#(string value) { if (_str# != value) { _str# = value; } }
        public void When#(DateTime value) { if (_dt# != value) { _dt# = value; } }
        public void Notified#(int value) { if (_field# != value) _field# = value; else Touch#(); }
        private void Touch#() { }
        """,
        """
        private const int Limit# = 3;

        public int Zero#() => 0;
        public string Name#() { return "name"; }
        public bool Yes#() => true;
        public static int Static#() => 42;
        public int Prop# => 3;
        public int Block#() { return 5; }
        public int Param#(int x) => 1;
        public int Generic#<T>() => 1;
        public int Both#() { var x = 1; return 1; }
        public double Dbl#() => 1.5;
        public char Ch#() => 'c';
        public int Neg#() => -1;
        public DayOfWeek Day#() => DayOfWeek.Monday;
        public int Computed#() => 1 + 2;
        public int Const#() => Limit#;
        public int Opt#(int x = 1) => 1;
        public async Task<int> Async#() => 1;
        public Task<int> Done#() => Task.FromResult(1);
        public int Value# { get { return 7; } }
        public string Text# => "x";
        public string? Null#() => null;
        """,
        """
        public int Optional#(int first#, string text# = "x", bool flag# = false) => first# + text#.Length;
        public int Calls#() => Optional#(5, "x", false);
        public int Partial#() => Optional#(5, "y", false);
        public int Named#() => Optional#(5, flag#: false);
        public int Mid#() => Optional#(1, "x");

        public class Pair# { public Pair#(int x, int y = 0) { } public Pair#() : this(1, 0) { } }

        public class Child# : Pair# { public Child#() : base(1, 0) { } }

        public void NullDefault#(string? t = null) { }
        public void EnumDefault#(DayOfWeek d = DayOfWeek.Sunday) { }
        public void TokenDefault#(CancellationToken t = default) { }
        public void StructDefault#(TimeSpan t = default) { }
        public void DoubleDefault#(double d = 1.0) { }
        public void StringDefault#(string t = "a") { }

        public void UseDefaults#()
        {
            NullDefault#(null);
            EnumDefault#(DayOfWeek.Sunday);
            TokenDefault#(default);
            TokenDefault#(CancellationToken.None);
            StructDefault#(default);
            DoubleDefault#(1);
            DoubleDefault#(1.0);
            StringDefault#("a");
            _ = new Pair#(1, 0);
        }
        """,
        """
        private interface IFirst# { }
        private interface ISecond# : IFirst# { }
        private sealed class Both# : IFirst#, ISecond# { }
        private class Parent# : IFirst# { }
        private sealed class Child# : Parent#, IFirst# { }
        private sealed class Fine# : IFirst# { }
        private interface IGeneric#<T> { }
        private interface IGeneric2#<T> : IGeneric#<T> { }
        private sealed class GenericBoth#<T> : IGeneric#<T>, IGeneric2#<T> { }
        private sealed class Disposable# : IDisposable { public void Dispose() { } }
        private struct Value# : IFirst#, ISecond# { }
        private sealed class Spaced# :
            IFirst#, // comment
            ISecond#
        {
        }
        """,
        """
        public class NoConstructors# : Exception { }
        public class OnlyMessage# : Exception { public OnlyMessage#(string message) : base(message) { } }
        public class Full# : Exception
        {
            public Full#() { }
            public Full#(string message) : base(message) { }
            public Full#(string message, Exception inner) : base(message, inner) { }
        }

        [Serializable]
        public class Legacy# : Exception
        {
            public Legacy#() { }

            protected Legacy#(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
                : base(info, context) { }
        }

        public class WithData# : Exception
        {
            public override void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
            {
                base.GetObjectData(info, context);
            }
        }

        public sealed class SealedArgument# : ArgumentException { }
        public class GenericException#<T> : Exception { }
        public abstract class AbstractException# : Exception { protected AbstractException#() { } }
        public class PrimaryException#(string message) : Exception(message) { }
        private class PrivateException# : InvalidOperationException { }
        """,
        """
        private sealed class Leaf#
        {
            protected int _p#;
            protected void Do#() { }
            protected internal int Q#;
            protected int Prop# { get; set; }
            protected event EventHandler? Raised#;
            protected class Inner# { }
        }

        private class Base#
        {
            public virtual string Describe#() => "base";
        }

        private sealed class Sealed# : Base#
        {
            public sealed override string Describe#() => "x";
        }

        private class Open# : Base#
        {
            public sealed override string Describe#() => "y";
        }

        public partial class OnePart# { }

        public static partial class StaticPart# { public static int A#; }

        public partial class TwoParts# { public int A#; }

        public partial class TwoParts# { public int B#; }

        public partial class WithPartialMethod#
        {
            public partial int Calc#();

            public partial int Calc#() => 1;
        }

        private interface IDefault# { sealed void Go#() { } }

        public int Checked#(int v) => checked(v);
        public int Unchecked#(int v) { unchecked { return v; } }
        public int Arithmetic#(int v) => checked(v + 1);
        public int Cast#(long v) => checked((int)v);
        public int Calls#(string t) => checked(t.Length);
        public void Block#() { checked { var x = 1; _ = x; } }
        """,
        """
        public int Id#(int a, string s) => a + s.Length;
        public int Cond#(bool left, bool right) => left & right ? 1 : 0;
        public bool Both#(int v) => v > 0 & Check#(v);
        public bool Either#(int v) => v > 0 | Check#(v);
        public bool Plain#(bool x, bool y) => x & y;
        public bool Constants#(bool x) => x | true;
        public bool Guard#(string? t) => t != null & t!.Length > 0;
        public bool Reads#(string? t) => t == null | t.Length == 0;
        private bool Check#(int v) => v > 3;
        """,
        """
        public int Arithmetic#(int a, int b, int c) => a + b * c;
        public int Shifts#(int a, int b) => a << 1 + b;
        public int Bits#(int a, int b) => a | b & 3;
        public int Xor#(int a, int b) => a ^ b & 3;
        public int Mixed#(int a, int b) => a + b >> 2;
        public bool Logic#(bool a, bool b, bool c) => a || b && c;
        public bool Logic2#(bool a, bool b, bool c) => a && b || c;
        public string Coalesce#(string? a) => a ?? "x" + "y";
        public int Ternary#(bool a) => (a ? 1 : 2) + 3 * 4;
        public int Nested#(int a) => a > 1 ? a : a < 0 ? 1 : 2;
        public bool Parenthesized#(bool a, bool b, bool c) => (a || b) && c;
        """,
        """
        private struct Counter#
        {
            internal int Count { readonly get; private set; }

            internal void Increment() => Count++;
        }

        private readonly struct ReadonlyReader#
        {
            private readonly Counter# _counter;

            internal ReadonlyReader#(Counter# counter) => _counter = counter;

            internal int Count => _counter.Count;
        }
        """,
        """
        private struct Stepper#
        {
            private int _steps;

            internal void Step() => _steps++;
        }

        private readonly struct StepHolder#
        {
            private readonly Stepper# _value;

            internal StepHolder#(Stepper# value) => _value = value;

            internal void Run() => _value.Step();
        }
        """,
        """
        private struct Gauge#
        {
            internal int Level;
        }

        private sealed class Probe#
        {
            private readonly Gauge# _first;
            private readonly Gauge# _second;

            internal Probe#(Gauge# first, Gauge# second)
            {
                _first = first;
                _second = second;
            }

            internal int Read()
            {
                var copy = _first;
                return copy.Level + _second.Level;
            }
        }
        """,
        """
        private static readonly float[] Table# = new float[] { 0F, 1F };

        internal static ReadOnlySpan<float> Values# => Table#;
        """,
        """
        private ref struct View#
        {
            private readonly ReadOnlySpan<int> _window;

            public View#(ReadOnlySpan<int> window) => _window = window;

            public ReadOnlySpan<int> Window => _window;
        }
        """,
        """
        private struct Tally#
        {
            internal int Count;

            internal readonly int Peek() => Count;

            internal void Increment() => Count++;
        }

        private readonly ref struct TallyView#(ref Tally# tally)
        {
            private readonly ref Tally# _tally = ref tally;

            internal void Increment() => _tally.Increment();

            internal Tally# Snapshot() => _tally;
        }

        private ref struct TallyPair#
        {
            internal readonly ref Tally# First, Second;
            private readonly ref readonly Tally# _copied;
            private readonly ref readonly Tally# _peeked;

            internal TallyPair#(ref Tally# first, ref Tally# second)
            {
                First = ref first;
                Second = ref second;
                _copied = ref first;
                _peeked = ref second;
            }

            internal int Touch()
            {
                First.Increment();
                Second.Increment();
                _copied.Increment();
                return _peeked.Peek();
            }
        }
        """,
        """
        public class StaticWithProtectedMember#
        {
            protected static int Shared#;

            public static int Get#() => Shared#;
        }

        public class StaticWithProtectedType#
        {
            protected class Inner# { }

            public static int Value#;
        }

        public class StaticWithProtectedMethod#
        {
            protected static void Hook#() { }

            public static int Other#;
        }

        public sealed class SealedUtility#
        {
            public static int Value#;

            public static void Run#() { }
        }
        """,
        """
        public static int Answer#() => 42;
        public static int Triple#() => Answer#() * 3;
        public string Label#() => "fixed";
        public string Shout#() => Label#().ToUpperInvariant();
        public int Echo#(int value) => 1;
        public int Twice#() { return 2; }
        public int Machine#() => Environment.ProcessorCount * 0 + 7;
        private readonly int _seed#;
        public int Seed#() => _seed#;
        """,
        """
        public partial class Split#
        {
            public int A#;
        }

        partial class Split#
        {
            public int B#;
        }

        internal partial struct Pair#
        {
            public int A#;
        }

        partial struct Pair#
        {
            public int B#;
        }

        partial class Hidden#
        {
            public int A#;
        }

        partial class Hidden#
        {
            public int B#;
        }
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
