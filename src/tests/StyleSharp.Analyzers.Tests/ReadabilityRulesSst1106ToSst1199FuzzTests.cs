// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the readability analyzers and code fixes from SST1106 to SST1199 with generated programs.</summary>
/// <remarks>
/// SST1135 cannot be reached because a snippet cannot add a using directive inside a namespace.
/// </remarks>
public class ReadabilityRulesSst1106ToSst1199FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(ExpressionSimplificationAnalyzer),
            typeof(LanguageStyleAnalyzer),
            typeof(ParameterListLayoutAnalyzer),
            typeof(RedundantCodeAnalyzer),
            typeof(Sst1106EmptyStatementAnalyzer),
            typeof(LiteralFormattingAnalyzer),
            typeof(Sst1121BuiltInTypeAliasAnalyzer),
            typeof(Sst1125UseNullableShorthandAnalyzer),
            typeof(Sst2234NullableShorthandAnalyzer),
            typeof(Sst1127ConstraintOnOwnLineAnalyzer),
            typeof(Sst1135UsingDirectiveQualifiedAnalyzer),
            typeof(Sst1137ElementIndentationAnalyzer),
            typeof(EmptyCodeAnalyzer),
            typeof(Sst1139UseLiteralSuffixAnalyzer),
            typeof(Sst1141UseTupleSyntaxAnalyzer),
            typeof(Sst1142TupleElementNameAnalyzer),
            typeof(Sst1143BooleanLiteralComparisonAnalyzer),
            typeof(Sst1144PreferOrPatternAnalyzer),
            typeof(Sst1146ConditionalOnNewLineAnalyzer),
            typeof(Sst1149PreferIsNullPatternAnalyzer),
        ],
        [
            typeof(ConditionalBooleanLiteralCodeFixProvider),
            typeof(DoubledNegationCodeFixProvider),
            typeof(EmptyElseClauseCodeFixProvider),
            typeof(InvertedBooleanCheckCodeFixProvider),
            typeof(LanguageStyleCodeFixProvider),
            typeof(LiteralOnRightOfComparisonCodeFixProvider),
            typeof(MemberInitializedToDefaultCodeFixProvider),
            typeof(OpeningParenOnDeclarationLineCodeFixProvider),
            typeof(RedundantBaseConstructorCallCodeFixProvider),
            typeof(RedundantInheritanceListCodeFixProvider),
            typeof(RedundantInterpolatedStringCodeFixProvider),
            typeof(RedundantVerbatimStringCodeFixProvider),
            typeof(SelfAssignmentCodeFixProvider),
            typeof(Sst1106EmptyStatementCodeFixProvider),
            typeof(Sst1118ParameterOnSingleLineCodeFixProvider),
            typeof(Sst1119IrregularDigitGroupingCodeFixProvider),
            typeof(Sst1121BuiltInTypeAliasCodeFixProvider),
            typeof(Sst1125UseNullableShorthandCodeFixProvider),
            typeof(Sst1127ConstraintOnOwnLineCodeFixProvider),
            typeof(Sst1135UsingDirectiveQualifiedCodeFixProvider),
            typeof(Sst1137ElementIndentationCodeFixProvider),
            typeof(Sst1138FreeStandingBlockCodeFixProvider),
            typeof(Sst1139UseLiteralSuffixCodeFixProvider),
            typeof(Sst1141UseTupleSyntaxCodeFixProvider),
            typeof(Sst1142TupleElementNameCodeFixProvider),
            typeof(Sst1143BooleanLiteralComparisonCodeFixProvider),
            typeof(Sst1144PreferOrPatternCodeFixProvider),
            typeof(Sst1146ConditionalOnNewLineCodeFixProvider),
            typeof(Sst1149PreferIsNullPatternCodeFixProvider),
            typeof(UseCompoundAssignmentCodeFixProvider),
            typeof(UseDefaultLiteralCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1106 to SST1199.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public void EmptyStatement#()
        {
            var x = 1;
            ;
            Console.WriteLine(x);
        }
        """,
        """
        public void EmptyStatementAfterBlock#(bool flag)
        {
            if (flag)
            {
                Console.WriteLine(1);
            };
        }
        """,
        """
        public void EmptyLoopBody#(int[] items)
        {
            for (var i = 0; i < items.Length; i++) ;
            foreach (var item in items) ;
            while (items.Length < 0) ;
        }
        """,
        """
        public void Set#
            (int x) => _ = x;
        """,
        """
        public int Calc#
        (int x, int y)
        {
            return x + y;
        }
        """,
        """
        public void Generic#<T>
            (T value) { }
        """,
        """
        public sealed class Pair#
        {
            public Pair#
                (int x) { }
        }
        """,
        """
        public int Calculate#() => Add#(1 +
            2);

        private static int Add#(int value) => value;
        """,
        """
        public void SplitParameters#(int first,
            int
            second,
            string
                third)
        {
            Console.WriteLine(first + second + third);
        }
        """,
        """
        public void SplitDefault#(int first = 1 +
            2) { }
        """,
        """
        public void SplitAttribute#([System.Diagnostics.CodeAnalysis.NotNull]
            string value) { }
        """,
        """
        public int Population# => 1_000_00_000;
        """,
        """
        public int Grouped# => 1_000_000;
        """,
        """
        public long Irregular#() => 12_34_5678L;
        """,
        """
        public int Hex# => 0xFF_F_FF;
        """,
        """
        public int Binary# => 0b1_0_1_00;
        """,
        """
        public double Fraction# => 1_2345.67_8;
        """,
        """
        public decimal Money# => 1_00_0.5m;
        """,
        """
        public int Trailing# => 1_000;
        """,
        """
        public System.Int32 Value#;
        """,
        """
        public Int32 ShortAlias#;
        public String ShortString#;
        public Boolean ShortBool#;
        public Object ShortObject#;
        public Int64 ShortLong#;
        public Double ShortDouble#;
        public Decimal ShortDecimal#;
        public Char ShortChar#;
        public Byte ShortByte#;
        public UInt32 ShortUInt#;
        """,
        """
        public System.String Text#() => System.String.Empty;
        """,
        """
        public int MaxValue#() => Int32.MaxValue;
        """,
        """
        public bool Parse#(string text) => Int32.TryParse(text, out var value) && value > 0;
        """,
        """
        public List<Int32> Generic#() => new List<Int32>();
        """,
        """
        public Dictionary<String, Object> Map#() => new Dictionary<String, Object>();
        """,
        """
        public void Convert#(object value) => Console.WriteLine(Convert.ToInt32(value) + Int32.Parse("1"));
        """,
        """
        public Nullable<int> Maybe#() => null;
        """,
        """
        public System.Nullable<int> MaybeQualified#() => null;
        """,
        """
        public Nullable<DateTime> MaybeDate# { get; set; }
        """,
        """
        public List<Nullable<int>> MaybeList#() => new List<Nullable<int>>();
        """,
        """
        public void Constraints#<T, U>() where T : class where U : struct
        {
        }
        """,
        """
        public sealed class Constrained#<T, U> where T : class where U : struct
        {
        }
        """,
        """
        public sealed class ConstrainedTogether#<T> where T : class, new()
        {
        }
        """,
        """
        public void ConstraintOnOwnLine#<T, U>()
            where T : class
            where U : struct
        {
        }
        """,
        """
        public void ConstraintsWithComment#<T, U>() where T : class // first
            where U : struct
        {
        }
        """,
        """
        public delegate T Make#<T>() where T : class;
        """,
        """
        public delegate void Pair#<T, U>(T first, U second) where T : class where U : struct;
        """,
        """
        public interface IConstrained#<T, U> where T : class where U : struct
        {
        }
        """,
        """
        public void Indented#() { }
                public void OverIndented#() { }
        """,
        """
        public int First# => 1;
            public int Second# => 2;
        """,
        """
        public int Field#;
              public int Other#;
        public int Third#;
        """,
        """
        public void Nested#()
        {
            var x = 1;
                var y = 2;
            Console.WriteLine(x + y);
        }
        """,
        """
        public void FreeBlock#()
        {
            {
                Console.WriteLine("a");
                Console.WriteLine("b");
            }
        }
        """,
        """
        public void FreeBlockSibling#()
        {
            Console.WriteLine("before");
            {
                var scoped = 1;
                Console.WriteLine(scoped);
            }
            Console.WriteLine("after");
        }
        """,
        """
        public void FreeBlockLabel#()
        {
            Console.WriteLine("before");
            { }
        }
        """,
        """
        public long LongCast#() => (long)1;
        """,
        """
        public float FloatCast#() => (float)1.5;
        """,
        """
        public double DoubleCast#() => (double)1;
        """,
        """
        public decimal DecimalCast#() => (decimal)1.5;
        """,
        """
        public uint UIntCast#() => (uint)1;
        """,
        """
        public ulong ULongCast#() => (ulong)1;
        """,
        """
        public long HexCast#() => (long)0x10;
        """,
        """
        public byte ByteCast#() => (byte)1;
        """,
        """
        public long NegativeCast#() => (long)-1;
        """,
        """
        public ValueTuple<int, string> Get#() => (1, "one");
        """,
        """
        public ValueTuple<int, int> Make#() => new ValueTuple<int, int>(1, 2);
        """,
        """
        public ValueTuple<int, int> Create#() => ValueTuple.Create(1, 2);
        """,
        """
        public Tuple<int, string> Classic#() => Tuple.Create(1, "one");
        """,
        """
        public System.ValueTuple<int, string, bool> Triple#() => default;
        """,
        """
        public ValueTuple<int> Single#() => default;
        """,
        """
        public int Count#()
        {
            (int Count, int Total) data = (1, 2);
            return data.Item1;
        }
        """,
        """
        public int Names#()
        {
            var data = (First: 1, Second: 2);
            return data.Item1 + data.Item2;
        }
        """,
        """
        public int Deconstruct#()
        {
            var (first, second) = (1, 2);
            return first + second;
        }
        """,
        """
        public (int Count, string Name) Named#() => (1, "x");

        public int UsesNamed#()
        {
            var named = Named#();
            return named.Item1;
        }
        """,
        """
        public (int, string) Unnamed#() => (1, "x");
        """,
        """
        public (int Count, int Count2) Renamed#() => (1, 2);
        """,
        """
        public bool IsEnabled#(bool enabled) => enabled == true;
        """,
        """
        public bool IsNotReady#(bool ready) => ready == false;
        """,
        """
        public bool NotEnabled#(bool enabled) => enabled != true;
        """,
        """
        public bool NotDisabled#(bool enabled) => enabled != false;
        """,
        """
        public bool Reversed#(bool enabled) => true == enabled;
        """,
        """
        public bool NullableCompare#(bool? enabled) => enabled == true;
        """,
        """
        public bool Complex#(int a, int b) => (a > b) == true;
        """,
        """
        public int Choose#(int value)
        {
            switch (value)
            {
                case 1:
                case 2:
                    return 0;
                default:
                    return 1;
            }
        }
        """,
        """
        public bool OrChain#(int value) => value == 1 || value == 2 || value == 3;
        """,
        """
        public bool IsPatternChain#(int value) => value is 1 || value is 2;
        """,
        """
        public bool CharChain#(char value) => value == 'a' || value == 'b';
        """,
        """
        public bool NotOrChain#(int value) => value != 1 && value != 2;
        """,
        """
        public bool MixedChain#(int value, int other) => value == 1 || other == 2;
        """,
        """
        public bool EnumChain#(DayOfWeek day) => day == DayOfWeek.Saturday || day == DayOfWeek.Sunday;
        """,
        """
        public void SameLine#(bool first, bool second)
        {
            if (first) { } if (second) { }
        }
        """,
        """
        public void SameLineElse#(bool first, bool second)
        {
            if (first) { Console.WriteLine(1); } else { Console.WriteLine(2); } if (second) { }
        }
        """,
        """
        public int Conditional#(bool flag, int a, int b) => flag
            ? a : b;
        """,
        """
        public int ConditionalSplit#(bool flag, int a, int b) => flag ?
            a : b;
        """,
        """
        public int ConditionalOneLine#(bool flag, int a, int b) => flag ? a : b;
        """,
        """
        public int ConditionalNewLines#(bool flag, int a, int b) => flag
            ? a
            : b;
        """,
        """
        public bool IsMissing#(object value) => value == null;
        """,
        """
        public bool HasValue#(object value) => value != null;
        """,
        """
        public bool ReversedNull#(object value) => null == value;
        """,
        """
        public bool AlreadyPattern#(object value) => value is null;
        """,
        """
        public bool NullableStruct#(int? value) => value == null;
        """,
        """
        public bool GenericNull#<T>(T value) => value == null;
        """,
        """
        public sealed class Overloaded#
        {
            public static bool operator ==(Overloaded# left, Overloaded# right) => true;

            public static bool operator !=(Overloaded# left, Overloaded# right) => false;

            public override bool Equals(object? obj) => true;

            public override int GetHashCode() => 0;

            public static bool Check(Overloaded# value) => value == null;
        }
        """,
        """
        public bool Different#(int a, int b) => !(a == b);
        """,
        """
        public bool AtLeast#(int count, int limit) => !(count < limit);
        """,
        """
        public bool NotGreater#(int count, int limit) => !(count > limit);
        """,
        """
        public bool NotNullCheck#(object value) => !(value == null);
        """,
        """
        public bool NotAnd#(bool first, bool second) => !(first && second);
        """,
        """
        public bool NotIs#(object value) => !(value is string);
        """,
        """
        public bool NotNullable#(int? left, int? right) => !(left < right);
        """,
        """
        public bool NotDouble#(double left, double right) => !(left < right);
        """,
        """
        public int Count# = 0;

        public bool Ready# { get; set; } = false;
        """,
        """
        public string? Name# = null;

        public object? Item# { get; set; } = null;
        """,
        """
        public int? Maybe# = null;

        public DateTime Date# = default;

        public DateTime Date2# = default(DateTime);
        """,
        """
        public static int Shared# = 0;

        public static string? SharedText# { get; set; } = null;
        """,
        """
        public const int Constant# = 0;

        public readonly int ReadOnly# = 0;

        public int Fine# = 1;
        """,
        """
        public char Letter# = '\0';

        public double Number# = 0.0;

        public float Single# = 0f;

        public bool Flag# = default(bool);
        """,
        """
        public sealed class Item# : object
        {
        }
        """,
        """
        public enum State# : int
        {
            Ready,
        }
        """,
        """
        public enum Bytes# : byte
        {
            Ready,
        }
        """,
        """
        public sealed class Both# : object, IDisposable
        {
            public void Dispose() { }
        }
        """,
        """
        public sealed class Comparable# : object, IComparable
        {
            public int CompareTo(object? other) => 0;
        }
        """,
        """
        public struct Value# : ValueType2#
        {
        }

        public interface ValueType2# { }
        """,
        """
        public sealed class Widget#
        {
            public Widget#()
                : base()
            {
            }

            public Widget#(int value) : base()
            {
                Value = value;
            }

            public int Value { get; }
        }
        """,
        """
        public class Parent# { public Parent#(int x) { } protected Parent#() { } }

        public sealed class Child# : Parent#
        {
            public Child#() : base() { }

            public Child#(int x) : base(x) { }
        }
        """,
        """
        public void ElseEmpty#(bool ready)
        {
            if (ready)
            {
                Console.WriteLine("Ready");
            }
            else
            {
            }
        }
        """,
        """
        public void ElseIfEmpty#(bool ready, bool other)
        {
            if (ready)
            {
                Console.WriteLine("Ready");
            }
            else if (other)
            {
                Console.WriteLine("Other");
            }
            else
            {
            }
        }
        """,
        """
        public void ElseComment#(bool ready)
        {
            if (ready)
            {
                Console.WriteLine("Ready");
            }
            else
            {
                // nothing to do
            }
        }
        """,
        """
        public bool PositiveConditional#(int value) => value > 0 ? true : false;
        """,
        """
        public bool NegativeConditional#(bool ready) => ready ? false : true;
        """,
        """
        public string Greeting#() => $"hello";
        """,
        """
        public string GreetingVerbatim#() => $@"hello";
        """,
        """
        public string Escaped#() => $"{{braces}}";
        """,
        """
        public string Hole#(int a) => $"value {a}";
        """,
        """
        public string Plain#() => @"hello";
        """,
        """
        public string Backslash#() => @"c:\temp";
        """,
        """
        public string Quote#() => @"say ""hi"" now";
        """,
        """
        public string Multiline#() => @"first
        second";
        """,
        """
        public void Update#(int count)
        {
            count = count + 1;
            count = count - 1;
            count = count * 2;
            count = count / 2;
            count = count << 1;
            count = count >> 1;
            count = count & 1;
            count = count | 1;
            count = count ^ 1;
        }
        """,
        """
        private int _total#;

        public void Add#(int value)
        {
            _total# = _total# + value;
            this._total# = this._total# + 1;
        }
        """,
        """
        public void Text#(string text)
        {
            text = text + "x";
            text = text + text;
        }
        """,
        """
        public void NotCompound#(int count)
        {
            count = 1 + count;
            count = (count + 1) * 2;
            count = count + count;
            count = count - 1 + 2;
        }
        """,
        """
        public void Indexer#(int[] items, int index)
        {
            items[index] = items[index] + 1;
            items[index + 1] = items[index + 1] * 2;
        }
        """,
        """
        public bool IsEmpty#(int count) => 0 == count;
        """,
        """
        public bool LiteralLeft#(string text, int number) => "x" == text || 1 < number || null != text;
        """,
        """
        public bool LiteralLeftMixed#(int number) => 0 <= number && 10 >= number;
        """,
        """
        public int DefaultCount#() => default(int);
        """,
        """
        public string? DefaultText#() => default(string);
        """,
        """
        public int DefaultGeneric#<T>() where T : struct
        {
            T value = default(T);
            return value.GetHashCode();
        }
        """,
        """
        public void DefaultArgument#()
        {
            Console.WriteLine(Math.Max(default(int), 1));
        }
        """,
        """
        public void DefaultVar#()
        {
            var value = default(int);
            Console.WriteLine(value);
        }
        """,
        """
        public bool IsReady#(bool flag) => !!flag;
        """,
        """
        public bool IsNotReady#(bool flag) => !!!flag;
        """,
        """
        public bool Wrapped#(bool flag) => !(!flag);
        """,
        """
        public bool Doubled#(int a) => !!(a > 1);
        """,
        """
        private int _value#;

        public void Reset#()
        {
            _value# = 5;
            _value# = _value#;
        }
        """,
        """
        private int _other#;

        public void ResetThis#()
        {
            this._other# = this._other#;
            _other# = this._other#;
        }
        """,
        """
        public sealed class Person#
        {
            public string Name { get; set; } = "";

            public int Age { get; set; }

            public static Person# Create()
            {
                var person = new Person#();
                person.Name = "Ada";
                person.Age = 1;
                return person;
            }
        }
        """,
        """
        public List<int> Collect#()
        {
            var values = new List<int>();
            values.Add(1);
            values.Add(2);
            return values;
        }
        """,
        """
        public Dictionary<string, int> Map#()
        {
            var map = new Dictionary<string, int>();
            map.Add("a", 1);
            map["b"] = 2;
            return map;
        }
        """,
        """
        public string Choose#(string value, string fallback)
            => value == null ? fallback : value;
        """,
        """
        public string ChooseReversed#(string value, string fallback)
            => value != null ? value : fallback;
        """,
        """
        public string ChoosePattern#(string value, string fallback)
            => value is null ? fallback : value;
        """,
        """
        public string? ReadName#(string value)
            => value == null ? null : value.Trim();
        """,
        """
        public int? ReadLength#(string value)
            => value == null ? (int?)null : value.Length;
        """,
        """
        public string? ReadNotNull#(string value)
            => value != null ? value.Trim() : null;
        """,
        """
        public int Choose#(bool flag)
        {
            if (flag)
            {
                return 1;
            }

            return 2;
        }
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, []), Set, cancellationToken);
}
