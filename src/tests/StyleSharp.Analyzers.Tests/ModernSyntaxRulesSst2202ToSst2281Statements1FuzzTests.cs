// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the same analyzers as <see cref="ModernSyntaxRulesSst2202ToSst2281FuzzTests"/> with a further set of generated snippets.</summary>
public class ModernSyntaxRulesSst2202ToSst2281Statements1FuzzTests
{
    /// <summary>The modern syntax analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(EnumSwitchCoverageAnalyzer),
            typeof(ExpressionBodyAnalyzer),
            typeof(ModernSyntaxFlowAnalyzer),
            typeof(ModernSyntaxPreferenceAnalyzer),
            typeof(ModernSyntaxReadabilityAnalyzer),
            typeof(ModernSyntaxStyleAnalyzer),
            typeof(ModernSyntaxValueAnalyzer),
            typeof(NullableSyntaxCleanupAnalyzer),
            typeof(Sst2234NullableShorthandAnalyzer),
            typeof(Sst2239MethodGroupAnalyzer),
            typeof(Sst2240ConditionalDelegateInvocationAnalyzer),
            typeof(Sst2241PrimaryConstructorStorageAnalyzer),
            typeof(Sst2242EnumSwitchStatementMappingAnalyzer),
            typeof(Sst2243UseRawStringLiteralAnalyzer),
            typeof(Sst2247MemberCopyDeconstructionAnalyzer),
            typeof(Sst2248UseComparisonPatternAnalyzer),
            typeof(Sst2249UseInterpolatedStringAnalyzer),
            typeof(Sst2252NestedSwitchAnalyzer),
            typeof(Sst2254ExplicitObjectCreationTypeAnalyzer),
            typeof(Sst2255UseIsNullOrEmptyAnalyzer),
            typeof(Sst2256UseInstanceExtensionInvocationAnalyzer),
            typeof(Sst2257SimplifyLambdaBodyAnalyzer),
            typeof(Sst2258RemoveRedundantDelegateCreationAnalyzer),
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
            typeof(Sst2234NullableShorthandCodeFixProvider),
            typeof(Sst2239MethodGroupCodeFixProvider),
            typeof(Sst2241PrimaryConstructorStorageCodeFixProvider),
            typeof(Sst2243UseRawStringLiteralCodeFixProvider),
            typeof(Sst2247MemberCopyDeconstructionCodeFixProvider),
            typeof(Sst2248UseComparisonPatternCodeFixProvider),
            typeof(Sst2249UseInterpolatedStringCodeFixProvider),
            typeof(Sst2254ExplicitObjectCreationTypeCodeFixProvider),
            typeof(Sst2255UseIsNullOrEmptyCodeFixProvider),
            typeof(Sst2256UseInstanceExtensionInvocationCodeFixProvider),
            typeof(Sst2257SimplifyLambdaBodyCodeFixProvider),
            typeof(Sst2258RemoveRedundantDelegateCreationCodeFixProvider),
        ]);

    /// <summary>Statements aimed at SST2202 to SST2281.</summary>
    private static readonly string[] Statements =
    [
        "List<int> list# = new List<int>();",
        "Dictionary<string, List<int>> dict# = new Dictionary<string, List<int>>();",
        "StringBuilder builder# = new StringBuilder(8);",
        "object obj# = new object();",
        "IDisposable disposable# = new MemoryStream();",
        "Func<int> factory# = new Func<int>(() => 1);",
        "KeyValuePair<int, int> pair# = new KeyValuePair<int, int>(1, 2);",
        "List<int> init# = new List<int> { 1, 2 };",
        "var inferred# = new List<int>();",
        """
        List<int>? nothing# = null;
        List<int> chosen# = nothing# ?? new List<int>();
        """,
        "List<int> conditional# = a > 1 ? new List<int>() : new List<int>(1);",
        "string text# = new string('a', 2);",
        "int? maybe# = new int?(1);",
        "List<int> explicitNew# = new();",
        "Dictionary<string, int> comparer# = new(StringComparer.Ordinal);",
        "StringBuilder sb# = new();",
        "object plain# = new();",
        "List<int> items# = new() { 1, 2 };",
        "(int, List<int>) tuple# = (1, new());",
        "List<int>[] arrays# = { new(), new() };",
        "using StringWriter writer# = new();",
        "IList<int> iface# = new List<int>();",
        "a += xs[xs.Length - 1];",
        "xs[xs.Length - 1] = a;",
        "a += s[s.Length - 2];",
        "a += xs[xs.Length - a];",
        "a += xs[(xs.Length - 1)];",
        "a += xs[xs.Length - xs[0]];",
        "a += xs[xs.Length - 0];",
        """
        var other# = new int[2];
        a += other#[xs.Length - 1];
        """,
        "s = s.Substring(1);",
        "s = s.Substring(1, 3);",
        "s = s.Substring(0, a);",
        "s = s.Substring(a, s.Length - a);",
        "s = s.Substring(1, s.Length - 1);",
        "s = s.Substring(a, a + 1);",
        "a += xs.AsSpan().Slice(1, 2).Length;",
        "a += xs.AsSpan().Slice(1).Length;",
        "a += s.AsSpan().Slice(a).Length;",
        "a += new List<int>(xs).GetRange(1, 2).Count;",
        """
        int parsed#;
        if (int.TryParse(s, out parsed#))
        {
            a = parsed#;
        }
        """,
        """
        int second#;
        int.TryParse(s, out second#);
        a += second#;
        """,
        """
        var dict# = new Dictionary<string, int>();
        int val#;
        if (dict#.TryGetValue(s, out val#))
        {
            a += val#;
        }
        """,
        """
        void Two#(out int l, out int r) { l = 0; r = 1; }
        int first#;
        int next#;
        Two#(out first#, out next#);
        a += first# + next#;
        """,
        """
        int after#;
        while (int.TryParse(s, out after#))
        {
            a++;
            break;
        }

        a += after#;
        """,
        """
        int dup#;
        if (int.TryParse(s, out dup#) && int.TryParse(s, out dup#))
        {
            a += dup#;
        }
        """,
        """
        int reuse#;
        if (int.TryParse(s, out reuse#))
        {
            a++;
        }

        reuse# = 5;
        a += reuse#;
        """,
        """
        object o# = a;
        if (o# is int _)
        {
            a++;
        }
        """,
        """
        object o# = s;
        var isText# = o# is string _ && a > 0;
        var number# = o# switch { int _ => 1, string _ => 2, _ => 0 };
        a += number#;
        """,
        """
        var tuple# = (a, s);
        var one# = tuple#.Item1;
        var two# = tuple#.Item2;
        a += one# + two#.Length;
        """,
        """
        var pair# = new KeyValuePair<string, int>(s, a);
        var key# = pair#.Key;
        var value# = pair#.Value;
        a += key#.Length + value#;
        """,
        """
        int left# = 1;
        int right# = 2;
        var temp# = left#;
        left# = right#;
        right# = temp#;
        a += left# + right#;
        """,
        """
        var left# = a;
        var right# = xs.Length;
        var tmp# = left#;
        left# = right#;
        right# = tmp#;
        a += left# - right#;
        """,
        """
        int saved# = a;
        a = xs.Length;
        xs[0] = saved#;
        """,
        "var named# = (s: s, a: a);",
        "var partial# = (s: s, Len: s.Length);",
        "(int, string) typed# = (a: a, s: s);",
        "var mixed# = (a, Count: xs.Length);",
        "var bytes# = Encoding.UTF8.GetBytes(\"GET\"); a += bytes#.Length;",
        "a += Encoding.UTF8.GetBytes(\"\\u00e9\").Length;",
        "a += Encoding.UTF8.GetBytes(\"\\ud800\").Length;",
        "a += Encoding.ASCII.GetBytes(\"x\").Length;",
        "a += Encoding.UTF8.GetBytes(\"x\" + a).Length;",
        "a += Encoding.UTF8.GetBytes(s).Length;",
        "a = a!;",
        "s = s!;",
        """var literal# = "x"!;""",
        "var made# = new object()!;",
        """var interpolated# = $"x{a}"!;""",
        "var type# = typeof(int)!;",
        "a = xs.Length!;",
        "var parenthesized# = (a + 0)!;",
        "var boxed# = (object)a!;",
        "var forgiving# = default(string)!;",
        """
        var day# = (DayOfWeek)(a & 6);
        switch (day#)
        {
            case DayOfWeek.Monday:
                a++;
                break;
            case DayOfWeek.Tuesday:
                a--;
                break;
        }
        """,
        """
        var day# = (DayOfWeek)(a & 6);
        switch (day#)
        {
            case DayOfWeek.Monday:
            case DayOfWeek.Tuesday:
                a++;
                break;
        }
        """,
        """
        var day# = (DayOfWeek)(a & 6);
        switch (day#)
        {
            case DayOfWeek.Monday:
                a++;
                break;
            default:
                break;
        }
        """,
        """
        var day# = (DayOfWeek)(a & 6);
        var name# = day# switch { DayOfWeek.Monday => "m", DayOfWeek.Tuesday => "t" };
        s += name#;
        """,
        """
        var day# = (DayOfWeek)(a & 6);
        var name# = day# switch { DayOfWeek.Monday => "m", _ => "o" };
        s += name#;
        """,
        """
        var day# = (DayOfWeek)(a & 6);
        var full# = day# switch
        {
            DayOfWeek.Sunday => 0,
            DayOfWeek.Monday => 1,
            DayOfWeek.Tuesday => 2,
            DayOfWeek.Wednesday => 3,
            DayOfWeek.Thursday => 4,
            DayOfWeek.Friday => 5,
            DayOfWeek.Saturday => 6,
        };
        a += full#;
        """,
        """
        DayOfWeek? nullable# = (DayOfWeek)(a & 6);
        switch (nullable#)
        {
            case DayOfWeek.Monday:
                a++;
                break;
        }
        """,
        """
        var day# = (DayOfWeek)(a & 6);
        var combined# = day# switch { DayOfWeek.Monday or DayOfWeek.Tuesday => 1, DayOfWeek.Wednesday => 2 };
        a += combined#;
        """,
        """
        var day# = (DayOfWeek)(a & 6);
        var guarded# = day# switch { DayOfWeek.Monday when a > 1 => 1, DayOfWeek.Tuesday => 2 };
        a += guarded#;
        """,
        """
        var day# = (DayOfWeek)(a & 6);
        switch (day#)
        {
            case DayOfWeek.Monday when a > 1:
                a++;
                break;
            case DayOfWeek.Tuesday:
                break;
        }
        """,
        """
        var day# = (DayOfWeek)(a & 6);
        switch (day#)
        {
        }
        """,
        """
        var comparison# = StringComparison.Ordinal;
        switch (comparison#)
        {
            case StringComparison.Ordinal:
                a++;
                break;
        }
        """,
        """
        var attributes# = FileAttributes.Hidden;
        switch (attributes#)
        {
            case FileAttributes.Hidden:
                a++;
                break;
        }
        """,
        """
        switch (a)
        {
            case 1:
                switch (s)
                {
                    case "x":
                        a++;
                        break;
                    default:
                        break;
                }

                break;
            default:
                break;
        }
        """,
        """
        switch (a)
        {
            case 1:
                if (s != null)
                {
                    switch (s.Length)
                    {
                        case 1:
                            a++;
                            break;
                    }
                }

                break;
        }
        """,
        """
        switch (a)
        {
            case 1:
                foreach (var x# in xs)
                {
                    switch (x#)
                    {
                        case 1:
                            a++;
                            break;
                        default:
                            break;
                    }
                }

                break;
        }
        """,
        """
        switch (a)
        {
            case 1:
                switch (s)
                {
                    case "x":
                        switch (xs.Length)
                        {
                            case 1:
                                a++;
                                break;
                        }

                        break;
                }

                break;
        }
        """,
        "var nestedExpression# = a switch { 1 => s switch { \"x\" => 1, _ => 2 }, _ => 0 };",
        """
        Action? callback# = null;
        if (callback# != null)
        {
            callback#();
        }
        """,
        """
        Action? callback# = null;
        if (callback# != null) callback#.Invoke();
        """,
        """
        Action? callback# = null;
        if (null != callback#)
        {
            callback#();
        }
        """,
        """
        Action<int>? callback# = null;
        if (callback# is not null)
        {
            callback#(a);
        }
        """,
        """
        Func<int, int>? mapper# = null;
        if (mapper# != null)
        {
            mapper#(1);
        }
        """,
        """
        Action? callback# = null;
        if (callback# != null)
        {
            callback#();
        }
        else
        {
            a++;
        }
        """,
        "if (a == 1 || a == 2) { a++; }",
        "if (a > 1 && a < 10) { a++; }",
        "if (a >= 0 && a <= 5) { a++; }",
        "if (s == \"x\" || s == \"y\") { a++; }",
        "if (a != 1 && a != 2) { a++; }",
        "if (a < 0 || a > 10) { a++; }",
        "if (a == 1 || a == 2 || a == 3) { a++; }",
        "if (1 < a && a < 5) { a++; }",
        "if (xs.Length > 1 && xs.Length < 5) { a++; }",
        "if (a > 1 && a < 5 || a == 9) { a++; }",
        "if (a > 1 && xs.Length < 3) { a++; }",
        """
        int Next#() => a++;
        if (Next#() > 1 && Next#() < 5)
        {
            a--;
        }
        """,
        """
        int? number# = a;
        if (number# > 1 && number# < 5)
        {
            a++;
        }
        """,
        "if (s != null && s != \"\") { a++; }",
        "s = string.Format(\"{0}-{1}\", a, s);",
        "s = \"a\" + a + \"b\";",
        "s = s + \":\" + a;",
        "s = string.Concat(\"x\", a);",
        "s = \"x\" + a.ToString();",
        "s = \"line\" + Environment.NewLine;",
        "s = string.Format(\"{0:N2}\", a);",
        "s = string.Format(\"{0,5}\", a);",
        "s = string.Format(\"{{literal}} {0}\", a);",
        "s = s + \"{\" + a + \"}\";",
        "s = \"quote\\\"\" + s;",
        "s = @\"verb\" + s;",
        "s = \"tab\\t\" + a;",
        "s = \"x\" + (a + 1);",
        "s = \"x\" + a + 1;",
        "s = a + 1 + \"x\";",
        "s = string.Format(\"{0}\", a > 1 ? \"x\" : \"y\");",
        "s = \"x\" + (a > 1 ? \"y\" : \"z\");",
        "s = \"x\" + (s ?? \"\");",
        "s = string.Format(\"{0}{0}\", a++);",
        "s = string.Format(\"{0}\", s?.Length);",
        "s = string.Format(\"{0:D}\", (object)a);",
        "const string Joined# = \"a\" + \"b\";",
        """
        if (s == null || s.Length == 0)
        {
            a = 0;
        }
        """,
        "var empty# = s == null || s == \"\";",
        "var nonEmpty# = s != null && s != \"\";",
        "var notEmpty# = s != null && s.Length != 0;",
        "var reversed# = null == s || 0 == s.Length;",
        "var extra# = s == null || s.Length == 0 || a > 1;",
        "var negated# = !(s == null || s.Length == 0);",
        "a = s != null && s.Length != 0 ? 1 : 0;",
        """
        var alias# = s;
        var aliasEmpty# = alias# == null || alias#.Length == 0;
        """,
        "var rev# = Enumerable.Reverse(xs).ToList();",
        "var contains# = Enumerable.Contains(xs, a);",
        "var where# = Enumerable.Where(xs, x => x > 1).ToList();",
        "var any# = Enumerable.Any(a > 1 ? xs : Array.Empty<int>());",
        "var coalesce# = Enumerable.Count(xs ?? Array.Empty<int>());",
        "var cast# = Enumerable.Any((IEnumerable<int>)xs);",
        "var select# = Enumerable.Select<int, int>(xs, x => x).ToList();",
        "var chain# = Enumerable.ToArray(Enumerable.Where(xs, x => x > 1));",
        "var equal# = Enumerable.SequenceEqual(xs, xs);",
        "var literal# = Enumerable.Count(new[] { 1, 2 });",
        "a += MemoryExtensions.AsSpan(s).Length;",
        "var conditional# = Enumerable.Sum(a > 1 ? xs : new int[0]);",
        """
        Func<int, int> add# = x => { return x + 1; };
        a = add#(a);
        """,
        "var doubled# = xs.Select(x => { return x * 2; }).ToList();",
        """
        Func<int> get# = () => { return a; };
        a = get#();
        """,
        """
        Func<int, int> typed# = (int x) => { return x; };
        a = typed#(a);
        """,
        """
        Func<Task<int>> asyncLambda# = async () => { return 1; };
        a += asyncLambda#().Id;
        """,
        """
        Func<int, Func<int, int>> curried# = x => { return y => { return x + y; }; };
        a = curried#(a)(1);
        """,
        """
        Func<(int, int)> tuple# = () => { return (1, 2); };
        a += tuple#().Item1;
        """,
        """
        Func<int, int> comment# = x =>
        {
            // comment
            return x; // trailing
        };
        a = comment#(a);
        """,
        """
        Func<int> assign# = () => { return a = 3; };
        a = assign#();
        """,
        """
        Action<string> write# = (string t) => Console.WriteLine(t);
        write#(s);
        """,
        """
        var natural# = (int x) => x;
        a = natural#(a);
        """,
        """
        Func<int, int, int> multiply# = (int l, int r) => l * r;
        a = multiply#(a, 2);
        """,
        "var indexed# = xs.Select((int x, int i) => x + i).ToList();",
        "Delegate typed# = (int x) => x;",
        """
        void Work#() { }
        Action action# = new Action(Work#);
        action#();
        """,
        """
        int Square#(int v) => v * v;
        Func<int, int> func# = new Func<int, int>(Square#);
        a = func#(a);
        """,
        """
        void Work#() { }
        var inferred# = new Action(Work#);
        inferred#();
        """,
        """
        void Work#() { }
        object boxed# = new Action(Work#);
        a += boxed#.GetHashCode();
        """,
        """
        void Work#() { }
        Delegate any# = new Action(Work#);
        a += any#.GetHashCode();
        """,
        """
        void Work#() { }
        s = new Action(Work#).ToString()!;
        """,
        """
        void Work#() { }
        var thread# = new Thread(new ThreadStart(Work#));
        a += thread#.ManagedThreadId;
        """,
        """
        void Work#() { }
        var task# = Task.Run(new Action(Work#));
        a += task#.Id;
        """,
        """
        Action action# = new Action(() => { });
        action#();
        """,
        """
        Func<int, int> func# = new Func<int, int>(x => x);
        a = func#(a);
        """,
        """
        Action action# = new Action(delegate { });
        action#();
        """,
        """
        int Square#(int v) => v * v;
        var squares# = xs.Select(x => Square#(x)).ToList();
        a += squares#.Count;
        """,
        """
        int Square#(int v) => v * v;
        Func<int, int> alias# = x => Square#(x);
        a = alias#(a);
        """,
        """
        int Square#(int v) => v * v;
        Func<int, long> widen# = x => Square#(x);
        a += (int)widen#(a);
        """,
        """
        int Name#(object o) => o.GetHashCode();
        Func<string, int> contra# = t => Name#(t);
        a += contra#(s);
        """,
        """
        void LogOpt#(int v, int extra = 0) { }
        Action<int> opt# = v => LogOpt#(v);
        opt#(a);
        """,
        """
        void LogParams#(params int[] vs) { }
        Action<int> p# = v => LogParams#(v);
        p#(a);
        """,
        """
        T Echo#<T>(T v) => v;
        var echoes# = xs.Select(x => Echo#(x)).ToList();
        a += echoes#.Count;
        """,
        "Func<int, int> abs# = x => Math.Abs(x); a = abs#(a);",
        "Action<string> print# = t => Console.WriteLine(t); print#(s);",
        "var parsed# = xs.Select(x => Convert.ToString(x)).ToList();",
        "var numbers# = new[] { \"1\" }.Select(x => int.Parse(x)).ToList();",
        "Func<int, int> staticLambda# = static x => Math.Abs(x); a = staticLambda#(a);",
        "var task# = Task.Run(() => a);",
        "var thread# = new Thread(() => Thread.Yield());",
        "xs.ToList().ForEach(x => Console.WriteLine(x));",
        """
        Func<int, int> add# = x => x + a;
        a = add#(a);
        """,
        """
        Action<string> log# = t => a += t.Length;
        log#("x");
        log#("y");
        """,
        """
        Func<int, int, int> mul# = (l, r) => l * r;
        a = mul#(a, 2);
        """,
        """
        Func<int> get# = () => a;
        a = get#();
        """,
        """
        Func<int, int> rec# = null!;
        rec# = n => n > 0 ? rec#(n - 1) : 0;
        a = rec#(3);
        """,
        """
        Func<int, int> pass# = x => x;
        a += xs.Select(pass#).Sum();
        """,
        """
        Func<int, int> again# = x => x;
        again# = x => x + 1;
        a = again#(1);
        """,
        """
        Func<int, int> st# = static x => x + 1;
        a = st#(a);
        """,
        """
        Predicate<int> pr# = x => x > 1;
        if (pr#(a))
        {
            a++;
        }
        """,
        """
        Action ac# = () => a++;
        ac#();
        ac#.Invoke();
        """,
        """
        Comparison<int> cmp# = (l, r) => l - r;
        a += cmp#(1, 2);
        """,
        """
        var v# = 0;
        v# = a;
        a += v#;
        """,
        """
        int w# = default;
        w# = a + 1;
        a += w#;
        """,
        """
        int x# = a;
        x# = 5;
        a += x#;
        """,
        """
        var y# = 1;
        y# = 2;
        y# = 3;
        a += y#;
        """,
        """
        s = "x";
        s = "y";
        """,
        """
        int z# = 1;
        z# = z# + 1;
        a += z#;
        """,
        """
        int p# = 0;
        p# = 1;
        p# = 2;
        a += p#;
        """,
        """
        int u# = 1;
        {
            a++;
        }

        u# = 2;
        a += u#;
        """,
        """
        int c# = 1;
        if (a > 1)
        {
            c# = 2;
        }

        a += c#;
        """,
        """
        var pair# = (1, 2);
        pair# = (3, 4);
        a += pair#.Item1;
        """,
        """
        if (s == null)
        {
            s = "x";
        }
        """,
        """
        if (s is null) s = "x";
        """,
        """
        if (null == s)
        {
            s = "x";
        }
        """,
        """
        var assigned# = s ?? (s = "y");
        a += assigned#.Length;
        """,
        """
        int? n# = a;
        if (n# == null)
        {
            n# = 1;
        }
        """,
        """
        var arr# = new string?[1];
        if (arr#[0] == null)
        {
            arr#[0] = "x";
        }
        """,
        """
        if (s == null)
        {
            s = "x";
        }
        else
        {
            a++;
        }
        """,
        """
        var v# = s;
        if (v# == null)
        {
            v# = "d";
        }
        """,
        """
        string? t#;
        t# = s;
        if (t# == null)
        {
            throw new ArgumentNullException(nameof(s));
        }
        """,
        """
        var u# = s;
        if (u# == null) throw new InvalidOperationException();
        """,
        """
        string? w# = Environment.GetEnvironmentVariable("X");
        if (w# is null)
        {
            w# = "fallback";
        }
        """,
        """
        int? n# = a;
        if (n# == null)
        {
            n# = 5;
        }
        """,
        """
        s = s.Trim();
        if (s == null)
        {
            s = "x";
        }
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith([], Statements, []), Set, cancellationToken);
}
