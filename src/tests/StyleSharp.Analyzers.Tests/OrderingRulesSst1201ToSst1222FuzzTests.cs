// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the ordering analyzers and code fixes from SST1201 to SST1222 with generated programs.</summary>
/// <remarks>
/// The using directive rules (SST1208 to SST1211, SST1216 and SST1217) cannot be reached: the generated program owns its
/// using directives and a snippet can only add class members or statements.
/// </remarks>
public class OrderingRulesSst1201ToSst1222FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(MemberOrderingAnalyzer),
            typeof(ModifierOrderAnalyzer),
            typeof(Sst1218OverloadsGroupedAnalyzer),
            typeof(Sst1219DefaultSectionLastAnalyzer),
            typeof(Sst1220NamedArgumentOrderAnalyzer),
            typeof(Sst1222EnumMemberOrderAnalyzer),
            typeof(UsingOrderingAnalyzer),
        ],
        [
            typeof(MemberOrderingCodeFixProvider),
            typeof(ModifierOrderCodeFixProvider),
            typeof(Sst1218OverloadsGroupedCodeFixProvider),
            typeof(Sst1219DefaultSectionLastCodeFixProvider),
            typeof(Sst1220NamedArgumentOrderCodeFixProvider),
            typeof(Sst1222EnumMemberOrderCodeFixProvider),
            typeof(UsingSortCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1201 to SST1222.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public void FieldAfterMethod#() { _count#++; }
        private int _count#;
        """,
        """
        private void PrivateFirst#() { }
        public void PublicSecond#() { PrivateFirst#(); }
        """,
        """
        public int Count#;
        public const int Max# = 10;
        """,
        """
        public void Instance#() { }
        public static void Shared#() { }
        """,
        """
        public static int StaticCount#;
        public static readonly int Limit# = 10;
        """,
        """
        public int Mutable#;
        public readonly int Id# = 1;
        """,
        """
        public int Property# { get; set; }
        private int _field#;
        public event EventHandler? Changed#;
        """,
        """
        // leading comment
        public void CommentedMethod#() { }

        /// <summary>Documented field.</summary>
        private int _documented#;
        """,
        """
        public int Value#
        {
            get;
            set;
        }

        private const int Limit# = 3;
        private static int s_shared#;
        internal int Internal#;
        """,
        """
        public void Generic#<T>(T value) { }
        private readonly int _readonly# = 1;
        public static void StaticGeneric#<T>(T value) { }
        """,
        """
        public class NestedBefore# { }
        public int FieldAfterNested#;
        public interface INested# { }
        public enum Kind# { One }
        public delegate void Callback#();
        public struct NestedStruct# { }
        """,
        """
        ##if NET8_0_OR_GREATER
        public void Conditional#() { }
        ##endif
        private int _afterConditional#;
        """,
        """
        public void MethodBeforeConstructor#() { }

        public struct Marker# { }

        public %(Marker# marker) { }
        """,
        "static public int Count#() => 0;",
        "readonly static int s_readonlyStatic# = 1;",
        "static private int s_staticPrivate#;",
        "readonly public int Fixed# = 1;",
        "async public Task AsyncModifierOrder#() => await Task.Yield();",
        "new public int Hidden#() => 0;",
        """
        public class Open#
        {
            internal protected int Count() => 0;

            protected internal int Other() => 0;

            private protected int Fourth() => 0;

            public virtual void Virtual() { }

            virtual public void VirtualFirst() { }
        }
        """,
        """
        public class Overrides#
        {
            public virtual int Run() => 0;

            public virtual int Other() => 0;
        }

        public class Derived# : Overrides#
        {
            override public int Run() => 1;

            public sealed override int Other() => 2;
        }
        """,
        """
        public abstract class Abstract#
        {
            abstract public void Go();

            public abstract void Stop();
        }
        """,
        """
        public void Write#(int value) { }
        public void Flush#() { }
        public void Write#(string value) { }
        """,
        """
        public void Overloaded#(int value) { }
        public void Overloaded#(string value) { }
        public void Other#() { }
        public void Overloaded#(double value) { }
        """,
        """
        public void Generic#<T>(T value) { }
        public void Between#() { }
        public void Generic#<T, U>(T value, U other) { }
        """,
        """
        public static void StaticOverload#(int value) { }
        public void InstanceBetween#() { }
        public static void StaticOverload#(string value) { }
        """,
        """
        // first
        public void Commented#(int value) { }

        public void Between#() { }

        // second
        public void Commented#(string value) { }
        """,
        """
        public void OverloadA#(int value) { }
        public void OverloadB#() { }
        public void OverloadA#(string value) { }
        public void OverloadB#(int value) { }
        """,
        """
        private static void M#(int a, int b) { }

        private static void Caller#() => M#(b: 1, a: 2);
        """,
        """
        private static void Three#(int a, int b, int c) { }

        private static void CallerThree#() => Three#(c: 3, a: 1, b: 2);
        """,
        """
        private static void Mixed#(int a, int b, int c) { }

        private static void CallerMixed#() => Mixed#(1, c: 3, b: 2);
        """,
        """
        private static void Ordered#(int a, int b) { }

        private static void CallerOrdered#() => Ordered#(a: 1, b: 2);
        """,
        """
        private static void Optional#(int a, int b = 2, int c = 3) { }

        private static void CallerOptional#() => Optional#(c: 1, a: 2);
        """,
        """
        private static void Sideways#(int a, int b) { }

        private static int Next#() => 1;

        private static void CallerSideways#() => Sideways#(b: Next#(), a: Next#());
        """,
        """
        private sealed class Constructed#
        {
            public Constructed#(int first, int second) { }
        }

        private static Constructed# Create#() => new Constructed#(second: 1, first: 2);
        """,
        """
        private static int Result#(int first, int second) => first - second;

        private static int Caller#() => Result#(second: Result#(second: 1, first: 2), first: 3);
        """,
        """
        private sealed record Rec#(int First, int Second);

        private static Rec# CreateRec#() => new Rec#(Second: 1, First: 2);
        """,
        """
        public int Run#(int x)
        {
            switch (x)
            {
                default:
                    return 0;
                case 1:
                    return 1;
            }
        }
        """,
        """
        public int Fallthrough#(int x)
        {
            switch (x)
            {
                default:
                case 2:
                    return 2;
                case 1:
                    return 1;
            }
        }
        """,
        """
        public int DefaultMiddle#(int x)
        {
            switch (x)
            {
                case 1:
                    return 1;
                default:
                    return 0;
                case 2:
                    return 2;
            }
        }
        """,
        """
        public int DefaultAlone#(int x)
        {
            switch (x)
            {
                default:
                    return 0;
            }
        }
        """,
        """
        public int DefaultWithGoto#(int x)
        {
            switch (x)
            {
                default:
                    goto case 1;
                case 1:
                    return 1;
            }
        }
        """,
        """
        public int DefaultWithComments#(int x)
        {
            switch (x)
            {
                // fallback
                default:
                    return 0; // zero
                // one
                case 1:
                    return 1;
            }
        }
        """,
        """
        public int DefaultWithWhen#(int x)
        {
            switch (x)
            {
                default:
                    return 0;
                case int n when n > 5:
                    return 5;
                case 1:
                    return 1;
            }
        }
        """,
        """
        public string DefaultInPattern#(object value)
        {
            switch (value)
            {
                default:
                    return "other";
                case string text:
                    return text;
                case int number:
                    return number.ToString();
            }
        }
        """,
        """
        public int SwitchExpression#(int x) => x switch { 1 => 1, _ => 0 };
        """,
        """
        public enum Level# { Charlie = 3, Alpha = 1, Bravo = 2 }
        """,
        """
        public enum Sorted# { Alpha = 1, Bravo = 2, Charlie = 3 }
        """,
        """
        public enum Implicit# { Charlie, Alpha, Bravo }
        """,
        """
        // comment before
        public enum Commented# // comment after name
        {
            /// <summary>Third.</summary>
            Third = 3, // third

            /// <summary>First.</summary>
            First = 1, // first

            Second = 2, // second
        }
        """,
        """
        [Flags]
        public enum Bits# { Eight = 8, One = 1, Four = 4, Two = 2, None = 0 }
        """,
        """
        public enum Duplicate# { Beta = 2, Alpha = 2, Gamma = 1 }
        """,
        """
        public enum Negative# : sbyte { Plus = 1, Minus = -1, Zero = 0 }
        """,
        """
        public enum Expressions# { B = 1 << 2, A = 1 << 1, C = A | B }
        """,
        """
        public enum Single# { Only = 1 }
        """,
        """
        public enum Alias# { First = 1, Second = First, Third = 3, Fourth = 2 }
        """,
        """
        public enum Trailing# { B = 2, A = 1 }
        """,
        """
        public enum Hex# : byte { Last = 0xFF, First = 0x01, Middle = 0x7F }
        """,
    ];

    /// <summary>Statements aimed at SST1201 to SST1222.</summary>
    private static readonly string[] Statements =
    [
        """
        switch (a)
        {
            default:
                a = 0;
                break;
            case 1:
                a = 1;
                break;
        }
        """,
        """
        switch (a)
        {
            case 1:
                a = 1;
                break;
            default:
                a = 0;
                break;
            case 2:
                a = 2;
                break;
        }
        """,
        """
        switch (s)
        {
            default:
            case "x":
                a = 3;
                break;
            case "y":
                a = 4;
                break;
        }
        """,
        """
        switch (xs.Length)
        {
            default: a++; break;
            case 0: a--; break;
        }
        """,
        """
        switch (a)
        {
            // fallback first
            default:
                a = 0;
                break;

            // one
            case 1:
                a = 1;
                break;
        }
        """,
        """
        var result# = a switch { 1 => 1, _ => 0 };
        a = result#;
        """,
        """
        static int Add#(int x, int y) => x + y;
        a = Add#(y: 1, x: 2);
        """,
        """
        static int Sub#(int x, int y, int z) => x - y - z;
        a = Sub#(z: 3, y: 2, x: 1);
        """,
        """
        static int Pick#(int x, int y) => x;
        a = Pick#(x: 1, y: 2);
        """,
        """
        static int Mix#(int x, int y, int z) => x + y + z;
        a = Mix#(1, z: 3, y: 2);
        """,
        """
        var list# = new List<int>(capacity: 4);
        list#.Add(a);
        a = list#.Count;
        """,
        """
        var sub# = s.Substring(length: 0, startIndex: 0);
        a += sub#.Length;
        """,
        """
        var round# = Math.Round(digits: 2, value: 1.5);
        a += (int)round#;
        """,
        """
        var max# = Math.Max(val2: a, val1: 1);
        a = max#;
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
