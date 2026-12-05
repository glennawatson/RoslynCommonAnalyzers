// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the naming analyzers and the shared rename code fix from SST1300 to SST1321 with generated programs.</summary>
public class NamingRulesSst1300ToSst1321FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst1300ElementNamingAnalyzer),
            typeof(Sst1302InterfaceNamesMustBeginWithIAnalyzer),
            typeof(FieldNamingAnalyzer),
            typeof(FieldNameStyleAnalyzer),
            typeof(MethodNamingAnalyzer),
            typeof(Sst1312LocalVariableNamingAnalyzer),
            typeof(Sst1313ParameterNamingAnalyzer),
            typeof(Sst1314TypeParameterNamingAnalyzer),
            typeof(Sst1319EnumNamingAnalyzer),
        ],
        [typeof(NamingRenameCodeFixProvider)]);

    /// <summary>Class members aimed at SST1300 to SST1321.</summary>
    private static readonly string[] ClassMembers =
    [
        "private int _Bad#;",
        "private int bad#;",
        "private int m_bad#;",
        "private string BadName#;",
        "private static int s_bad#;",
        "private static readonly int StaticBad# = 1;",
        "private readonly int _readonlyBad# = 1;",
        "private const int badConst# = 1;",
        "public const int Fine# = 1;",
        "public int lowerPublic#;",
        "private int _fine#;",
        "internal int _internalBad#;",
        """
        private int _used#;

        public void UseField#() => _used# += 1;

        public int ReadField#() => _used#;
        """,
        """
        private int Mixed_Case#;

        public int ReadMixed#() => Mixed_Case#;
        """,
        "public int lowerProperty# { get; set; }",
        "public int _underscoreProperty# { get; set; }",
        "public void lowerMethod#() { }",
        "public void Bad_Method#() { }",
        "public int GetValue#() => 1;",
        "public static void staticLower#() { }",
        "private void helper#() { }",
        "public async Task LowerAsync#() => await Task.Yield();",
        "public async Task NoAsyncSuffix#() => await Task.Yield();",
        "public void Method#(int Param, string OtherParam) { Console.WriteLine(Param + OtherParam); }",
        "public void Underscore#(int bad_param, string _other) { Console.WriteLine(bad_param + _other); }",
        "public void Hungarian#(int iCount, string strName) { Console.WriteLine(iCount + strName); }",
        "public void Locals#() { var Local = 1; var bad_local = 2; Console.WriteLine(Local + bad_local); }",
        "public void ConstLocal#() { const int Max = 3; Console.WriteLine(Max); }",
        "public void LoopLocals#(int[] items) { foreach (var Item in items) { Console.WriteLine(Item); } }",
        "public void Lambda#(int[] items) { Func<int, int> f = Value => Value + 1; Console.WriteLine(f(items.Length)); }",
        "public item Generic#<item>(item value) where item : class => value;",
        "public key Keyed#<key>(key value) => value;",
        "public void TypeParameters#<TFirst, second>(TFirst a, second b) { }",
        "public interface Thing# { void Run(); }",
        "public interface IGood# { void Run(); }",
        "public interface iLower# { void Run(); }",
        "public interface Generic#<TItem> { TItem Get(); }",
        "public enum Colors# { Red, Green }",
        "public enum ColorEnum# { Red, Green }",
        "public enum Flags# { None = 0, One = 1 }",
        "[Flags] public enum Options# { None = 0, One = 1, Two = 2 }",
        "public enum lowerEnum# { red, green }",
        "public class lowerClass# { }",
        "public class Bad_Class# { }",
        "public struct lowerStruct# { public int Value; }",
        "public delegate void lowerDelegate#(int x);",
        "public event EventHandler? lowerEvent#;",
        "public record lowerRecord#(int Value);",
        """
        public class Nested#
        {
            private int Field;

            public int property { get; set; }

            public void method(int Arg) { Field = Arg; property = Arg; }
        }
        """,
        """
        public partial class Partial#
        {
            private int _Part;
        }

        public partial class Partial#
        {
            public int ReadPart() => _Part;
        }
        """,
        """
        public class Base#
        {
            public virtual void lowerVirtual() { }
        }

        public class Derived# : Base#
        {
            public override void lowerVirtual() { }
        }
        """,
        """
        public interface IContract#
        {
            void lowerContract();
        }

        public class Implementation# : IContract#
        {
            public void lowerContract() { }
        }
        """,
        """
        private int _collides#;

        public void Collide#(int collides#)
        {
            collides# += _collides#;
        }
        """,
        """
        public void Shadow#(int Value)
        {
            var value = Value;
            Console.WriteLine(value);
        }
        """,
        """
        public void LocalFunction#()
        {
            int Inner(int Number) => Number + 1;
            Console.WriteLine(Inner(1));
        }
        """,
        """
        public void Tuples#()
        {
            var (First, second) = (1, 2);
            Console.WriteLine(First + second);
        }
        """,
        """
        public void OutVar#(string text)
        {
            if (int.TryParse(text, out var Parsed))
            {
                Console.WriteLine(Parsed);
            }
        }
        """,
        """
        public void Patterns#(object value)
        {
            if (value is string Text)
            {
                Console.WriteLine(Text);
            }
        }
        """,
        """
        public void Catches#()
        {
            try
            {
                Console.WriteLine(1);
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.Message);
            }
        }
        """,
        """
        public void UsingLocal#()
        {
            using var Stream = new MemoryStream();
            Console.WriteLine(Stream.Length);
        }
        """,
        """
        public void ForLoop#()
        {
            for (var I = 0; I < 3; I++)
            {
                Console.WriteLine(I);
            }
        }
        """,
        "public static int _staticBad# = 1;",
        "public static readonly int lowerStaticReadonly# = 1;",
        "public volatile int Volatile#;",
        "public int @event#;",
        "public int @class# { get; set; }",
        """
        public void NestedLocal#(int Count)
        {
            if (Count > 0)
            {
                var count = Count;
                Console.WriteLine(count);
            }
        }
        """,
        """
        public void LambdaParameter#(int Total)
        {
            Func<int, int> add = total => total + 1;
            Console.WriteLine(add(Total));
        }
        """,
        """
        public void LoopVariable#(int Item, int[] items)
        {
            foreach (var item in items)
            {
                Console.WriteLine(item + Item);
            }
        }
        """,
        """
        public void CatchVariable#(int Error)
        {
            try
            {
                Console.WriteLine(Error);
            }
            catch (Exception error)
            {
                Console.WriteLine(error);
            }
        }
        """,
        """
        public void LocalFunctionParameter#(int Size)
        {
            int Grow(int size) => size + 1;
            Console.WriteLine(Grow(Size));
        }
        """,
        """
        public void FreeName#(int Spare)
        {
            Console.WriteLine(Spare);
        }

        public int OtherMember#(int Spare) => Spare + 1;
        """,
    ];

    /// <summary>Statements aimed at SST1300 to SST1321.</summary>
    private static readonly string[] Statements =
    [
        """
        var Value# = a + 1;
        a = Value#;
        """,
        """
        var bad_local# = a + 1;
        a = bad_local#;
        """,
        """
        var _leading# = a + 1;
        a = _leading#;
        """,
        """
        const int Max# = 3;
        a += Max#;
        """,
        """
        const int MAX# = 3;
        a += MAX#;
        """,
        """
        foreach (var Item# in xs)
        {
            a += Item#;
        }
        """,
        """
        for (var I# = 0; I# < xs.Length; I#++)
        {
            a += xs[I#];
        }
        """,
        """
        Func<int, int> inc# = Number => Number + 1;
        a = inc#(a);
        """,
        """
        Func<int, int, int> add# = (First, second) => First + second;
        a = add#(a, 1);
        """,
        """
        static int Inner#(int Number) => Number + 1;
        a = Inner#(a);
        """,
        """
        static Item Pick#<Item>(Item value) where Item : struct => value;
        a += Pick#<int>(a);
        """,
        """
        static int lowerLocalFunction#(int number) => number + 1;
        a = lowerLocalFunction#(a);
        """,
        """
        var (First#, second#) = (a, 1);
        a = First# + second#;
        """,
        """
        if (int.TryParse(s, out var Parsed#))
        {
            a += Parsed#;
        }
        """,
        """
        if (s is string Text#)
        {
            a += Text#.Length;
        }
        """,
        """
        try
        {
            a += s.Length;
        }
        catch (Exception Ex#)
        {
            a += Ex#.Message.Length;
        }
        """,
        """
        using var Stream# = new MemoryStream();
        a += (int)Stream#.Length;
        """,
        """
        var good# = a + 1;
        a = good#;
        """,
        """
        var @event# = a + 1;
        a = @event#;
        """,
        """
        var _# = a + 1;
        a = _#;
        """,
        """
        var tuple# = (First: a, second: 1);
        a = tuple#.First + tuple#.second;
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
