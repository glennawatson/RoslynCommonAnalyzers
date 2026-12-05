// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the same analyzers as <see cref="ModernSyntaxRulesSst2201ToSst2287FuzzTests"/> with a further set of generated snippets.</summary>
public class ModernSyntaxRulesSst2201ToSst2287StatementsFuzzTests
{
    /// <summary>The analyzers and code fixes of this category in the batch.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(EnumSwitchCoverageAnalyzer),
            typeof(Sst2242EnumSwitchStatementMappingAnalyzer),
            typeof(ExpressionBodyAnalyzer),
            typeof(ModernSyntaxFlowAnalyzer),
            typeof(ModernSyntaxPreferenceAnalyzer),
            typeof(ModernSyntaxReadabilityAnalyzer),
            typeof(ModernSyntaxStyleAnalyzer),
            typeof(ModernSyntaxValueAnalyzer),
            typeof(NullableSyntaxCleanupAnalyzer),
            typeof(Sst2201PreferSwitchExpressionAnalyzer),
            typeof(Sst2234NullableShorthandAnalyzer),
            typeof(Sst2238NestedPropertyPatternAnalyzer),
            typeof(Sst2239MethodGroupAnalyzer),
            typeof(Sst2241PrimaryConstructorStorageAnalyzer),
            typeof(Sst2244UppercaseLiteralSuffixAnalyzer),
            typeof(Sst2245UseWhileOverForAnalyzer),
            typeof(Sst2246ChainedConditionalToSwitchAnalyzer),
            typeof(Sst2247MemberCopyDeconstructionAnalyzer),
            typeof(Sst2248UseComparisonPatternAnalyzer),
            typeof(Sst2249UseInterpolatedStringAnalyzer),
            typeof(Sst2250JoinDeclarationAndAssignmentAnalyzer),
            typeof(Sst2254ExplicitObjectCreationTypeAnalyzer),
            typeof(Sst2255UseIsNullOrEmptyAnalyzer),
            typeof(Sst2256UseInstanceExtensionInvocationAnalyzer),
            typeof(Sst2257SimplifyLambdaBodyAnalyzer),
            typeof(Sst2258RemoveRedundantDelegateCreationAnalyzer),
            typeof(Sst2259RemoveStrayEmptyStatementAnalyzer),
            typeof(Sst2260RemoveRedundantAsCastAnalyzer),
            typeof(Sst2261UseExclusiveOrAnalyzer),
            typeof(Sst2262UseRegularStringLiteralAnalyzer),
            typeof(Sst2263HoistLoopConditionAnalyzer),
            typeof(Sst2264UseNamedEnumMemberAnalyzer),
            typeof(Sst2265FoldFluentCallChainAnalyzer),
            typeof(Sst2266InlineSingleUseLocalAnalyzer),
            typeof(Sst2267InfiniteLoopStyleAnalyzer),
            typeof(Sst2268ObjectCreationParenthesesAnalyzer),
            typeof(Sst2269ConditionalConditionParenthesesAnalyzer),
            typeof(Sst2270ArrayCreationTypeStyleAnalyzer),
            typeof(Sst2271VarStyleAnalyzer),
            typeof(Sst2272EnumFlagValueStyleAnalyzer),
            typeof(Sst2273PreferGuardClauseAnalyzer),
            typeof(Sst2274AsAssignmentToIsPatternAnalyzer),
            typeof(Sst2282ReferenceEqualsNullPatternAnalyzer),
            typeof(Sst2283FoldGuardIntoAssignedValueAnalyzer),
            typeof(Sst2284UseIncrementOperatorAnalyzer),
            typeof(Sst2285FoldNullCheckIntoConditionalAccessAnalyzer),
            typeof(Sst2286RedundantStringToStringAnalyzer),
            typeof(Sst2287UseForOverWhileAnalyzer),
        ],
        [
            typeof(EnumSwitchCoverageCodeFixProvider),
            typeof(ExpressionBodyCodeFixProvider),
            typeof(ModernSyntaxFlowCodeFixProvider),
            typeof(ModernSyntaxPreferenceCodeFixProvider),
            typeof(ModernSyntaxReadabilityCodeFixProvider),
            typeof(ModernSyntaxStyleCodeFixProvider),
            typeof(ModernSyntaxValueCodeFixProvider),
            typeof(NullableSyntaxCleanupCodeFixProvider),
            typeof(Sst2201PreferSwitchExpressionCodeFixProvider),
            typeof(Sst2234NullableShorthandCodeFixProvider),
            typeof(Sst2238NestedPropertyPatternCodeFixProvider),
            typeof(Sst2239MethodGroupCodeFixProvider),
            typeof(Sst2241PrimaryConstructorStorageCodeFixProvider),
            typeof(Sst2244UppercaseLiteralSuffixCodeFixProvider),
            typeof(Sst2245UseWhileOverForCodeFixProvider),
            typeof(Sst2246ChainedConditionalToSwitchCodeFixProvider),
            typeof(Sst2247MemberCopyDeconstructionCodeFixProvider),
            typeof(Sst2248UseComparisonPatternCodeFixProvider),
            typeof(Sst2249UseInterpolatedStringCodeFixProvider),
            typeof(Sst2250JoinDeclarationAndAssignmentCodeFixProvider),
            typeof(Sst2254ExplicitObjectCreationTypeCodeFixProvider),
            typeof(Sst2255UseIsNullOrEmptyCodeFixProvider),
            typeof(Sst2256UseInstanceExtensionInvocationCodeFixProvider),
            typeof(Sst2257SimplifyLambdaBodyCodeFixProvider),
            typeof(Sst2258RemoveRedundantDelegateCreationCodeFixProvider),
            typeof(Sst2259RemoveStrayEmptyStatementCodeFixProvider),
            typeof(Sst2260RemoveRedundantAsCastCodeFixProvider),
            typeof(Sst2261UseExclusiveOrCodeFixProvider),
            typeof(Sst2262UseRegularStringLiteralCodeFixProvider),
            typeof(Sst2263HoistLoopConditionCodeFixProvider),
            typeof(Sst2264UseNamedEnumMemberCodeFixProvider),
            typeof(Sst2265FoldFluentCallChainCodeFixProvider),
            typeof(Sst2266InlineSingleUseLocalCodeFixProvider),
            typeof(Sst2267InfiniteLoopStyleCodeFixProvider),
            typeof(Sst2268ObjectCreationParenthesesCodeFixProvider),
            typeof(Sst2269ConditionalConditionParenthesesCodeFixProvider),
            typeof(Sst2270ArrayCreationTypeStyleCodeFixProvider),
            typeof(Sst2271VarStyleCodeFixProvider),
            typeof(Sst2272EnumFlagValueStyleCodeFixProvider),
            typeof(Sst2273PreferGuardClauseCodeFixProvider),
            typeof(Sst2274AsAssignmentToIsPatternCodeFixProvider),
            typeof(Sst2282ReferenceEqualsNullPatternCodeFixProvider),
            typeof(Sst2283FoldGuardIntoAssignedValueCodeFixProvider),
            typeof(Sst2284UseIncrementOperatorCodeFixProvider),
            typeof(Sst2285FoldNullCheckIntoConditionalAccessCodeFixProvider),
            typeof(Sst2286RedundantStringToStringCodeFixProvider),
            typeof(Sst2287UseForOverWhileCodeFixProvider),
        ]);

    /// <summary>Statements aimed at SST2201 to SST2287.</summary>
    private static readonly string[] Statements =
    [
        """
        switch (a)
        {
            case 1:
                a = 10;
                break;
            case 2:
                a = 20;
                break;
            default:
                a = 0;
                break;
        }
        """,
        "var tail# = s.Substring(1);",
        "var head# = s.Substring(0, 1);",
        "var last# = xs.Length > 0 ? xs[xs.Length - 1] : 0;",
        "var list# = new List<int>(); var newest# = list#.Count > 0 ? list#[list#.Count - 1] : 0;",
        "var numbers# = new List<int>();",
        "List<int> typed# = new List<int>();",
        "Dictionary<string, int> map# = new Dictionary<string, int>();",
        "var inferred# = new Dictionary<string, List<int>>();",
        "int? maybe# = a; a = maybe#.GetValueOrDefault();",
        "Nullable<int> verbose# = a; a = verbose#.Value;",
        """
        void Local#(int value)
        {
            a += value;
        }

        Local#(1);
        """,
        "int Twice#(int v) { return v * 2; } a = Twice#(a);",
        "var mapped# = xs.Select(x => Math.Abs(x)).ToArray();",
        """
        int Square#(int v) => v * v;
        var squares# = xs.Select(x => Square#(x)).ToArray();
        """,
        """
        long ticks# = 1l;
        ulong mask# = 1ul;
        float ratio# = 1.5f;
        decimal price# = 1m;
        uint small# = 1u;
        double wide# = 1d;
        long hex# = 0xFFl;
        a += (int)ticks#;
        """,
        """
        long upper# = 1L;
        ulong upperMask# = 1UL;
        float upperRatio# = 1.5F;
        decimal upperPrice# = 1M;
        """,
        """
        int i# = 0;
        for (; i# < 10; )
        {
            i#++;
        }
        """,
        """
        for (; a < 10; )
        {
            a++;
        }
        """,
        """
        int n# = 0;
        while (n# < xs.Length)
        {
            a += xs[n#];
            n#++;
        }
        """,
        """
        var d# = a == 1 ? "one" : a == 2 ? "two" : "other";
        a += d#.Length;
        """,
        """
        var e# = s == "a" ? 1 : s == "b" ? 2 : 3;
        a += e#;
        """,
        """
        var pair# = (1, 2);
        var first# = pair#.Item1;
        var second# = pair#.Item2;
        a += first# + second#;
        """,
        """
        var other# = a + 1;
        var temp# = a;
        a = other#;
        other# = temp#;
        """,
        """
        var named# = (a: a, s: s);
        a += named#.a;
        """,
        """
        var plain# = (a, s);
        a += plain#.a;
        """,
        "var ok# = a >= 0 && a <= 9;",
        "var outside# = a < 0 || a > 100;",
        "var either# = a != 3 && a != 5;",
        """
        var msg# = string.Format("{0}-{1}", a, s);
        a += msg#.Length;
        """,
        """
        var hello# = "Hello " + s + "!";
        a += hello#.Length;
        """,
        """
        var concat# = string.Concat("x", s);
        a += concat#.Length;
        """,
        """
        int total#;
        total# = a * 2;
        a = total#;
        """,
        """
        string text#;
        text# = s;
        a += text#.Length;
        """,
        """
        int branch#;
        if (a > 1)
        {
            branch# = 1;
        }
        else
        {
            branch# = 2;
        }

        a += branch#;
        """,
        """
        int stays#;
        stays# = 1;
        stays# += 1;
        a += stays#;
        """,
        "var empty# = s == null || s.Length == 0;",
        "var has# = s != null && s != \"\";",
        "var blank# = s == null || s == string.Empty;",
        "var counted# = Enumerable.Count(xs);",
        "var listed# = Enumerable.ToList(xs);",
        "var selected# = Enumerable.Select(xs, x => x + 1).ToArray();",
        """
        Func<int, int> block# = x => { return x + 1; };
        a = block#(a);
        """,
        """
        Action noisy# = () => { Console.WriteLine(); };
        noisy#();
        """,
        """
        Action created# = new Action(Local#);
        void Local#() { a++; }
        created#();
        """,
        """
        Func<int, int> square# = new Func<int, int>(x => x * x);
        a = square#(a);
        """,
        """
        EventHandler handler# = new EventHandler((o, e) => { a++; });
        handler#(null, EventArgs.Empty);
        """,
        ";",
        """
        if (a > 1)
        {
            a++;
        };
        """,
        "var same# = s as string;",
        "var plain# = (object)s as object;",
        """
        var p# = a > 1;
        var q# = s == null;
        var diff# = (p# && !q#) || (!p# && q#);
        var apart# = p# != q#;
        """,
        """"
        var raw# = """plain text""";
        a += raw#.Length;
        """",
        """"
        var multi# = """
            line one
            line two
            """;
        a += multi#.Length;
        """",
        """
        while (true)
        {
            if (a <= 0)
            {
                break;
            }

            a--;
        }
        """,
        """
        var sb# = new StringBuilder();
        sb#.Append("a");
        sb#.Append("b");
        a += sb#.Length;
        """,
        """
        var builder# = new StringBuilder();
        builder#.Append(a);
        builder#.AppendLine();
        a += builder#.Length;
        """,
        """
        var sum# = a + 1;
        a = sum# * 2;
        """,
        """
        var one# = s.Length;
        a += one#;
        """,
        """
        for (;;)
        {
            if (a > 5)
            {
                break;
            }

            a++;
        }
        """,
        """
        while (true)
        {
            a++;
            if (a > 5)
            {
                break;
            }
        }
        """,
        """
        do
        {
            a++;
            if (a > 5)
            {
                break;
            }
        }
        while (true);
        """,
        "var created# = new List<int>() { 1, 2 };",
        "var sized# = new StringBuilder() { Capacity = 4 };",
        "var indexed# = new Dictionary<string, int>() { [\"a\"] = 1 };",
        "var braces# = new List<int> { 1 };",
        "a = (a > 1) ? 1 : 2;",
        "a = a > 1 ? 1 : 2;",
        "a = (a > 1 && a < 5) ? 1 : 2;",
        "var explicitArray# = new int[] { 1, 2 };",
        "var implicitArray# = new[] { 1, 2 };",
        "int[] initializer# = { 1, 2 };",
        "var strings# = new string[] { s };",
        "var sized# = new int[3];",
        "var jagged# = new int[][] { new int[] { 1 } };",
        "int n# = 1; a += n#;",
        "string t# = \"x\"; a += t#.Length;",
        "(int, string) tuple# = (1, \"x\"); a += tuple#.Item1;",
        """
        foreach (int v# in xs)
        {
            a += v#;
        }
        """,
        """
        foreach (var v# in xs)
        {
            a += v#;
        }
        """,
        """
        if (a > 1)
        {
            a++;
            a++;
        }
        """,
        """
        object o# = s;
        var str# = o# as string;
        if (str# != null)
        {
            a += str#.Length;
        }
        """,
        "var m# = object.ReferenceEquals(s, null);",
        "var present# = !object.ReferenceEquals(s, null);",
        "a += 1;",
        "a -= 1;",
        "a = a + 1;",
        "a = a - 1;",
        "a += 2;",
        "xs[0] += 1;",
        "var h# = s != null && s.Length > 0;",
        "var contains# = s != null && s.Contains(\"x\");",
        "var len# = s != null ? s.Length : 0;",
        "bool? r# = a > 1; var ready# = r# != null && r#.Value;",
        "var l# = \"id: \" + s.ToString();",
        "var sl# = s.ToString().Length;",
        "var il# = $\"{s.ToString()}\";",
        "var nf# = a!;",
        "var nfl# = s!.Length;",
        "var literal# = \"x\"!;",
        "var nameOf# = nameof(s)!;",
        "var interpolated# = $\"Value: {a.ToString(\"X\")}\";",
        "var padded# = $\"Value: {a,5}\";",
        "var utf8# = System.Text.Encoding.UTF8.GetBytes(\"GET\");",
        "_ = int.TryParse(s, out _);",
        "(_, _) = (1, 2);",
        "Func<int, int, int> discards# = (_, _) => 1;",
        "Func<int, int, int> typed# = (int l, int r) => l + r;",
        """
        var set# = new HashSet<int>();
        set#.Add(a);
        """,
        """
        var removable# = new List<int>();
        removable#.Remove(a);
        """,
        """
        var v# = 1;
        v# = 2;
        a += v#;
        """,
        """
        int w# = a;
        w# = a + 1;
        a += w#;
        """,
        """
        string? c# = s;
        if (c# == null)
        {
            c# = "x";
        }

        a += c#.Length;
        """,
        """
        string? coalesce# = s;
        coalesce# = coalesce# ?? "y";
        a += coalesce#.Length;
        """,
        """
        var anon# = new { A = a, B = s };
        a += anon#.A;
        """,
        """
        foreach (int item# in new System.Collections.ArrayList { 1, 2 })
        {
            a += item#;
        }
        """,
        """
        foreach (long wide# in xs)
        {
            a += (int)wide#;
        }
        """,
        "var half# = (double)(a / 2);",
        "var wide# = (long)(a * a);",
        "var third# = (float)(a / 3);",
        "var exact# = (double)a / 2;",
        """
        var folded# = s;
        if (folded# == null)
        {
            folded# = "d";
        }

        a += folded#.Length;
        """,
        """
        Func<int, int> inc# = x => x + 1;
        a = inc#(a);
        """,
        """
        Func<int, int> legacy# = delegate(int x) { return x; };
        a = legacy#(a);
        """,
        """
        Action act# = () => { a++; };
        act#();
        """,
        "var isObject# = s is object;",
        "var notNull# = !(s is null);",
        "var isString# = s is string;",
        "var negated# = !(s is string);",
        "var unbound# = nameof(List<int>);",
        "var unboundPair# = nameof(Dictionary<string, int>);",
        "var openType# = typeof(List<>);",
        "var closedType# = typeof(List<int>);",
        """
        ##nullable enable
        ##nullable enable
        var repeated# = s;
        a += repeated#.Length;
        """,
        """
        ##nullable disable
        string legacy# = s;
        ##nullable restore
        a += legacy#.Length;
        """,
        """
        ##nullable restore
        a += s.Length;
        """,
        "a = a %% 3 + xs.Length %% 2;",
        "var even# = a %% 2 == 0;",
        """
        string? lazy# = null;
        lazy# ??= s;
        a += lazy#.Length;
        """,
        """
        try
        {
            a++;
        }
        catch (Exception ex#) when (ex# is not null)
        {
            a--;
        }
        """,
        """
        var first# = 0;
        while (first# < a)
        {
            var count# = Math.Min(a - first#, 7);
            Console.WriteLine(count#);
            first# += count#;
        }
        """,
        """
        var cursor# = 0;
        var width# = 3;
        while (cursor# < xs.Length)
        {
            Console.WriteLine(xs[cursor#]);
            cursor# += width#;
        }
        """,
        """
        var index# = 0;
        while (index# < xs.Length)
        {
            Console.WriteLine(xs[index#]);
            index#++;
        }
        """,
        """
        var remaining# = a;
        while (remaining# > 0)
        {
            var chunk# = remaining# / 2 + 1;
            a += chunk#;
            remaining# -= chunk#;
        }
        """,
        """
        var position# = 0;
        while (position# < s.Length)
        {
            var next# = position# + 1;
            a += s[position#];
            position# = next#;
        }
        """,
    ];

    /// <summary>Top-level types aimed at SST2256, which needs a real extension method.</summary>
    private static readonly string[] Types =
    [
        """
        public static class Extensions#
        {
            public static string Wrap#(this string value, string prefix) => prefix + value;

            public static int Twice#(this int value) => value * 2;
        }

        public static class Consumer#
        {
            public static string Make(string s) => Extensions#.Wrap#(s, ">");

            public static int Double(int a) => Extensions#.Twice#(a);

            public static string Instance(string s) => s.Wrap#(">");
        }
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith([], Statements, Types), Set, cancellationToken);
}
