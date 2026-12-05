// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the maintainability analyzers and code fixes of batch 05 (SST1205 and SST1400 to SST1499).</summary>
public class MaintainabilityRulesSst1205ToSst1499FuzzTests
{
    /// <summary>The analyzers and code fixes of this category in the batch.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst1205PartialElementAccessAnalyzer),
            typeof(Sst1400AccessModifierAnalyzer),
            typeof(FileTypeNamespaceAnalyzer),
            typeof(PrecedenceAnalyzer),
            typeof(RedundantParenthesesAnalyzer),
            typeof(RedundantModifierAnalyzer),
            typeof(Sst1416NoPublicOnInternalTypeAnalyzer),
            typeof(Sst1418NullCoalescingPrecedenceAnalyzer),
            typeof(Sst1420TrivialAutoPropertyAnalyzer),
            typeof(Sst1424FieldShouldBeReadonlyAnalyzer),
            typeof(Sst1426PragmaWarningDisableAnalyzer),
            typeof(ExceptionHandlingAnalyzer),
            typeof(Sst1440PrivateMemberUsageAnalyzer),
            typeof(Sst1445UnnecessaryUsingDirectiveAnalyzer),
            typeof(Sst1448CallerInfoArgumentAnalyzer),
            typeof(Sst1463NameofLiteralAnalyzer),
            typeof(Sst1464UnwrapElseAfterJumpAnalyzer),
            typeof(Sst1466RemoveCaseBesideDefaultAnalyzer),
            typeof(Sst1467UseForeachOverManualEnumeratorAnalyzer),
            typeof(Sst1470RemoveRethrowOnlyCatchAnalyzer),
            typeof(Sst1473FloatingPointEqualityAnalyzer),
            typeof(Sst1479MeaninglessCountComparisonAnalyzer),
            typeof(Sst1480ExceptionNeverThrownAnalyzer),
            typeof(Sst1481RedundantBitwiseOperationAnalyzer),
            typeof(ExceptionConstructorAnalyzer),
            typeof(Sst1490RedundantBaseListEntryAnalyzer),
            typeof(Sst1491RedundantModifierAnalyzer),
            typeof(Sst1492SelfAssignmentGuardAnalyzer),
            typeof(Sst1493MethodReturnsConstantAnalyzer),
            typeof(Sst1494RedundantDefaultArgumentAnalyzer),
            typeof(Sst1496AbstractTypeWithoutAbstractMembersAnalyzer),
            typeof(Sst1497UnusedLocalAnalyzer),
            typeof(Sst1498PrivateMemberUsedOnlyByNestedTypeAnalyzer),
            typeof(Sst1499MutableStaticFieldAnalyzer),
        ],
        [
            typeof(PrecedenceCodeFixProvider),
            typeof(PreserveStackTraceCodeFixProvider),
            typeof(RedundantParenthesesCodeFixProvider),
            typeof(RemoveModifierCodeFixProvider),
            typeof(Sst1400AccessModifierCodeFixProvider),
            typeof(Sst1402MoveTypeToFileCodeFixProvider),
            typeof(Sst1416NoPublicOnInternalTypeCodeFixProvider),
            typeof(Sst1420TrivialAutoPropertyCodeFixProvider),
            typeof(Sst1424FieldShouldBeReadonlyCodeFixProvider),
            typeof(Sst1426PragmaWarningDisableCodeFixProvider),
            typeof(Sst1440PrivateMemberUsageCodeFixProvider),
            typeof(Sst1445UnnecessaryUsingDirectiveCodeFixProvider),
            typeof(Sst1448CallerInfoArgumentCodeFixProvider),
            typeof(Sst1463NameofLiteralCodeFixProvider),
            typeof(Sst1464UnwrapElseAfterJumpCodeFixProvider),
            typeof(Sst1466RemoveCaseBesideDefaultCodeFixProvider),
            typeof(Sst1467UseForeachOverManualEnumeratorCodeFixProvider),
            typeof(Sst1470RemoveRethrowOnlyCatchCodeFixProvider),
            typeof(Sst1473FloatingPointEqualityCodeFixProvider),
            typeof(Sst1479MeaninglessCountComparisonCodeFixProvider),
            typeof(Sst1480ExceptionNeverThrownCodeFixProvider),
            typeof(Sst1481RedundantBitwiseOperationCodeFixProvider),
            typeof(Sst1488ExceptionStandardConstructorsCodeFixProvider),
            typeof(Sst1490RedundantBaseListEntryCodeFixProvider),
            typeof(Sst1491RedundantModifierCodeFixProvider),
            typeof(Sst1492SelfAssignmentGuardCodeFixProvider),
            typeof(Sst1493MethodReturnsConstantCodeFixProvider),
            typeof(Sst1494RedundantDefaultArgumentCodeFixProvider),
            typeof(Sst1496AbstractTypeWithoutAbstractMembersCodeFixProvider),
            typeof(Sst1497UnusedLocalCodeFixProvider),
            typeof(Sst1498PrivateMemberUsedOnlyByNestedTypeCodeFixProvider),
            typeof(Sst1499MutableStaticFieldCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1205 and SST1400 to SST1499.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        ##pragma warning disable SST1309
        private int field#;
        ##pragma warning restore SST1309
        """,
        """
        ##pragma warning disable CS0169
        private int _unusedPragma#;
        ##pragma warning restore CS0169

        ##pragma warning disable CS0649, CS0169
        private string _other#;
        ##pragma warning restore CS0649, CS0169
        """,
        """
        ##pragma warning disable
        public int Quiet#() => 1;
        ##pragma warning restore
        """,
        """
        public int Modulo#(int a, int b, int c) => a + b %% c;
        public int Remainder#(int a, int b) => a %% b * 2;
        """,
        """
        int _implicitPrivate#;
        void Hidden#() { }
        static int Counter#;
        const int Constant# = 1;
        """,
        """
        class ImplicitNested# { int Field; }
        struct ImplicitStruct# { int Field; }
        enum ImplicitEnum# { A, B }
        interface IImplicit# { void Run(); }
        """,
        """
        event EventHandler? Changed#;
        int Property# { get; set; }
        """,
        """
        public partial class Split# { public int A#; }

        partial class Split# { public int B#; }
        """,
        """
        public sealed class First# { }
        public sealed class Second# { }
        public struct Third# { }
        """,
        """
        public int Mixed#(int a, int b, int c) => a + b * c;
        public int Shifted#(int a, int b) => a << b + 1;
        public int Masked#(int a, int b) => a & b | 3;
        public int Clean#(int a, int b, int c) => a + (b * c);
        public int Division#(int a, int b, int c) => a - b / c + 1;
        """,
        """
        public bool Logical#(bool a, bool b, bool c) => a || b && c;
        public bool Grouped#(bool a, bool b, bool c) => a || (b && c);
        public int Chain#(int a) => a > 3 ? 1 : a > 1 ? 2 : 3;
        public string Nested#(bool a) => a ? "x" : "y" + "z";
        """,
        """
        public int Coalesce#(int? a, int b, int c) => a ?? b + c;
        public int GroupedCoalesce#(int? a, int b) => (a ?? b) + 1;
        public string Text#(string? a, string b) => a ?? "" + b;
        public int Chained#(int? a, int? b, int c) => a ?? b ?? c;
        """,
        """
        public Action Create#() => delegate() { };
        public Action Plain#() => delegate { };
        public Func<int, int> Typed#() => delegate(int x) { return x; };
        public Func<int> Returning#() => delegate() { return 1; };
        """,
        """
        public sealed class MarkerAttribute# : Attribute { public MarkerAttribute#() { } public MarkerAttribute#(string name) { } }

        [MarkerAttribute#()]
        public void Marked#() { }

        [MarkerAttribute#("named")]
        public void Named#() { }

        [Obsolete()]
        public void Old#() { }
        """,
        """
        [Obsolete("use something else")]
        public int Legacy#() => 1;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Category", "Id")]
        public int Suppressed#() => 1;
        """,
        """
        public sealed partial class Redundant# { public sealed override string ToString() => "x"; public int Identity#(int value) => checked(value); }
        """,
        """
        public sealed class SealedWorker# { protected void Run#() { } protected int _value#; }
        public sealed class SealedInternal# { protected internal int Value#; private protected int Other#; }
        public class OpenWorker# { protected virtual void Run#() { } protected int _value#; }
        """,
        """
        internal class InternalType# { public void Run#() { } public int Value#; }
        private sealed class PrivateType# { public int Value#; public static void Make#() { } }
        internal sealed class InternalNested# { public sealed class Inner# { public int Item#; } }
        """,
        """
        private int _value# = 5;
        public int Value# { get => _value#; set => _value# = value; }
        """,
        """
        private string _name# = "";
        public string Name# { get { return _name#; } set { _name# = value; } }
        """,
        """
        private int _read#;
        public int Read# => _read#;
        private int _guarded#;
        public int Guarded# { get => _guarded#; set => _guarded# = value > 0 ? value : 0; }
        """,
        """
        public sealed class Settings# { private int _value#; private int _other#; public Settings#(int value) { _value# = value; _other# = value; } public int Get#() => _value# + _other#; }
        """,
        """
        public sealed class Mutable# { private int _count#; public void Bump#() { _count#++; } private int _once#; public Mutable#() { _once# = 1; } public int Once#() => _once#; }
        """,
        """
        public struct Boxed# { private int _field#; public void Set#(int value) { _field# = value; } public Boxed#(int value) { _field# = value; } }
        """,
        """
        private void Unused#() { }
        private int _unusedField#;
        private const int UnusedConstant# = 1;
        private string UnusedProperty# { get; set; } = "";
        public int Run#() => 1;
        """,
        """
        private int _used#;
        private void Helper#() { }
        public int Read#() { Helper#(); return _used#; }
        private static int Static#() => 1;
        public int CallStatic#() => Static#();
        """,
        """
        public void Log#(string message, [System.Runtime.CompilerServices.CallerMemberName] string caller = "") { }
        public void Use#() => Log#("text", "Use#");
        public void Omit#() => Log#("text");
        public void Named#() => Log#("text", caller: "Named#");
        public void Mismatch#() => Log#("text", "other");
        """,
        """
        public int Count# { get; set; }
        public void Raise#(string propertyName) { }
        public void Notify#() => Raise#("Count#");
        public void NotifyOther#() => Raise#("Unrelated");
        """,
        """
        public void Guard#(string value#)
        {
            if (value# == null)
            {
                throw new ArgumentNullException("value#");
            }
        }
        """,
        """
        public int Unwrap#(int value)
        {
            if (value > 0)
            {
                return 1;
            }
            else
            {
                return 2;
            }
        }
        """,
        """
        public int UnwrapThrow#(string? text)
        {
            if (text is null)
            {
                throw new ArgumentNullException(nameof(text));
            }
            else if (text.Length > 3)
            {
                return 3;
            }
            else
            {
                return text.Length;
            }
        }
        """,
        """
        public int Besides#(int value)
        {
            switch (value)
            {
                case 0:
                    return 1;
                case 1:
                default:
                    return 0;
            }
        }
        """,
        """
        public int BesidesGroup#(int value)
        {
            switch (value)
            {
                case 0:
                case 1:
                case 2:
                default:
                    return value;
            }
        }
        """,
        """
        public int Manual#(List<int> values)
        {
            var total = 0;
            var e = values.GetEnumerator();
            while (e.MoveNext())
            {
                var value = e.Current;
                total += value;
            }

            return total;
        }
        """,
        """
        public void RethrowOnly#()
        {
            try
            {
                Console.WriteLine("work");
            }
            catch
            {
                throw;
            }
        }

        public void RethrowTyped#()
        {
            try
            {
                Console.WriteLine("work");
            }
            catch (IOException)
            {
                throw;
            }
            catch (Exception)
            {
                Console.WriteLine("other");
            }
        }
        """,
        """
        public void ThrowEx#(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Preserve#(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public void Wrap#(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("wrapped", ex);
            }
        }
        """,
        """
        public bool Same#(double left, double right) => left == right;
        public bool Different#(float left, float right) => left != right;
        public bool Missing#(double value) => value == double.NaN;
        public bool Close#(double left, double right) => Math.Abs(left - right) < 0.001;
        public bool Exact#(decimal left, decimal right) => left == right;
        """,
        """
        public bool Any#(List<int> items) => items.Count >= 0;
        public bool Never#(List<int> items) => items.Count < 0;
        public bool ArrayAny#(int[] items) => items.Length >= 0;
        public bool Linq#(IEnumerable<int> items) => items.Count() >= 0;
        public bool Real#(List<int> items) => items.Count > 0;
        public bool Unsigned#(uint value) => value >= 0;
        """,
        """
        public void Validate#(string value)
        {
            if (value is null)
            {
                new ArgumentNullException(nameof(value));
            }
        }

        public void Lost#()
        {
            new InvalidOperationException("never thrown");
        }

        public void Kept#(string value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }
        }
        """,
        """
        public int Or#(int value) => value | 0;
        public int And#(int value) => value & 0;
        public int Xor#(int value) => value ^ 0;
        public int AllBits#(int value) => value & -1;
        public int Self#(int value) => value | value;
        public long Wide#(long value) => value | 0L;
        public int Real#(int value) => value | 4;
        """,
        """
        public class WidgetException# : Exception { }
        public sealed class PartialException# : Exception { public PartialException#() { } public PartialException#(string message) : base(message) { } }
        public sealed class FullException# : Exception
        {
            public FullException#() { }
            public FullException#(string message) : base(message) { }
            public FullException#(string message, Exception inner) : base(message, inner) { }
        }
        """,
        """
        public interface IBase# { }
        public interface IDerived# : IBase# { }
        public sealed class Item# : IDerived#, IBase# { }
        public sealed class Plain# : object { }
        public enum Kind# : int { A, B }
        """,
        """
        public interface IService# { public abstract void Run#(); virtual int Fallback#() => 0; }
        public interface IPlain# { void Run#(); int Value# { get; } }
        """,
        """
        public sealed class Counter#
        {
            public int Value { get; set; }

            public void SetValue(int value)
            {
                if (Value != value)
                {
                    Value = value;
                }
            }
        }
        """,
        """
        public sealed class FieldGuard#
        {
            private string _name = "";

            public void Rename(string name)
            {
                if (_name != name)
                {
                    _name = name;
                }
            }

            public void Other(string name)
            {
                if (_name != name)
                {
                    _name = name;
                    Console.WriteLine(name);
                }
            }
        }
        """,
        """
        private static int Limit#() => 5;
        private static string Name#() { return "name"; }
        public int Twice#() => Limit#() * 2;
        public string Greeting#() => Name#() + "!";
        public static bool Flag#() => true;
        """,
        """
        public void Configure#(string name, int size = 8, bool cache = true) { }
        public void Use#() => Configure#("orders", 8, true);
        public void Named#() => Configure#("orders", size: 8);
        public void Partial#() => Configure#("orders", 4, true);
        public void Defaults#() => Configure#("orders");
        """,
        """
        public abstract class Helper# { public int Add(int left, int right) => left + right; }
        public abstract class Template# { public abstract int Run(); }
        public abstract class Hook# { public virtual void Run() { } }
        """,
        """
        public sealed class Parser#
        {
            private static int Double(int value) => value * 2;
            private int _state;

            public sealed class Cursor
            {
                public int Advance(int value) => Double(value);
            }

            public sealed class Peek
            {
                public int State(Parser# owner) => owner._state;
            }
        }
        """,
        """
        public static int Timeout# = 30;
        public static List<int> Shared# = new();
        internal static readonly int[] Table# = { 1, 2 };
        public static string? Name#;
        private static int _count#;
        public static readonly string Constant# = "x";
        """,
        """
        public int Compute#() => 1;
        public void RunLocal#()
        {
            var result = Compute#();
            var (left, right) = (1, 2);
            int.TryParse("1", out var parsed);
        }
        """,
    ];

    /// <summary>Statements aimed at SST1205 and SST1400 to SST1499.</summary>
    private static readonly string[] Statements =
    [
        "a = a + 2 * 3;",
        "a = a + 7 %% 3;",
        "a = a %% 3 * 2 + xs.Length %% 2;",
        "var rest# = a - xs.Length %% 2 == 0;",
        """
        ##pragma warning disable CS0168
        int shadow#;
        ##pragma warning restore CS0168
        """,
        """
        ##pragma warning disable
        var quiet# = a + 1;
        ##pragma warning restore
        """,
        """
        ##pragma warning disable CS0168, CS0219
        int one#;
        int two# = 1;
        ##pragma warning restore CS0168, CS0219
        """,
        "a = a - xs.Length / 2 + 1;",
        "a = a << 2 + 1;",
        "a = a & 3 | 4;",
        "a = a + (2 * 3);",
        "var cond# = a > 1 || a < 0 && a == 5;",
        "var grouped# = (a > 1 || a < 0) && a == 5;",
        "a = a > 3 ? 1 : a > 1 ? 2 : 3;",
        "var pick# = a > 1 ? \"x\" : \"y\" + s;",
        """
        int? maybe# = a;
        a = maybe# ?? a + 1;
        """,
        """
        int? maybe# = a;
        a = (maybe# ?? 1) + 1;
        """,
        "var joined# = s ?? \"\" + s;",
        """
        try
        {
            a++;
        }
        catch (Exception ex#)
        {
            throw ex#;
        }
        """,
        """
        try
        {
            a++;
        }
        catch
        {
            throw;
        }
        """,
        """
        try
        {
            a++;
        }
        catch (Exception ex#)
        {
            Console.WriteLine(ex#.Message);
            throw;
        }
        finally
        {
            a--;
        }
        """,
        """
        foreach (var x# in xs)
        {
            if (x# > 1)
            {
                continue;
            }
            else
            {
                a += x#;
            }
        }
        """,
        """
        foreach (var x# in xs)
        {
            if (x# > 1)
            {
                break;
            }
            else if (x# > 0)
            {
                a++;
            }
            else
            {
                a--;
            }
        }
        """,
        """
        if (s == null)
        {
            throw new ArgumentNullException(nameof(s));
        }
        else
        {
            a++;
        }
        """,
        """
        switch (a)
        {
            case 0:
                a = 1;
                break;
            case 1:
            default:
                a = 0;
                break;
        }
        """,
        """
        var list# = new List<int>(xs);
        var e# = list#.GetEnumerator();
        var total# = 0;
        while (e#.MoveNext())
        {
            total# += e#.Current;
        }

        a += total#;
        """,
        """
        var en# = ((IEnumerable<int>)xs).GetEnumerator();
        while (en#.MoveNext())
        {
            a += en#.Current;
        }
        """,
        """
        using (var en# = ((IEnumerable<int>)xs).GetEnumerator())
        {
            while (en#.MoveNext())
            {
                a += en#.Current;
            }
        }
        """,
        """
        var d# = (double)a;
        if (d# == 0.5)
        {
            a++;
        }
        """,
        """
        var f# = (float)a;
        a += f# != 1.5f ? 1 : 0;
        """,
        "var always# = xs.Length >= 0;",
        "var never# = xs.Length < 0;",
        "var count# = xs.Count() >= 0;",
        """
        var list# = new List<int>();
        var empty# = list#.Count >= 0;
        a += empty# ? 1 : 0;
        """,
        "new ArgumentNullException(nameof(s));",
        "new InvalidOperationException(\"never thrown\");",
        """
        var thrown# = new Exception("unused");
        """,
        "a = a | 0;",
        "a = a & 0;",
        "a = a ^ 0;",
        "a = a & -1;",
        "a = a | a;",
        "a = a | 4;",
        "var unused# = a + 1;",
        "var called# = Math.Max(a, 1);",
        "int declared#;",
        """
        var assignedOnly# = 1;
        assignedOnly# = 2;
        """,
        "var (p#, q#) = (1, 2);",
        "int.TryParse(s, out var parsed#);",
        """
        foreach (var unusedItem# in xs)
        {
            a++;
        }
        """,
        "_ = a + 1;",
        """
        void Local#(string name, int size = 8)
        {
            a += size;
        }

        Local#("x", 8);
        Local#("x", size: 8);
        Local#("x");
        """,
        """
        Action act# = delegate() { a++; };
        act#();
        """,
        """
        Func<int, int> typed# = delegate(int x) { return x + a; };
        a = typed#(a);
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
