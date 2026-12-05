// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the same analyzers as <see cref="ReadabilityRulesSst1106ToSst1199FuzzTests"/> with a further set of generated snippets.</summary>
public class ReadabilityRulesSst1106ToSst1199Members2FuzzTests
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
        public int ChooseElse#(bool flag)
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
        """,
        """
        public int ChooseAssign#(bool flag)
        {
            var value = 0;
            if (flag)
            {
                value = 1;
            }
            else
            {
                value = 2;
            }

            return value;
        }
        """,
        """
        public static string TypeName#() => typeof(%).Name;
        """,
        """
        public static string GenericTypeName#() => typeof(List<int>).Name;
        """,
        """
        public static string FullName#() => typeof(string).FullName!;
        """,
        """
        public sealed record Point#(int X, int Y) { }
        """,
        """
        public sealed record Empty#() { }
        """,
        """
        public record struct Pair#(int A, int B) { }
        """,
        """
        public sealed record Commented#(int X)
        {
            // nothing here
        }
        """,
        """
        public sealed record WithBody#(int X)
        {
            public int Y => X;
        }
        """,
        """
        public sealed record Semicolon#(int X);
        """,
        """
        public record Base#(int X);

        public sealed record Inherited#(int X, int Y) : Base#(X) { }
        """,
        """
        public sealed class Assert#
        {
            public static void Equal(bool expected, bool actual) { }

            public static void AreEqual(bool expected, bool actual) { }

            public static void True(bool condition) { }
        }

        public void LookalikeAssertions#(bool flag)
        {
            Assert#.Equal(true, flag);
            Assert#.AreEqual(false, flag);
        }
        """,
        """
        public static string Qualified#() => typeof(System.Text.StringBuilder).Name;
        public static string Global#() => typeof(global::System.IO.Stream).Name;
        public static string OpenGeneric#() => typeof(List<>).Name;
        public static string Parameter#<T>() => typeof(T).Name;
        public static string Nullable#() => typeof(int?).Name;
        public static string Array#() => typeof(int[]).Name;
        public static string Keyword#() => typeof(int).Name;
        public static string Own#() => typeof(Named#).Name;

        private sealed class Named#
        {
        }
        """,
        """
        public (int, int) Made#() => new ValueTuple<int, int>(1, 2);
        public ValueTuple<int, int> Shape#(ValueTuple<int, int> input) => input;
        public ValueTuple<int> One#() => new ValueTuple<int>(1);
        public static ValueTuple<int, int> Empty#() => default;
        public ValueTuple<int, int> Created#() => new ValueTuple<int, int>(1, 2);
        public ValueTuple<int, ValueTuple<int, int>> Nested#() => new ValueTuple<int, ValueTuple<int, int>>(1, new ValueTuple<int, int>(2, 3));
        public ValueTuple<int, int, int, int, int, int, int, ValueTuple<int, int>> Rest#() =>
            new ValueTuple<int, int, int, int, int, int, int, ValueTuple<int, int>>(1, 2, 3, 4, 5, 6, 7, new ValueTuple<int, int>(8, 9));
        """,
    ];

    /// <summary>Statements aimed at SST1106 to SST1199.</summary>
    private static readonly string[] Statements =
    [
        """
        a++;
        ;
        """,
        """
        if (a > 1) { a++; };
        """,
        """
        for (var i# = 0; i# < xs.Length; i#++) ;
        """,
        """
        static int Local#
            (int x) => x;
        a = Local#(a);
        """,
        """
        var sum# = Math.Max(a +
            1, 2);
        a = sum#;
        """,
        """
        var big# = 1_00_0;
        var hex# = 0xFF_F_FF;
        a += big# + hex#;
        """,
        """
        var money# = 1_2345.67_8m;
        a += (int)money#;
        """,
        """
        var binary# = 0b1_0_1;
        a += binary#;
        """,
        """
        Int32 number# = a;
        String text# = s;
        Object boxed# = text#;
        a = number# + boxed#.GetHashCode();
        """,
        """
        System.Int32 qualified# = a;
        a = qualified# + Int32.MaxValue - Int32.MaxValue;
        """,
        """
        Nullable<int> maybe# = a;
        a = maybe#.GetValueOrDefault();
        """,
        """
        System.Nullable<long> maybeLong# = a;
        a = (int)maybeLong#.GetValueOrDefault();
        """,
        """
        Nullable<DateTime> maybeDate# = null;
        a += maybeDate#.HasValue ? 1 : 0;
        """,
        """
        static void Constrained#<T, U>() where T : class where U : struct { }
        Constrained#<string, int>();
        """,
        """
        static void Own#<T, U>()
            where T : class
            where U : struct
        {
        }
        Own#<string, int>();
        """,
        """
        {
            a++;
        }
        """,
        """
        {
            var scoped# = a;
            a = scoped# + 1;
        }
        """,
        """
        var longValue# = (long)1;
        var floatValue# = (float)1;
        var doubleValue# = (double)1.5;
        var decimalValue# = (decimal)1.5;
        a += (int)(longValue# + floatValue# + doubleValue# + (double)decimalValue#);
        """,
        """
        var unsigned# = (uint)1;
        var unsignedLong# = (ulong)1;
        a += (int)(unsigned# + unsignedLong#);
        """,
        """
        var hexLong# = (long)0x10;
        a += (int)hexLong#;
        """,
        """
        var pair# = new ValueTuple<int, int>(a, 1);
        a = pair#.Item1;
        """,
        """
        ValueTuple<int, string> typed# = (a, s);
        a = typed#.Item1;
        """,
        """
        (int Count, int Total) data# = (a, 2);
        a = data#.Item1;
        """,
        """
        var tuple# = (First: a, Second: 2);
        a = tuple#.Item2;
        """,
        """
        var plain# = (a, 2);
        a = plain#.Item1;
        """,
        """
        var enabled# = a > 1;
        if (enabled# == true)
        {
            a++;
        }
        """,
        """
        var ready# = a > 1;
        if (ready# == false)
        {
            a--;
        }
        """,
        """
        var flag# = a > 1;
        if (flag# != true && flag# != false)
        {
            a++;
        }
        """,
        """
        switch (a)
        {
            case 1:
            case 2:
                a = 0;
                break;
            default:
                a = 1;
                break;
        }
        """,
        """
        var either# = a == 1 || a == 2 || a == 3;
        if (either#)
        {
            a++;
        }
        """,
        """
        var orPattern# = a is 1 || a is 2;
        if (orPattern#)
        {
            a++;
        }
        """,
        """
        if (a > 1) { a++; } if (a > 2) { a--; }
        """,
        """
        if (a > 1) { a++; } else { a--; } if (a > 2) { a--; }
        """,
        """
        if (a > 1) { a++; } else if (a > 0) { a--; } if (a > 2) { a--; }
        """,
        """
        var chosen# = a > 1
            ? 1 : 2;
        a = chosen#;
        """,
        """
        var chosenSplit# = a > 1 ?
            1 : 2;
        a = chosenSplit#;
        """,
        """
        object boxed# = s;
        var missing# = boxed# == null;
        var present# = boxed# != null;
        a += missing# && !present# ? 1 : 0;
        """,
        """
        var stringMissing# = s == null;
        var reversedMissing# = null == s;
        var patternMissing# = s is null;
        a += stringMissing# || reversedMissing# || patternMissing# ? 1 : 0;
        """,
        """
        var notEqual# = !(a == 5);
        var notLess# = !(a < 3);
        a += notEqual# || notLess# ? 1 : 0;
        """,
        """
        var notNull# = !(s == null);
        a += notNull# ? 1 : 0;
        """,
        """
        var alreadyInverted# = !(a > 1 && a < 5);
        a += alreadyInverted# ? 1 : 0;
        """,
        """
        if (a > 1) { a++; } else { }
        """,
        """
        if (a > 1)
        {
            a++;
        }
        else if (a < 0)
        {
            a--;
        }
        else
        {
        }
        """,
        """
        var positive# = a > 0 ? true : false;
        var negative# = a > 0 ? false : true;
        a += positive# && negative# ? 1 : 0;
        """,
        """
        var greeting# = $"hello";
        a += greeting#.Length;
        """,
        """
        var verbatimGreeting# = $@"hello";
        a += verbatimGreeting#.Length;
        """,
        """
        var interpolated# = $"value {a}";
        a += interpolated#.Length;
        """,
        """
        var verbatim# = @"hello";
        a += verbatim#.Length;
        """,
        """
        var path# = @"c:\temp";
        a += path#.Length;
        """,
        """
        a = a + 1;
        a = a - 1;
        a = a * 2;
        a = a / 2;
        a = a << 1;
        a = a >> 1;
        a = a & 3;
        a = a | 1;
        a = a ^ 1;
        """,
        """
        var text# = s;
        text# = text# + "x";
        a += text#.Length;
        """,
        """
        a = 1 + a;
        a = (a + 1) * 2;
        a = a + a;
        """,
        """
        xs[0] = xs[0] + 1;
        xs[a] = xs[a] * 2;
        """,
        """
        var zero# = 0 == a;
        var smaller# = 1 < a;
        var named# = "x" == s;
        var nothing# = null != s;
        a += zero# || smaller# || named# || nothing# ? 1 : 0;
        """,
        """
        var d# = default(int);
        a += d#;
        """,
        """
        int typed# = default(int);
        string? text# = default(string);
        a += typed# + (text# is null ? 0 : 1);
        """,
        """
        var truth# = a > 0;
        var doubled# = !!truth#;
        var tripled# = !!!truth#;
        var wrapped# = !(!truth#);
        a += doubled# || tripled# || wrapped# ? 1 : 0;
        """,
        """
        a = a;
        """,
        """
        s = s;
        """,
        """
        xs[0] = xs[0];
        """,
        """
        var sb# = new StringBuilder();
        sb#.Capacity = 16;
        sb#.Length = 0;
        a += sb#.Capacity;
        """,
        """
        var list# = new List<int>();
        list#.Add(a);
        list#.Add(1);
        a = list#.Count;
        """,
        """
        var picked# = s == null ? "default" : s;
        var pickedReversed# = s != null ? s : "default";
        a += picked#.Length + pickedReversed#.Length;
        """,
        """
        var trimmed# = s == null ? null : s.Trim();
        a += trimmed# is null ? 0 : 1;
        """,
        """
        int? length# = s == null ? null : s.Length;
        a += length# ?? 0;
        """,
        """
        var value# = 0;
        if (a > 1)
        {
            value# = 1;
        }
        else
        {
            value# = 2;
        }

        a += value#;
        """,
        """
        var typeName# = typeof(string).Name;
        a += typeName#.Length;
        """,
        """
        var stream# = typeof(System.IO.Stream).Name;
        var qualified# = typeof(global::System.Text.StringBuilder).Name;
        a += stream#.Length + qualified#.Length;
        """,
        """
        ;
        a++;;
        """,
        """
        for (var i# = 0; i# < a; i#++)
        {
            ;
        }

        if (a > 1)
        {
            ;
        }
        """,
        """
        var tuple# = new ValueTuple<int, string>(a, s);
        var single# = new ValueTuple<int>(a);
        a = tuple#.Item1 + single#.Item1;
        """,
        """
        ValueTuple<int, int> pair# = ValueTuple.Create(a, 2);
        a = pair#.Item2;
        """,
        """
        (int Count, int Total) named# = (Count: a, Total: 2);
        (int Total, int Count) swapped# = (Count: a, Total: 2);
        a = named#.Count + swapped#.Total;
        """,
        """
        var length# = xs.Length;
        var inferred# = (a, length#);
        (int a, int length) declared# = (a, length#);
        a = inferred#.Item1 + declared#.length;
        """,
        """
        var (left#, right#) = (a, s);
        (int First, string Second) split# = (left#, right#);
        a = split#.First;
        """,
        """
        (int Item1, int Item2) positional# = (a, 2);
        a = positional#.Item1 + positional#.Item2;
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
