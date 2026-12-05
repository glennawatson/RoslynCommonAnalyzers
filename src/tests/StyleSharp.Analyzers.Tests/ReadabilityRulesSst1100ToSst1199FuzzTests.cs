// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST1100 to SST1199 readability analyzers and their code fixes with generated programs.</summary>
public class ReadabilityRulesSst1100ToSst1199FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(ExpressionSimplificationAnalyzer),
            typeof(LanguageStyleAnalyzer),
            typeof(LiteralFormattingAnalyzer),
            typeof(NameSimplificationAnalyzer),
            typeof(ParameterListLayoutAnalyzer),
            typeof(RedundantCodeAnalyzer),
            typeof(RegionAnalyzer),
            typeof(Sst1100DoNotPrefixWithBaseAnalyzer),
            typeof(Sst1106EmptyStatementAnalyzer),
            typeof(Sst1108EntireFileCommentedOutAnalyzer),
            typeof(Sst1121BuiltInTypeAliasAnalyzer),
            typeof(Sst1122UseStringEmptyAnalyzer),
            typeof(Sst1125UseNullableShorthandAnalyzer),
            typeof(Sst1129DefaultValueTypeConstructorAnalyzer),
            typeof(Sst1131UseReadableConditionsAnalyzer),
            typeof(Sst1132DoNotCombineFieldsAnalyzer),
            typeof(Sst1134AttributesOnSeparateLinesAnalyzer),
            typeof(Sst1135UsingDirectiveQualifiedAnalyzer),
            typeof(Sst1136EnumValuesOnSeparateLinesAnalyzer),
            typeof(Sst1137ElementIndentationAnalyzer),
            typeof(Sst1139UseLiteralSuffixAnalyzer),
            typeof(Sst1141UseTupleSyntaxAnalyzer),
            typeof(Sst1143BooleanLiteralComparisonAnalyzer),
            typeof(Sst1144PreferOrPatternAnalyzer),
            typeof(Sst1145ConditionalOperatorPlacementAnalyzer),
            typeof(Sst1147NestedTernaryAnalyzer),
        ],
        [
            typeof(ConditionalBooleanLiteralCodeFixProvider),
            typeof(DoubledNegationCodeFixProvider),
            typeof(EmptyElseClauseCodeFixProvider),
            typeof(InvertedBooleanCheckCodeFixProvider),
            typeof(LanguageStyleCodeFixProvider),
            typeof(LiteralOnRightOfComparisonCodeFixProvider),
            typeof(MemberInitializedToDefaultCodeFixProvider),
            typeof(NameSimplificationCodeFixProvider),
            typeof(OpeningParenOnDeclarationLineCodeFixProvider),
            typeof(RedundantAnonymousTypeMemberNameCodeFixProvider),
            typeof(RedundantBaseConstructorCallCodeFixProvider),
            typeof(RedundantCastCodeFixProvider),
            typeof(RedundantDefaultSwitchSectionCodeFixProvider),
            typeof(RedundantInheritanceListCodeFixProvider),
            typeof(RedundantInterpolatedStringCodeFixProvider),
            typeof(RedundantJumpCodeFixProvider),
            typeof(RedundantOverrideCodeFixProvider),
            typeof(Sst1106EmptyStatementCodeFixProvider),
            typeof(Sst1118ParameterOnSingleLineCodeFixProvider),
            typeof(Sst1119IrregularDigitGroupingCodeFixProvider),
            typeof(Sst1121BuiltInTypeAliasCodeFixProvider),
            typeof(Sst1122UseStringEmptyCodeFixProvider),
            typeof(Sst1125UseNullableShorthandCodeFixProvider),
            typeof(Sst1129DefaultValueTypeConstructorCodeFixProvider),
            typeof(Sst1131UseReadableConditionsCodeFixProvider),
            typeof(Sst1135UsingDirectiveQualifiedCodeFixProvider),
            typeof(Sst1137ElementIndentationCodeFixProvider),
            typeof(Sst1139UseLiteralSuffixCodeFixProvider),
            typeof(Sst1141UseTupleSyntaxCodeFixProvider),
            typeof(Sst1143BooleanLiteralComparisonCodeFixProvider),
            typeof(Sst1144PreferOrPatternCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1100 to SST1199.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public bool Yoda#(int value, string? text) => 5 == value || null == text || "x" == text || 3 < value || 10 >= value;
        public bool Chained#(int value)
        {
            int first, second;
            first = second = value;
            return first == second;
        }
        public int ConditionalLiteral#(bool flag) => (flag ? true : false) ? 1 : (flag ? false : true) ? 2 : 3;
        public bool Doubled#(bool flag) => !!flag;
        public bool Inverted#(int left, int right) => !(left == right) && !(left < right) && !(left >= right) && !(left != right);
        public bool InvertedIs#(object value) => !(value is string);
        public object Anonymous#(int count, string name) => new { count = count, Name = name, Other = count };
        public int Cast#(int value) => (int)value;
        public string CastString#(string value) => (string)value;
        public object CastObject#(string value) => (object)value;
        public long CastWiden#(int value) => (long)value;
        public string Interpolated#() => $"plain text";
        public string InterpolatedValue#(int value) => $"value {value}";
        """,
        """
        public List<int> Collection#()
        {
            var list = new List<int>();
            list.Add(1);
            list.Add(2);
            return list;
        }
        public StringBuilder Initializer#()
        {
            var builder = new StringBuilder();
            builder.Capacity = 16;
            builder.Length = 0;
            return builder;
        }
        public int ConditionalAssign#(bool flag)
        {
            int result;
            if (flag)
            {
                result = 1;
            }
            else
            {
                result = 2;
            }

            return result;
        }
        public int ConditionalReturn#(bool flag)
        {
            if (flag)
            {
                return 1;
            }
            else
            {
                return 2;
            }
        }
        public string NameofType#() => typeof(string).Name;
        public string Coalesce#(string? text) => text != null ? text : "none";
        public string CoalesceAssign#(string? text)
        {
            if (text == null)
            {
                text = "none";
            }

            return text;
        }
        public int Propagation#(string? text) => text != null ? text.Length : 0;
        public bool PropagationAnd#(string? text) => text != null && text.Length > 0;
        public string? PropagationCall#(string? text) => text == null ? null : text.Trim();
        """,
        """
        public string Escape#() => "bell\u0007 and escape\u001b and \x07";
        public char EscapeChar#() => '\u0007';
        public int Grouping#() => 1_00_0 + 1_0000 + 12_3456_789;
        public int Separators#() => 1000000 + 123456789 + 0xFFFF_FFFF.GetHashCode();
        public long Large#() => 1000000000L + 0xFFFFFFFFL;
        public double Floating#() => 1000000.5 + 0.00001234;
        public int Binary#() => 0b1010101010101010 + 0b1111_0000;
        public decimal Money#() => 1000000.00m;
        public string Verbatim#() => @"C:\temp\file";        public string Raw#() => "tab\there";
        """,
        """
        public System.String Qualified#(System.String value) => System.String.Concat(value, "a");
        public void QualifiedCall#() => System.Console.WriteLine("x");
        public System.Collections.Generic.List<int> QualifiedList#() => new System.Collections.Generic.List<int>();
        public int Member#() => this.Field#;
        public int Field# = 1;
        public double Static#() => global::System.Math.Abs(-1.5);
        public double Nested#(double value) => System.Math.Max(System.Math.Abs(value), 1);
        public string Property#() => this.ToString()!;
        public System.IO.Stream Stream#() => new System.IO.MemoryStream();
        """,
        """
        public void Layout#(
            int first, int second)
        {
        }
        public void Comma#(int first
            , int second)
        {
        }
        public void ClosingParen#(int first,
            int second
        )
        {
        }
        public void Declaration#
            (int first)
        {
        }
        public void EmptyMultiline#(
        )
        {
        }
        public void Spanning#(int first,
            int
            second)
        {
        }
        public void Stacked#(int first,
            int second,
            int third)
        {
        }
        public void Layout#Method(int first,
            int second)
        {
        }
        public delegate void LayoutDelegate#(int first,
            int second);
        public int LayoutLambda#()
        {
            Func<int, int, int> lambda = (int first,
                int second) => first + second;
            return lambda(1, 2);
        }
        """,
        """
        public sealed class Outer#
        {
            public Outer#(int first,
                int second)
            {
            }
            public Outer#(
                string first) : this(1,
                    2)
            {
            }
            public int this[int first,
                int second] => first + second;
        }
        public record LayoutRecord#(int First,
            int Second);
        public class LayoutClass#(int first,
            int second)
        {
            public int Sum# => first + second;
        }
        public struct LayoutStruct#(int first,
            int second)
        {
            public static int operator +(LayoutStruct# left,
                LayoutStruct# right) => 1;
            public int Sum# => first + second;
        }
        """,
        """
        public int Else#(bool flag)
        {
            if (flag)
            {
                return 1;
            }
            else
            {
            }

            return 0;
        }
        private int defaultInt# = 0;
        private string? defaultString# = null;
        private bool defaultBool# = false;
        private int defaultLiteral# = default;
        private int? defaultNullable# = null;
        public int DefaultProperty# { get; set; } = 0;
        public static int StaticDefault# = 0;
        public const int Constant# = 0;
        public int Switch#(int value)
        {
            switch (value)
            {
                case 1:
                    return 1;
                default:
                    break;
            }

            return 0;
        }
        public int SwitchOnlyDefault#(int value)
        {
            switch (value)
            {
                default:
                    break;
            }

            return value;
        }
        public void Jump#()
        {
            foreach (var x in new[] { 1, 2 })
            {
                if (x > 1)
                {
                    continue;
                }

                continue;
            }

            return;
        }
        """,
        """
        public class Base#
        {
            public int Value#;
            public Base#()
            {
            }
            public virtual void Run#()
            {
            }
            public virtual int Compute#(int value) => value;
        }
        public sealed class Derived# : Base#
        {
            public Derived#() : base()
            {
            }
            public override void Run#()
            {
                base.Run#();
            }
            public override int Compute#(int value)
            {
                return base.Compute#(value);
            }
            public int Read#() => base.Value#;
            public string Text#() => base.ToString()!;
        }
        public class Object# : object
        {
        }
        public class SystemObject# : System.Object
        {
        }
        public enum IntEnum# : int
        {
            One,
        }
        public enum ByteEnum# : byte
        {
            One,
        }
        """,
        """
        public void Empty#(int value)
        {
            if (value > 0);
            while (value > 10);
            value++;;
            ;
        }
        public void EmptyBlock#(int value)
        {
            {
                value++;
            }
            {
            }
        }
        """,
        """
        ##region Outer region#
        public int Regioned# = 1;
        ##endregion

        public void Inside#(int value)
        {
            ##region Inner region
            value++;
            ##endregion
        }

        ##region Unbalanced#
        public int Alone# = 2;
        ##endregion
        """,
        """
        // public void CommentedOut#() { }
        // var x = 1;
        // if (x > 0) { x++; }
        public void Comments#()
        {
            // int y = 2;
            // y++;
        }
        /* public int Block#; */
        public int Doc# = 1;
        """,
        """
        public System.Int32 Alias#(System.String text, Int32 number, String other, Object value) => number + text.Length;
        public Boolean Flag# = true;
        public UInt64 Large# = 1;
        public Char Letter# = 'a';
        public Double Wide# = 1.5;
        public Decimal Money# = 1m;
        public Single Narrow# = 1f;
        public Int16 Short# = 1;
        public Byte Small# = 1;
        public Int32 Parse#(string text) => Int32.Parse(text) + Int32.MaxValue + String.Join(",", text).Length;
        public String Join#(String first) => String.Concat(first, String.Empty);
        public Int32[] Array# = new Int32[1];
        public List<Int32> List# = new List<Int32>();
        public Object Boxed# = new Object();
        public IntPtr Pointer# = IntPtr.Zero;
        public UIntPtr Unsigned# = UIntPtr.Zero;
        """,
        """
        public bool EmptyCompare#(string text) => text == "" || "" == text || text != "";
        public int EmptyLength#(string text) => text.Length == 0 ? 1 : 0;
        public string EmptyDefault#(string text = "") => text;
        public const string EmptyConstant# = "";
        public string EmptyField# = "";
        public string EmptyEmpty#() => string.Empty;
        public int EmptySwitch#(string text) => text switch
        {
            "" => 0,
            _ => 1,
        };
        [Obsolete("")]
        public void EmptyAttribute#()
        {
        }
        public string EmptyConcat#(string text) => text + "";
        """,
        """
        public Nullable<int> NullableLong#() => 1;
        public System.Nullable<int> NullableQualified#() => 1;
        public Nullable<DateTime> NullableStruct#() => null;
        public int? NullableShort#() => 1;
        public T? NullableGeneric#<T>(T value) where T : struct => value;
        public Nullable<T> NullableOpen#<T>(T value) where T : struct => value;
        public bool NullableNested#(List<Nullable<int>> values) => values.Count > 0;
        public bool NullableType#(Type type) => type == typeof(Nullable<>);
        """,
        """
        public struct Point#
        {
            public int X;
            public Point#(int x)
            {
                X = x;
            }
        }
        public struct Plain#
        {
            public int X;
        }
        public int Defaults#()
        {
            var number = new int();
            var guid = new Guid();
            var time = new DateTime();
            var span = new TimeSpan();
            var plain = new Plain#();
            var point = new Point#();
            var explicitPoint = new Point#(1);
            var boolean = new bool();
            return number + guid.ToByteArray().Length + time.Year + span.Hours + plain.X + point.X + explicitPoint.X + (boolean ? 1 : 0);
        }
        """,
        """
        private int first#, second#;
        public static string third#, fourth# = "x";
        private readonly int fifth# = 1, sixth# = 2;
        private int single#;
        private int[] array#, other#;
        """,
        """
        [Obsolete] [System.ComponentModel.Description("x")] public void SameLine#()
        {
        }
        [Obsolete, System.ComponentModel.Description("x")]
        public void Combined#()
        {
        }
        [Obsolete][System.ComponentModel.Description("x")]
        public void Adjacent#()
        {
        }
        [Obsolete]
        [System.ComponentModel.Description("x")]
        public void Separate#()
        {
        }
        [Obsolete] public int Property# { get; set; }
        [NonSerialized] [Obsolete] public int Field#;
        public void Parameter#([System.Diagnostics.CodeAnalysis.NotNull] [System.Diagnostics.CodeAnalysis.AllowNull] string? text)
        {
        }
        """,
        """
        public enum SameLine# { A, B, C }
        public enum Mixed# { A, B,
            C }
        public enum Separate#
        {
            A,
            B,
            C,
        }
        public enum Single# { A }
        public enum Valued# { A = 1, B = 2 }
        public enum Attributes#
        {
            [Obsolete] A, [Obsolete] B,
        }
        """,
        """
        public int Indented#;
            public int Extra#;
          public int Short#;
        public void Method#()
        {
        }
                public void Deep#()
                {
                }
        public interface IIndented#
        {
            void A();
              void B();
        }
        public enum Indentation#
        {
            A,
              B,
                C,
        }
        """,
        """
        public long Suffix# = 1L;
        public long Lower# = 1l;
        public ulong Unsigned# = 1ul;
        public ulong Mixed# = 1Lu;
        public uint Cast# = (uint)1;
        public long CastLong# = (long)1;
        public float CastFloat# = (float)1.5;
        public decimal CastDecimal# = (decimal)1.5;
        public double CastDouble# = (double)1;
        public ulong CastUnsigned# = (ulong)1;
        public byte CastByte# = (byte)1;
        public long Plain# = 1;
        public float Float# = 1.5f;
        public double Lowercase# = 1.5d;
        public decimal Lowercasem# = 1.5m;
        public uint Hex# = 0xFFu;
        public long Negative# = -1L;
        public long CastNegative# = (long)-1;
        """,
        """
        public System.Tuple<int, string> Tuple#() => new System.Tuple<int, string>(1, "a");
        public Tuple<int, string> Create#() => Tuple.Create(1, "a");
        public ValueTuple<int, string> Value#() => new ValueTuple<int, string>(1, "a");
        public (int, string) Good#() => (1, "a");
        public Tuple<int> Single#() => Tuple.Create(1);
        public Tuple<int, int, int, int, int, int, int, Tuple<int>> Large#() => null!;
        public void Items#(Tuple<int, string> tuple)
        {
            var one = tuple.Item1;
            var two = tuple.Item2;
        }
        """,
        """
        public bool Bool#(bool flag, bool? maybe)
        {
            return flag == true || flag != false || true == flag || false != flag || flag == false || maybe == true || maybe == false;
        }
        public bool BoolCall#(string text) => text.Contains("a") == true && text.StartsWith("b") != false;
        public bool BoolEquals#(bool flag) => flag.Equals(true);
        public bool BoolConstant#() => true == true;
        """,
        """
        public bool Or#(int value) => value == 1 || value == 2 || value == 3;
        public bool OrText#(string text) => text == "a" || text == "b";
        public bool OrChar#(char letter) => letter == 'x' || letter == 'y' || letter == 'z';
        public bool OrNot#(int value) => value != 1 && value != 2;
        public bool OrMixed#(int value, int other) => value == 1 || other == 2;
        public bool OrRange#(int value) => value == 1 || value > 5;
        public bool OrConstant#(int value) => value == int.MaxValue || value == int.MinValue;
        public bool OrEnum#(DayOfWeek day) => day == DayOfWeek.Saturday || day == DayOfWeek.Sunday;
        public bool OrSpread#(int value) => value == 1 || value > 100 || value == 2;
        public bool OrCall#(string text) => text.Trim() == "a" || text.Trim() == "b";
        """,
        """
        public int Ternary#(bool flag, int value)
        {
            var one = flag
                ? 1
                : 2;
            var two = flag ?
                1 :
                2;
            var three = flag ? 1
                : 2;
            var four = flag
                ? 1 : 2;
            var five = flag ? 1 :
                2;
            return one + two + three + four + five + value;
        }
        public int TernaryIndented#(bool flag) => flag
        ? 1
        : 2;
        public int TernaryChain#(int value) => value > 0
            ? value > 5
                ? 2
                : 1
            : 0;
        """,
        """
        public int Nested#(int value) => value > 0 ? 1 : value < 0 ? -1 : 0;
        public int NestedTrue#(int value) => value > 0 ? (value > 5 ? 2 : 1) : 0;
        public int NestedParenthesised#(int value) => value > 0 ? 1 : (value < 0 ? -1 : 0);
        public int Flat#(int value) => value > 0 ? 1 : 0;
        public int NestedCondition#(int value) => (value > 0 ? value : -value) > 3 ? 1 : 0;
        """,
    ];

    /// <summary>Statements aimed at SST1100 to SST1199.</summary>
    private static readonly string[] Statements =
    [
        """
        if (5 == a || null == s || 3 < a)
        {
            a++;
        }
        """,
        """
        int first#, second#;
        first# = second# = a;
        a = first#;
        """,
        """
        var flag# = a > 1 ? true : false;
        var other# = !!flag#;
        var inverted# = !(a == 2);
        if (flag# || other# || inverted#)
        {
            a++;
        }
        """,
        """
        var anonymous# = new { a = a, Name = s, Length = xs.Length };
        a += anonymous#.Length;
        """,
        """
        var same# = (int)a;
        var text# = (string)s;
        var boxed# = (object)s;
        a += same# + text#.Length + boxed#.GetHashCode();
        """,
        """
        var plain# = $"text";
        var formatted# = $"{a}";
        a += plain#.Length + formatted#.Length;
        """,
        """
        var list# = new List<int>();
        list#.Add(a);
        list#.Add(a + 1);
        var builder# = new StringBuilder();
        builder#.Capacity = 8;
        a += list#.Count + builder#.Capacity;
        """,
        """
        int result#;
        if (a > 0)
        {
            result# = 1;
        }
        else
        {
            result# = 2;
        }

        a += result#;
        """,
        """
        var name# = typeof(string).Name;
        var length# = s != null ? s.Length : 0;
        var text# = s != null ? s : "none";
        if (s == null)
        {
            s = "none";
        }

        a += name#.Length + length# + text#.Length;
        """,
        """
        var bell# = "bell\u0007";
        var escape# = '\x1b';
        var grouped# = 1_00_0;
        var large# = 1000000;
        var hex# = 0xFFFFFFFF;
        a += bell#.Length + escape# + grouped# + large# + (int)hex#;
        """,
        """
        System.Console.WriteLine(a);
        System.String joined# = System.String.Join(",", xs);
        global::System.Console.WriteLine(joined#);
        var length# = System.Math.Abs(a);
        a += length#;
        """,
        """
        if (a > 1)
        {
        }
        else
        {
        }
        """,
        """
        switch (a)
        {
            case 1:
                a++;
                break;
            default:
                break;
        }
        """,
        """
        foreach (var x# in xs)
        {
            a += x#;
            continue;
        }
        """,
        """
        if (a > 1);
        a++;;
        """,
        """
        ##region Statement region#
        a++;
        ##endregion
        """,
        """
        String text# = s;
        Int32 number# = a;
        System.Int32 qualified# = a;
        a += text#.Length + number# + qualified#;
        """,
        """
        var empty# = s == "";
        var other# = "" == s;
        var length# = s.Length == 0;
        const string constant# = "";
        string value# = "";
        if (empty# || other# || length# || constant# == value#)
        {
            a++;
        }
        """,
        """
        Nullable<int> nullable# = a;
        System.Nullable<int> qualified# = a;
        a += nullable#.Value + qualified#.Value;
        """,
        """
        var number# = new int();
        var guid# = new Guid();
        var time# = new DateTime();
        a += number# + guid#.ToByteArray().Length + time#.Year;
        """,
        """
        var big# = 1L;
        var lower# = 1l;
        var cast# = (long)a;
        var unsigned# = (uint)1;
        var wide# = (double)1;
        a += (int)(big# + lower# + cast# + unsigned# + (long)wide#);
        """,
        """
        var tuple# = System.Tuple.Create(1, "a");
        var value# = new ValueTuple<int, string>(1, "a");
        a += tuple#.Item1 + value#.Item1;
        """,
        """
        var flag# = a > 1;
        if (flag# == true || flag# != false || true == flag# || flag# == false)
        {
            a++;
        }
        """,
        """
        if (a == 1 || a == 2 || a == 3)
        {
            a++;
        }
        if (s == "a" || s == "b")
        {
            a--;
        }
        """,
        """
        var ternary# = a > 0
            ? 1
            : 2;
        var wrapped# = a > 0 ?
            1 :
            2;
        a += ternary# + wrapped#;
        """,
        """
        var nested# = a > 0 ? 1 : a < 0 ? -1 : 0;
        var inner# = a > 0 ? (a > 5 ? 2 : 1) : 0;
        a += nested# + inner#;
        """,
        """
        void Layout#(int first,
            int second)
        {
            a += first + second;
        }

        Layout#(1, 2);
        """,
        """
        // var commented# = 1;
        // commented#++;
        a++;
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
