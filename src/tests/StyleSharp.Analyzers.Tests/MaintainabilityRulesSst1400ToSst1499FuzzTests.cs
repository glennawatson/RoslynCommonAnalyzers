// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the maintainability analyzers SST1400 to SST1499 and their code fixes with generated programs.</summary>
public class MaintainabilityRulesSst1400ToSst1499FuzzTests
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
        int _implicit#;

        void Quiet#() { }

        class Nested# { int _inner#; void Go#() { } }
        """,
        """
        partial class Part# { }

        interface IPlain# { void Do#(); }

        enum Mode# { On, Off }

        delegate void Callback#(int value);

        record Rec#(int Id);

        struct Pair# { public int X; }

        const int Hidden# = 3;

        static int _shared#;

        readonly int _fixed# = 1;

        event EventHandler? Raised#;
        """,
        "static %() { }",
        """
        ##pragma warning disable CS0169
        private int _unused#;
        ##pragma warning restore CS0169

        ##if DEBUG
        public int DebugOnly# = 1;
        ##else
        public int DebugOnly# = 2;
        ##endif

        ##region Members
        public int InRegion# => 1;
        ##endregion
        """,
        """
        public int Exposed#;
        internal string Label# = "x";
        public readonly int Fixed# = 3;
        public static readonly int Frozen# = 4;
        public const int Constant# = 5;
        """,
        """
        public static int Counter#;
        public static string? Current#;
        public static readonly int[] Table# = { 1, 2, 3 };
        public static readonly List<string> Names# = new List<string>();
        public static readonly Dictionary<string, int> Map# = new Dictionary<string, int>();
        public static readonly HashSet<int> Set# = new HashSet<int>();
        public static readonly string[] Empty# = Array.Empty<string>();
        internal static int Internal#;
        private static int _hidden#;
        public static volatile int Flag#;
        public static readonly Queue<int> Queue# = new Queue<int>();
        public static readonly StringBuilder Builder# = new StringBuilder();
        public static readonly object Gate# = new object();
        public static int Prop# { get; set; }
        [ThreadStatic] public static int PerThread#;
        public static readonly System.Collections.Immutable.ImmutableArray<int> Frozen2# = System.Collections.Immutable.ImmutableArray<int>.Empty;
        """,
        """
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1051")]
        public int Unjustified#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1051", Justification = "<Pending>")]
        public int Pending#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1051", Justification = " ")]
        public int Blank#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1051", Justification = "")]
        public int Empty#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1051", Justification = null)]
        public int Null#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1051", Justification = "Mirrors the wire format.")]
        public int Justified#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1052")]
        private class Marked# { }
        """,
        """
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1051:Do not declare visible instance fields", Justification = "Wire.", Scope = "member", Target = "~F:Fuzz.%.Scoped#")]
        public int Scoped#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1051", Justification = "Wire.", Scope = "member", Target = "~M:Fuzz.%.Missing#")]
        public int Missing#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1051", Justification = "Wire.", Scope = "member", Target = "garbage")]
        public int Garbage#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1051", Justification = "Wire.", Scope = "type", Target = "~T:Fuzz.%")]
        public int TypeScope#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1051", Justification = "Wire.", Scope = "member", Target = "")]
        public int EmptyTarget#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1051", Justification = "Wire.", Scope = "member")]
        public int NoTarget#;

        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Safe.")]
        public int Unconditional#;
        """,
        """
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0051:Remove unused private members", Justification = "Kept.")]
        private int _kept#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "CA9999:Bogus", Justification = "Kept.")]
        private int _bogus#;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "SST1400:Modifier", Justification = "Kept.")]
        private int _own#;
        """,
        """
        private readonly int[] _numbers# =
        {
            1,
            2
        };

        private enum Color#
        {
            Red,
            Green
        }

        public List<string> Names# { get; } = new List<string>
        {
            "a",
            "b"
        };

        public object Anonymous# => new
        {
            Id = 1,
            Name = "x"
        };

        public Dictionary<int, string> Map# => new Dictionary<int, string>
        {
            [1] = "a",
            [2] = "b"
        };

        public int[] Commented# => new int[]
        {
            1, // one
            2 // two
        };

        public int[] Collection# => [
            1,
            2
        ];

        public int[][] Jagged# =
        {
            new[] { 1 },
            new[] { 2 }
        };

        public StringBuilder Builder#() => new StringBuilder
        {
            Capacity = 3,
            Length = 0
        };

        [Flags]
        public enum Options#
        {
            None = 0,
            A = 1,
            B = 2 // last
        }
        """,
        """
        private sealed class Hidden#
        {
            public int Value#;
            public string Name# { get; set; } = "";
            public Hidden#() { }
            public void Run#() { }
            public event EventHandler? Fired#;
            public int this[int i] => i;
            public class Inner# { }
            public static int Total#;
        }

        internal struct Packet# { public int Size#; public override string ToString() => "p"; }

        private record Rec#(int Id) { public string Label# { get; init; } = ""; }

        private class Outer# { public class Deep# { public int V; } }
        """,
        """
        private int _plain#;
        public int Plain# { get { return _plain#; } set { _plain# = value; } }

        private string _expr# = "";
        public string Expr# { get => _expr#; set => _expr# = value; }

        private int _getOnly#;
        public int GetOnly# => _getOnly#;

        private readonly List<int> _items# = new List<int>();
        public List<int> Items# { get { return _items#; } }

        private int _noMatch#;
        public int NoMatch# { get => _noMatch#; set => _noMatch# = value + 1; }

        private int _shared#;
        public int SharedA# => _shared#;
        public int SharedB# { get => _shared#; }

        private static int _staticValue#;
        public static int StaticValue# { get => _staticValue#; set => _staticValue# = value; }

        [Obsolete]
        private int _attr#;
        public int Attr# { get => _attr#; set => _attr# = value; }
        """,
        """
        private int _sink#;
        public int Sink# { set { _sink# = value; } }
        public int InitOnly# { init { _sink# = value; } }
        public int Both# { get => _sink#; set => _sink# = value; }
        public int Expression# { set => _sink# = value; }
        """,
        """
        public int Big#(int code)
        {
            switch (code)
            {
                case 0: return 0;
                case 1: return 1;
                case 2: return 2;
                case 3: return 3;
                case 4: return 4;
                case 5: return 5;
                case 6: return 6;
                case 7: return 7;
                case 8: return 8;
                case 9: return 9;
                case 10: return 10;
                case 11: return 11;
                case 12: return 12;
                case 13: return 13;
                case 14: return 14;
                case 15: return 15;
                case 16: return 16;
                case 17: return 17;
                case 18: return 18;
                case 19: return 19;
                case 20: return 20;
                case 21: return 21;
                case 22: return 22;
                case 23: return 23;
                case 24: return 24;
                case 25: return 25;
                case 26: return 26;
                case 27: return 27;
                case 28: return 28;
                case 29: return 29;
                case 30: return 30;
                case 31: return 31;
                default: return -1;
            }
        }

        public int Grouped#(int code)
        {
            switch (code)
            {
                case 0:
                case 1:
                case 2:
                case 3:
                    return 1;
                default:
                    return 0;
            }
        }
        """,
        """
        private sealed class Primary#(int start, string label)
        {
            public int Bump#() { start++; return start; }
            public void Relabel#() { label = "x"; }
            public int Read#() => start + label.Length;
            public void ByRef#() { Zero#(ref start); }
            public void ByOut#() { Fill#(out start); }
            private static void Zero#(ref int value) { value = 0; }
            private static void Fill#(out int value) { value = 1; }
        }

        private struct PrimaryStruct#(int start)
        {
            public void Bump#() { start++; }
            public int Get#() => start;
        }
        """,
        """
        private int _neverRead#;
        private int _writtenOnly#;
        private int _read# = 3;
        private const int HiddenConst# = 3;
        private static int _staticOnly#;
        private event EventHandler? NeverRaised#;
        private int UnusedProp# { get; set; }

        public void Write#() { _writtenOnly# = 1; _staticOnly# = 2; }

        public int Read#() => _read#;

        private void NeverCalled#() { }

        private void SelfCall#() { SelfCall#(); }

        private static int NeverUsedStatic#() => 1;
        """,
        """
        private int _nameOnly#;
        public string NameOf#() => nameof(_nameOnly#);

        private int Calc#(int x) => x;
        public Func<int, int> Group#() => Calc#;

        private int _nestedOnly#;

        public sealed class Peek#
        {
            public int Get#(% owner) => owner._nestedOnly#;
        }

        private int _viaLambda#;
        public Func<int> Lambda#() => () => _viaLambda#;

        private int _viaRef#;
        public void Ref#() { Bump#(ref _viaRef#); }
        private static void Bump#(ref int v) { v++; }

        private int _viaObject#;
        public object[] Init#() => new object[] { _viaObject# };

        private readonly int[] _arr# = new int[2];
        public void ArrWrite#() { _arr#[0] = 1; }
        """,
        """
        private class Level#A { }
        private class Level#B : Level#A { }
        private class Level#C : Level#B { }
        private class Level#D : Level#C { }
        private class Level#E : Level#D { }
        private class Level#F : Level#E { }
        private sealed class Level#G : Level#F { }
        private class Generic#Root<T> { }
        private class Generic#Child<T> : Generic#Root<T> { }
        """,
        """
        public string Where#([System.Runtime.CompilerServices.CallerMemberName] string? member = null) => member ?? "";
        public string Explicit#() => Where#("manual");
        public string Implicit#() => Where#();
        public string Passed#([System.Runtime.CompilerServices.CallerMemberName] string? member = null) => Where#(member);
        public string Named#() => Where#(member: "named");
        public int Line#([System.Runtime.CompilerServices.CallerLineNumber] int line = 0) => line;
        public int ExplicitLine#() => Line#(42);
        public string FilePath#([System.Runtime.CompilerServices.CallerFilePath] string file = "") => file;
        public string ExplicitFile#() => FilePath#("a.cs");
        public string Expression#([System.Runtime.CompilerServices.CallerArgumentExpression("count")] string? text = null, int count = 0) => text ?? "";
        public string ExplicitExpression#() => Expression#("x", 1);
        """,
        """
        [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
        public %(string text#, [System.Runtime.CompilerServices.CallerMemberName] string? who# = null) { }

        public static % Make#() => new %("x", "explicit");
        """,
        """
        public void Print#()
        {
            Console.WriteLine("x");
            Console.Write(1);
            Console.Error.WriteLine("e");
            Console.Out.Write("o");
            System.Console.WriteLine();
            System.Diagnostics.Debug.WriteLine("d");
        }
        """,
        """
        public DateTime Plain#() => new DateTime(2020, 1, 1);
        public DateTime Ticks#() => new DateTime(1234L);
        public DateTime Kind#() => new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        public DateTime Typed#() { DateTime value# = new(2020, 1, 1); return value#; }
        public DateTime Parts#(int y) => new DateTime(y, 1, 1, 0, 0, 0);
        public DateTime Empty#() => new DateTime();
        public DateTimeOffset Offset#() => new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero);
        """,
        """
        public void Unused#<T>() { }
        public T Used#<T>(T value) => value;
        public int Two#<TKey, TValue>(TKey key) => key?.GetHashCode() ?? 0;
        public void Local#() { void Inner#<T>() { } Inner#<int>(); }
        private sealed class Box#<T> { public int Value#; }
        private sealed class UsedBox#<T> { public T? Value#; }
        public int Constrained#<T>() where T : class => 0;
        public Func<T> Factory#<T>() => () => default!;
        public void OnlyConstraint#<T, U>() where T : IEnumerable<U> { }
        """,
        """
        public int ParenReturn#() { return (1); }
        public int ParenBody# => (1 + 2);
        public int ParenArg#(int v) => Math.Abs((v));
        public void ParenThrow#() { throw (new InvalidOperationException()); }
        public string ParenLiteral#() => ("x");
        public bool ParenCondition#(int v) { if ((v > 1)) { return true; } return false; }
        public int ParenLocal#(int v) { var r = (v); return (r); }
        """,
        """
        private struct Mutable#
        {
            private int _value;
            public int Value => _value;
            public int Get() => _value;
            public void Set(int v) { _value = v; }
            public int Twice() => _value * 2;
            public static int Zero => 0;
            public int Auto { get; }
            public int Both { get; set; }
            public int Compute() => Helper();
            private int Helper() => _value + 1;
            public override string ToString() => _value.ToString();
            public int Indexed(int i) => i;
            public int this[int i] => _value + i;
            public event EventHandler? Raised;
            public int Mutating() { _value++; return _value; }
            public int ViaAuto() => Auto + Both;
            public int ThisCopy() { var copy = this; return copy._value; }
        }

        private struct HoldsRef# { private List<int> _items; public int Count => _items.Count; public int First() => _items[0]; public void Add(int v) => _items.Add(v); }

        private readonly struct Frozen# { private readonly int _v; public Frozen#(int v) { _v = v; } public int Get() => _v; }

        private record struct RecStruct#(int A, int B) { public int Sum() => A + B; }
        """,
        """
        private int Unused#(int used, int ignored) => used;
        public int Caller#() => Unused#(1, 2);

        private static void StaticUnused#(string text) { }
        public void Calls#() { StaticUnused#("x"); }

        private sealed class Holder# { public Holder#(int ignored) { } }

        public int WithLocal#() { int Inner#(int x, int y) => x; return Inner#(1, 2); }

        private int Discarded#(int _) => 1;
        private int Referenced#(int p) { return nameof(p).Length; }
        private int WithEvent#(object sender, EventArgs e) => 1;
        public int UseAll#() => Discarded#(1) + Referenced#(1) + WithEvent#(this, EventArgs.Empty);
        """,
        """
        public void Throws#(string text) { if (text == null) throw new ArgumentNullException("text"); }
        public void Named#(string text) { throw new ArgumentException("bad", "text"); }
        public void OutOfRange#(int count) { if (count < 0) throw new ArgumentOutOfRangeException("count"); }
        public string Describe#(string name, int other) => other > 0 ? Describe#("other", 1) : name;
        public int Prop# { get; set; }
        public void Notify#(string propertyName) { }
        public void Raise#() { Notify#("Prop#"); }
        public void Miss#() { Notify#("NoSuchMember"); }
        """,
        """
        public int Early#(int value)
        {
            if (value > 3)
            {
                return 1;
            }
            else
            {
                value++;
            }

            return value;
        }

        public int Chain#(int value)
        {
            if (value > 3)
            {
                return 1;
            }
            else if (value > 1)
            {
                return 2;
            }
            else
            {
                return 3;
            }
        }

        public int TwoElses#(int value)
        {
            if (value > 3)
            {
                return 1;
            }
            else
            {
                var tmp# = value;
                value += tmp#;
            }

            if (value > 5)
            {
                return 2;
            }
            else
            {
                var tmp# = value;
                value += tmp#;
            }

            return value;
        }
        """,
        """
        public IEnumerable<int> Y#(int[] items)
        {
            foreach (var item in items)
            {
                yield return item;
                break;
            }
        }

        public int First#(IEnumerable<int> items)
        {
            foreach (var item in items)
            {
                return item;
            }

            return 0;
        }

        public int DoOnce#()
        {
            do
            {
                return 1;
            }
            while (true);
        }
        """,
        """
        public bool Same#(Valued# x, Valued# y) => x == y;
        public bool Diff#(Valued# x, Valued# y) => x != y;
        public bool NullCheck#(Valued# x) => x == null;
        public bool AsObject#(Valued# x, object y) => x == y;
        public bool InheritedSame#(Inherits# x, Inherits# y) => x == y;
        public bool WithOperator#(WithOp# x, WithOp# y) => x == y;
        public bool Text#(string x, string y) => x == y;

        public class Valued#
        {
            public int Id;
            public override bool Equals(object? obj) => obj is Valued# other && other.Id == Id;
            public override int GetHashCode() => Id;
        }

        public sealed class Inherits# : Valued# { }

        public class WithOp#
        {
            public override bool Equals(object? obj) => true;
            public override int GetHashCode() => 0;
            public static bool operator ==(WithOp# l, WithOp# r) => true;
            public static bool operator !=(WithOp# l, WithOp# r) => false;
        }
        """,
        """
        public abstract class NoAbstract# { public int Value# => 1; }
        public abstract class WithAbstract# { public abstract void Do#(); }
        public abstract class Inherits# : WithAbstract# { }
        public abstract class Resolved# : WithAbstract# { public override void Do#() { } }
        public abstract class Protected# { protected Protected#() { } }
        public abstract class Generic#<T> { }
        public abstract class Interfaced# : IDisposable { public void Dispose() { } }
        public abstract class AbstractInterface# : IComparable { public abstract int CompareTo(object? obj); }
        public abstract class AbstractProperty# { public abstract int Size# { get; } }
        public abstract class AbstractEvent# { public abstract event EventHandler? Raised#; }
        public abstract class Empty# { }
        public abstract partial class Split# { public int A#; }
        public abstract partial class Split# { public abstract void M#(); }
        """,
        """
        public class OnlyStatic# { public static int Value# = 1; public static void Do#() { } }
        public class StaticWithConst# { public const int Value# = 1; public static int Get#() => 1; }
        public class StaticNested# { public sealed class Child# { } public static int X#; }
        public class StaticCtor# { static StaticCtor#() { } public static int Value#; }
        public class Instance# { public int Value#; public static int Get#() => 1; }
        public class PrivateCtor# { private PrivateCtor#() { } public static int V#; }
        public class Empty# { }
        public partial class PartialStatic# { public static int A#; }
        public partial class PartialStatic# { public static int B#; }
        public class Util# { public static int Go#() => 1; }
        public abstract class AbstractPublic# { public AbstractPublic#() { } }
        public abstract class AbstractInternal# { internal AbstractInternal#() { } }
        public abstract class AbstractProtected# { protected AbstractProtected#() { } }
        public abstract class AbstractTwo# { public AbstractTwo#() { } public AbstractTwo#(int x) { } }
        """,
        """
        public class Generic#<T> { public static int Count#; public static T? Value#; public static void Hello#() { } public static void Make#<U>() { } public static int Plain#() => 1; }
        public class GenericHidden#<T> { protected static int Hidden#; internal static int Internal#; private static int Priv#; }
        public class GenericNested#<T> { public static class Holder { } public class Inner { } public static int Plain#() => 1; public static T Echo#(T v) => v; public const int C# = 1; }
        public class GenericConstraint#<T> where T : class { public static void Check#<U>(U value) where U : T { } }
        """,
        """
        public int Branchy#(int v, string? t, int[] items)
        {
            var total = 0;
            if (v > 0) { total++; }
            if (v > 1) { total++; }
            if (v > 2) { total++; }
            if (v > 3) { total++; }
            if (v > 4) { total++; }
            if (v > 5) { total++; }
            if (v > 6) { total++; }
            if (v > 7) { total++; }
            if (v > 8) { total++; }
            if (v > 9) { total++; }
            if (v > 10) { total++; }
            foreach (var item in items)
            {
                if (item > 0 && item < 10 || item == 20)
                {
                    total += item;
                }
            }

            while (total > 100)
            {
                total--;
            }

            return total > 5 ? total : t?.Length ?? 0;
        }

        public int Nested#(int[][] grid)
        {
            var sum = 0;
            for (var i = 0; i < grid.Length; i++)
            {
                for (var j = 0; j < grid[i].Length; j++)
                {
                    if (grid[i][j] > 0)
                    {
                        if (grid[i][j] > 10)
                        {
                            sum += grid[i][j];
                        }
                        else
                        {
                            sum -= grid[i][j];
                        }
                    }
                }
            }

            return sum;
        }
        """,
        """
        public bool Many# => _x# > 0 && _y# > 0 || _x# < 0 && _y# < 0 || _x# == _y# && _x# != 3 || _x# > 9 && _y# > 9 || _x# < 5 && _y# < 5 || _x# == 1 && _y# == 2;
        private int _x#;
        private int _y#;

        public %(long wide#)
        {
            if (wide# > 0) { _x# = 1; }
            if (wide# > 1) { _x# = 2; }
            if (wide# > 2) { _x# = 3; }
            if (wide# > 3) { _x# = 4; }
            if (wide# > 4) { _x# = 5; }
            if (wide# > 5) { _x# = 6; }
            if (wide# > 6) { _x# = 7; }
            if (wide# > 7) { _x# = 8; }
            if (wide# > 8) { _x# = 9; }
            if (wide# > 9) { _x# = 10; }
            if (wide# > 10 && wide# < 20) { _y# = 1; }
        }

        public static % operator *(% l, % r)
        {
            if (l._x# > 0 && r._x# > 0) { return l; }
            if (l._x# < 0 || r._x# < 0) { return r; }
            return l;
        }
        """,
        """
        public int Lambdas#(int[] items)
        {
            Func<int, int> f = x => x > 0 ? x > 5 ? x > 10 ? 3 : 2 : 1 : 0;
            int Local(int y)
            {
                if (y > 1) { if (y > 2) { if (y > 3) { return 4; } } }
                return 0;
            }

            var total = 0;
            foreach (var item in items)
            {
                total += f(item) + Local(item);
            }

            return total switch { 0 => 1, 1 => 2, 2 => 3, 3 => 4, _ => 5 };
        }
        """,
        """
        public string Dup#(int v) => v == 1 ? "x" : v == 1 ? "y" : "z";
        public int Same#(bool f) => f ? 1 : 1;
        public string Pattern#(object o) => o switch { int n when n > 1 => "a", int n when n > 1 => "b", _ => "c" };
        public string Arms#(int v) => v switch { 1 => "x", 2 => "x", _ => "y" };
        public int Blocks#(int v)
        {
            if (v > 1)
            {
                return 1;
            }
            else
            {
                return 1;
            }
        }
        """,
        """
        public double Avg#(int total, int count) => total / count;
        public double Prop# => 5 / 2;
        public float Half#(int v) => v / 2;
        public decimal Pct#(int v) { return v / 100; }
        public double Arg#() => Math.Sqrt(1 / 4);
        public double Fine#(int total, int count) => (double)total / count;
        public double Mod#(int total) => total %% 3 / 2;
        """,
        """
        public bool Always#(List<int> l) => l.Count >= 0;
        public bool Never#(List<int> l) => l.Count < 0;
        public bool Length#(string t) => t.Length >= 0;
        public bool Linq#(IEnumerable<int> e) => e.Count() >= 0;
        public bool Reversed#(int[] xs) => 0 > xs.Length;
        public bool Negative#(int[] xs) => xs.Length > -1;
        public bool Equal#(int[] xs) => xs.Length == -1;
        public bool Fine#(int[] xs) => xs.Length <= 0;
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
