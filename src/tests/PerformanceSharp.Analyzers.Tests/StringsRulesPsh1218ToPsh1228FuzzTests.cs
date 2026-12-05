// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the PSH1218 to PSH1228 string analyzers with generated programs.</summary>
public class StringsRulesPsh1218ToPsh1228FuzzTests
{
    /// <summary>The analyzers under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Psh1218SearchWithStartIndexAnalyzer),
            typeof(Psh1219UseIsNullOrWhiteSpaceAnalyzer),
            typeof(Psh1220RedundantLengthArgumentAnalyzer),
            typeof(Psh1221UseStartsWithOverIndexOfAnalyzer),
            typeof(Psh1223UseCompositeFormatAnalyzer),
            typeof(Psh1224UseConvertToHexStringAnalyzer),
            typeof(Psh1225UseEncodingGetStringAnalyzer),
            typeof(Psh1226IterateStringWithoutCopyAnalyzer),
            typeof(Psh1227PreferDedicatedCallAnalyzer),
            typeof(Psh1228InvariantInterpolatedStringAnalyzer),
        ],
        []);

    /// <summary>Class members aimed at PSH1218 to PSH1228.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public int FindChar#(string text, int start) => text.Substring(start).IndexOf('a');
        """,
        """
        public bool HasText#(string text, int start) => text.Substring(start).Contains("ab");
        """,
        """
        public bool Starts#(string text, int start) => text.Substring(start).StartsWith("ab", StringComparison.Ordinal);
        """,
        """
        public bool Ends#(string text, int start) => text.Substring(start).EndsWith('z');
        """,
        """
        public int Last#(string text, int start) => text.Substring(start).LastIndexOf("q", StringComparison.OrdinalIgnoreCase);
        """,
        """
        public int Wrapped#(string text, int start) => (text.Substring(start)).IndexOf(/* comment */ 'a');
        """,
        """
        public int NullConditional#(string? text, int start) => text?.Substring(start).IndexOf('a') ?? -1;
        """,
        """
        public int ImplicitCulture#(string text, int start) => text.Substring(start).IndexOf("ab");
        """,
        """
        public int Bounded#(string text, int start) => text.Substring(start, 2).IndexOf('a');
        """,
        """
        public int NamedStart#(string text, int start) => text.Substring(startIndex: start).IndexOf('a');
        """,
        """
        public int Stored#(string text, int start)
        {
            var tail = text.Substring(start);
            return tail.IndexOf('a');
        }
        """,
        """
        public int InTree#(string text, int start)
        {
            System.Linq.Expressions.Expression<Func<int>> expression = () => text.Substring(start).IndexOf('a');
            return expression.Compile()();
        }
        """,
        """
        public bool IsBlankLength#(string text) => text.Trim().Length == 0;
        """,
        """
        public bool IsBlankEmpty#(string text) => text.Trim() == "";
        """,
        """
        public bool IsBlankReversed#(string text) => string.Empty != text.Trim();
        """,
        """
        public bool IsBlankHelper#(string text) => string.IsNullOrEmpty(text.Trim());
        """,
        """
        public bool IsNotBlankHelper#(string text) => !string.IsNullOrEmpty(text.Trim());
        """,
        """
        private const int Zero# = 0;

        public bool IsBlankConst#(string text) => text.Trim().Length == Zero#;
        """,
        """
        public bool IsBlankComment#(string text) => text /* before */ .Trim() /* after */ .Length == 0;
        """,
        """
        public bool TrimWithArgument#(string text) => text.Trim(',').Length == 0;
        """,
        """
        public bool TrimLonger#(string text) => text.Trim().Length > 0;
        """,
        """
        public bool TrimInTree#(string text)
        {
            System.Linq.Expressions.Expression<Func<bool>> expression = () => text.Trim().Length == 0;
            return expression.Compile()();
        }
        """,
        """
        public string FromStart#(string text, int start) => text.Substring(start, text.Length - start);
        """,
        """
        public string FromZero#(string text) => text.Substring(0, text.Length);
        """,
        """
        public ReadOnlySpan<char> SpanFrom#(string text, int start) => text.AsSpan(start, text.Length - start);
        """,
        """
        public ReadOnlyMemory<char> MemoryFrom#(string text, int start) => text.AsMemory(start, text.Length - start);
        """,
        """
        public ReadOnlySpan<char> SliceFrom#(ReadOnlySpan<char> span, int start) => span.Slice(start, span.Length - start);
        """,
        """
        public ReadOnlyMemory<char> SliceMemory#(ReadOnlyMemory<char> memory, int start) => memory.Slice(start, memory.Length - start);
        """,
        """
        public string OtherArithmetic#(string text, int start) => text.Substring(start, text.Length - start - 1);
        """,
        """
        public string OtherString#(string text, string other, int start) => text.Substring(start, other.Length - start);
        """,
        """
        public string CallStart#(string text) => text.Substring(Math.Max(1, 0), text.Length - Math.Max(1, 0));
        """,
        """
        public string NamedLength#(string text, int start) => text.Substring(start, length: text.Length - start);
        """,
        """
        public bool Prefix#(string text) => text.IndexOf('/') == 0;
        """,
        """
        public bool NotPrefix#(string text) => text.IndexOf("ab") != 0;
        """,
        """
        public bool PrefixComparison#(string text) => 0 == text.IndexOf("ab", StringComparison.OrdinalIgnoreCase);
        """,
        """
        public bool PrefixOne#(string text) => text.IndexOf('/') == 1;
        """,
        """
        public bool PrefixAtLeast#(string text) => text.IndexOf('/') >= 0;
        """,
        """
        public bool PrefixFrom#(string text, int start) => text.IndexOf('/', start) == 0;
        """,
        """
        public bool PrefixCharComparison#(string text) => text.IndexOf('/', StringComparison.Ordinal) == 0;
        """,
        """
        public string Greet#(string name) => string.Format("Hello, {0}!", name);
        """,
        """
        public string GreetProvider#(string name) => string.Format(System.Globalization.CultureInfo.InvariantCulture, "Hello, {0} and {1}!", name, name);
        """,
        """
        private const string Template# = "Value: {0,5:N2}";

        public string FromConstField#(double value) => string.Format(Template#, value);
        """,
        """
        public string FromConstLocal#(double value)
        {
            const string template = "Local {0}";
            return string.Format(template, value);
        }
        """,
        """
        public string Malformed#(string name) => string.Format("Hello, {0!", name);
        """,
        """
        public string NoPlaceholder#(string name) => string.Format("Hello", name);
        """,
        """
        public string Dynamic#(string format, string name) => string.Format(format, name);
        """,
        """
        public string Named#(string name) => string.Format("Hello, {0}", arg0: name);
        """,
        """
        public string ManyArguments#(string a, string b, string c, string d) => string.Format("{0}{1}{2}{3}", a, b, c, d);
        """,
        """
        public string ArrayArguments#(object[] values) => string.Format("{0}-{1}", values);
        """,
        """
        public string FormatNameTaken#(string name) => string.Format("Taken {0}", name);

        private static readonly string FormatNameTaken#Format = string.Empty;
        """,
        """
        public static string StaticFormat#(int value) => string.Format("Static {0}", value);
        """,
        """
        public string FormatInLambda#(int value)
        {
            Func<string> render = () => string.Format("Lambda {0}", value);
            return render();
        }
        """,
        """
        public string FormatInTree#(int value)
        {
            System.Linq.Expressions.Expression<Func<string>> expression = () => string.Format("Tree {0}", value);
            return expression.Compile()();
        }
        """,
        """
        public string Hex#(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "");
        """,
        """
        public string HexEmpty#(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", string.Empty);
        """,
        """
        public string HexRange#(byte[] bytes) => BitConverter.ToString(bytes, 1, 2).Replace("-", "");
        """,
        """
        public string HexStart#(byte[] bytes) => BitConverter.ToString(bytes, 1).Replace("-", "");
        """,
        """
        public string HexLower#(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        """,
        """
        public string HexColon#(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", ":");
        """,
        """
        public string HexKept#(byte[] bytes) => BitConverter.ToString(bytes);
        """,
        """
        public string HexOtherReplace#(byte[] bytes) => BitConverter.ToString(bytes).Replace('-', '_');
        """,
        """
        public string HexNamed#(byte[] bytes) => BitConverter.ToString(value: bytes).Replace("-", "");
        """,
        """
        public string HexComment#(byte[] bytes) => BitConverter /* a */ .ToString(bytes) /* b */ .Replace("-", /* c */ "");
        """,
        """
        public string HexOtherType#(object value) => value.ToString()!.Replace("-", "");
        """,
        """
        public string HexQualified#(byte[] bytes) => System.BitConverter.ToString(bytes).Replace("-", "");

        private sealed class Convert# { }
        """,
        """
        public string Decode#(byte[] bytes) => new string(Encoding.UTF8.GetChars(bytes));
        """,
        """
        public string DecodeRange#(byte[] bytes) => new string(Encoding.ASCII.GetChars(bytes, 1, 2));
        """,
        """
        public string DecodeStored#(byte[] bytes, Encoding encoding)
        {
            var chars = encoding.GetChars(bytes);
            return new string(chars);
        }
        """,
        """
        public string DecodeInstance#(byte[] bytes, Encoding encoding) => new string(encoding.GetChars(bytes));
        """,
        """
        public string DecodeStartLength#(char[] chars) => new string(chars, 0, chars.Length);
        """,
        """
        public string DecodeUnrelated#(byte[] bytes) => new string(Encoding.UTF8.GetChars(bytes).Take(2).ToArray());
        """,
        """
        public string DecodeCustom#(byte[] bytes) => new string(new CustomEncoding#().GetChars(bytes));

        private sealed class CustomEncoding#
        {
            public char[] GetChars(byte[] bytes) => new char[bytes.Length];
        }
        """,
        """
        public int CountChars#(string text)
        {
            char[] chars = text.ToCharArray();
            var count = 0;
            foreach (var c in chars)
            {
                if (c == 'a')
                {
                    count++;
                }
            }

            return count;
        }
        """,
        """
        public int Indexed#(string text)
        {
            var chars = text.ToCharArray();
            var sum = 0;
            for (var i = 0; i < chars.Length; i++)
            {
                sum += chars[i];
            }

            return sum;
        }
        """,
        """
        public int Modified#(string text)
        {
            var chars = text.ToCharArray();
            chars[0] = 'x';
            return chars.Length;
        }
        """,
        """
        public char[] Returned#(string text)
        {
            var chars = text.ToCharArray();
            return chars;
        }
        """,
        """
        public int Passed#(string text)
        {
            var chars = text.ToCharArray();
            Array.Reverse(chars);
            return chars.Length;
        }
        """,
        """
        public int ToCharArrayRange#(string text)
        {
            var chars = text.ToCharArray(0, 1);
            return chars.Length;
        }
        """,
        """
        public int TwoDeclarators#(string text)
        {
            char[] first = text.ToCharArray(), second = text.ToCharArray();
            return first.Length + second.Length;
        }
        """,
        """
        public int Unused#(string text)
        {
            var chars = text.ToCharArray();
            return 0;
        }
        """,
        """
        public int Cloned#(string text)
        {
            var chars = text.ToCharArray();
            return chars.Clone() is char[] copy ? copy.Length : 0;
        }
        """,
        """
        public int Reassigned#(string text, string other)
        {
            var chars = text.ToCharArray();
            var count = chars.Length;
            chars = other.ToCharArray();
            return count + chars.Length;
        }
        """,
        """
        public int DirectLoop#(string text)
        {
            var count = 0;
            foreach (var c in text.ToCharArray())
            {
                count += c;
            }

            return count;
        }
        """,
        """
        public int Ordinal#(string a, string b) => string.Compare(a, b, StringComparison.Ordinal);
        """,
        """
        public int OrdinalIgnoreCase#(string a, string b) => string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
        """,
        """
        public bool OrdinalEquals#(string a, string b) => string.Compare(a, b, StringComparison.Ordinal) == 0;
        """,
        """
        public int OrdinalDynamic#(string a, string b, StringComparison comparison) => string.Compare(a, b, comparison);
        """,
        """
        public int OrdinalQualified#(string a, string b) => System.String.Compare(/* a */ a, b, System.StringComparison.Ordinal /* c */);
        """,
        """
        public void AssertFalse#(string message) => System.Diagnostics.Debug.Assert(false, message);
        """,
        """
        public void AssertFalseDetail#(string message, string detail) => System.Diagnostics.Debug.Assert(false, message, detail);
        """,
        """
        public void AssertFalseOnly#() => System.Diagnostics.Debug.Assert(false);
        """,
        """
        public void AssertCondition#(bool condition, string message) => System.Diagnostics.Debug.Assert(condition, message);
        """,
        """
        public void AssertFormatted#(string message, int value) => System.Diagnostics.Debug.Assert(false, message, "{0}", value);
        """,
        """
        public string Invariant#(decimal price) => FormattableString.Invariant($"Price: {price:F2}");
        """,
        """
        public string InvariantMixed#(int count, string name, DayOfWeek day) => FormattableString.Invariant($"{name} has {count} on {day}");
        """,
        """
        public string InvariantNoHoles#() => FormattableString.Invariant($"Plain");
        """,
        """
        public string InvariantStored#(int count)
        {
            FormattableString text = $"Count {count}";
            return FormattableString.Invariant(text);
        }
        """,
        """
        public string InvariantCustom#(Custom# value) => FormattableString.Invariant($"Custom {value}");

        public sealed class Custom# : IFormattable
        {
            public string ToString(string? format, IFormatProvider? formatProvider) => "custom";
        }
        """,
        """
        public string InvariantAligned#(double value) => FormattableString.Invariant($"[{value,10:E3}]");
        """,
        """
        public string InvariantNested#(int count) => FormattableString.Invariant($"Outer {FormattableString.Invariant($"Inner {count}")}");
        """,
        """
        public string InvariantTree#(int count)
        {
            System.Linq.Expressions.Expression<Func<string>> expression = () => FormattableString.Invariant($"Count {count}");
            return expression.Compile()();
        }
        """,
    ];

    /// <summary>Statements aimed at PSH1218 to PSH1228.</summary>
    private static readonly string[] Statements =
    [
        "var found# = s.Substring(a).IndexOf('a');",
        "var any# = s.Substring(a).Contains(\"ab\");",
        "var starts# = s.Substring(1).StartsWith('a');",
        "var slice# = s.Substring(a, s.Length - a);",
        "var blank# = s.Trim().Length == 0;",
        "var blankEmpty# = s.Trim() != string.Empty;",
        "var prefix# = s.IndexOf('x') == 0;",
        "var prefixText# = s.IndexOf(\"ab\", StringComparison.Ordinal) != 0;",
        "var formatted# = string.Format(\"{0}-{1}\", a, s);",
        "var hex# = BitConverter.ToString(new byte[] { 1, 2, 3 }).Replace(\"-\", \"\");",
        "var decoded# = new string(Encoding.UTF8.GetChars(new byte[] { 65, 66 }));",
        """
        var chars# = s.ToCharArray();
        foreach (var c# in chars#)
        {
            a += c#;
        }
        """,
        """
        var chars# = s.ToCharArray();
        for (var k# = 0; k# < chars#.Length; k#++)
        {
            a += chars#[k#];
        }
        """,
        "var order# = string.Compare(s, \"x\", StringComparison.Ordinal);",
        "System.Diagnostics.Debug.Assert(false, \"unreachable\");",
        "var invariant# = FormattableString.Invariant($\"{a} and {s} at {xs.Length}\");",
        "var invariantFormat# = FormattableString.Invariant($\"{a:D4}\");",
        """
        var text# = s;
        var tail# = text#.Substring(a);
        a += tail#.IndexOf('a') + tail#.Length;
        """,
        """
        // Trailing comment kept with the statement.
        var commented# = s.Trim().Length == 0; // blank check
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
