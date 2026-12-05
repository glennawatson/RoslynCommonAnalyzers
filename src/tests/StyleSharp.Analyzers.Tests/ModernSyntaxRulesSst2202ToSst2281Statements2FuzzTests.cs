// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the same analyzers as <see cref="ModernSyntaxRulesSst2202ToSst2281FuzzTests"/> with a further set of generated snippets.</summary>
public class ModernSyntaxRulesSst2202ToSst2281Statements2FuzzTests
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
        "int.Parse(s);",
        "s.Trim();",
        "xs.ToList();",
        "new StringBuilder();",
        "new List<int>();",
        "Math.Abs(a);",
        "Task.Delay(1);",
        "Interlocked.Increment(ref a);",
        "Interlocked.Exchange(ref a, 1);",
        "Convert.ToString(a);",
        "s.Contains(\"x\");",
        """
        var set# = new HashSet<int>();
        set#.Add(a);
        """,
        """
        var d# = new Dictionary<int, int>();
        d#.Remove(a);
        """,
        "new Random().Next();",
        "Enumerable.Range(0, 1).Count();",
        "s?.Trim();",
        "Volatile.Read(ref a);",
        """
        var anon# = new { Name = s, Count = a };
        a += anon#.Count + anon#.Name.Length;
        """,
        """
        var anon# = new { A = 1 };
        a += anon#.A;
        """,
        """
        var anon# = new { s, a };
        a += anon#.a + anon#.s.Length;
        """,
        """
        var anon# = new { Name = s, Count = a };
        var other# = anon#;
        a += other#.Count;
        """,
        """
        var anon# = new { Name = s, Count = a };
        s = anon#.ToString()!;
        """,
        """
        var anon# = new { Name = s, Count = a };
        a += anon#.Count;
        anon# = new { Name = "x", Count = 1 };
        """,
        """
        var anon# = new { Inner = new { X = 1, Y = 2 }, Z = 3 };
        a += anon#.Inner.X + anon#.Z;
        """,
        """
        var anon# = new { Item2 = a, Item1 = s };
        a += anon#.Item2;
        """,
        """
        var anon# = new { Rest = a, B = s };
        a += anon#.Rest;
        """,
        """
        var anon# = new { Item1 = a, Item2 = s };
        a += anon#.Item1;
        """,
        """
        var anon# = new { Name = s, Count = a };
        Console.WriteLine(anon#);
        """,
        """
        object[] objects# = { "a" };
        foreach (string t# in objects#)
        {
            a += t#.Length;
        }
        """,
        """
        foreach (int n# in new object[] { 1 })
        {
            a += n#;
        }
        """,
        """
        foreach (long l# in xs)
        {
            a += (int)l#;
        }
        """,
        """
        System.Collections.IEnumerable nonGeneric# = xs;
        foreach (int n# in nonGeneric#)
        {
            a += n#;
        }
        """,
        """
        var objects# = new List<object>();
        foreach (string t# in objects#) a += t#.Length;
        """,
        """
        foreach (int n# in new int?[] { 1 })
        {
            a += n#;
        }
        """,
        """
        foreach (char c# in s)
        {
            a += c#;
        }
        """,
        """
        foreach (IDisposable d# in new object[] { })
        {
            d#.Dispose();
        }
        """,
        """
        object o# = s;
        bool a1# = o# is object;
        if (!(o# is object))
        {
            a++;
        }

        if (o# is not object)
        {
            a--;
        }

        a += a1# ? 1 : 0;
        """,
        "var nonNull# = s is object ? 1 : 2;",
        "var both# = a > 0 && s is object;",
        "s = nameof(List<int>);",
        "s = nameof(Dictionary<string, int>);",
        "s = nameof(List<int>.Count);",
        "s = nameof(Dictionary<int, string>.Keys);",
        "s = nameof(Nullable<int>);",
        "s = nameof(System.Collections.Generic.List<string>);",
        "s = nameof(Dictionary<string, List<int>>);",
        "s = nameof(List<int>.Enumerator);",
        "s = nameof(Enumerable.Select);",
        "s = $\"v: {a.ToString()}\";",
        "s = $\"{a.ToString(\"X\")}\";",
        "s = $\"{s.PadLeft(5)}\";",
        "s = $\"{s.PadRight(5)}\";",
        "s = $\"{s.PadLeft(a)}\";",
        "s = $\"{a.ToString(\"0\\\"0\")}\";",
        "s = $\"{a.ToString(\"0{0\")}\";",
        "s = $\"{(a > 1 ? \"x\" : \"y\").ToString()}\";",
        "s = $\"{a.ToString(\"D2\"),5}\";",
        """
        a = checked(a);
        a = unchecked(a);
        """,
        """
        checked
        {
            a = 1;
        }
        """,
        """
        unchecked
        {
            a++;
        }
        """,
    ];

    /// <summary>Whole top-level declarations aimed at SST2202 to SST2281.</summary>
    private static readonly string[] Types =
    [
        """
        public static class Extensions#
        {
            public static string Wrap#(this string value, string prefix) => prefix + value;

            public static int Twice#(this int value) => value * 2;

            public static T Echo#<T>(this T value) => value;

            public static IEnumerable<int> Positive#(this IEnumerable<int> source) => source.Where(x => x > 0);

            public static string UseWrap(string text) => Extensions#.Wrap#(text, "p");

            public static int UseTwice(int number) => Extensions#.Twice#(Extensions#.Twice#(number));

            public static string UseEcho(string text) => Extensions#.Echo#(text);

            public static string Chain(string text) => Extensions#.Wrap#(Extensions#.Wrap#(text, "a"), "b");

            public static string Cast(object value) => Extensions#.Echo#((string)value);

            public static string Conditional(bool flag, string left, string right) => Extensions#.Wrap#(flag ? left : right, "p");

            public static string Coalesce(string? left) => Extensions#.Wrap#(left ?? "x", "p");

            public static string Typed(string text) => Extensions#.Echo#<string>(text);

            public static int Counted(IEnumerable<int> items) => Extensions#.Positive#(items).Count();

            public static string Literal() => Extensions#.Wrap#("literal", "p");

            public static int Number() => Extensions#.Twice#(3);

            public static int Negative(int value) => Extensions#.Twice#(-value);

            public static int Sum(int left, int right) => Extensions#.Twice#(left + right);

            public static string Lambda(Func<string> factory) => Extensions#.Wrap#(factory(), "p");

            public static string New() => Extensions#.Wrap#(new string('a', 2), "p");
        }
        """,
        """
        public static class Reversing#
        {
            public static IEnumerable<int> Reverse(int[] values) => Enumerable.Reverse(values);

            public static bool Has(int[] values, int value) => Enumerable.Contains(values, value);

            public static int Length(string text) => MemoryExtensions.AsSpan(text).Length;

            public static IEnumerable<int> Chained(int[] values) => Enumerable.Reverse(Enumerable.Where(values, v => v > 0));

            public static int First(List<int> values) => Enumerable.First(values);
        }
        """,
        """
        ##nullable enable
        ##nullable enable
        public class Repeated# { }
        ##nullable restore
        """,
        """
        ##nullable disable
        ##nullable restore
        public class UnusedRestore# { }
        """,
        """
        ##nullable disable
        public class Oblivious# { public string Name { get; set; } public int Count() => Name!.Length; }
        ##nullable restore
        """,
        """
        public struct Counter#
        {
            public int Value;

            public Counter#(int value) => Value = value;

            public int Next() { return Value + 1; }
        }
        """,
        """
        public sealed record Item#(int Id, string Name)
        {
            public string Label() { return Name + Id; }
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
