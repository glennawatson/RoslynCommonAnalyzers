// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the PSH1200 to PSH1217 string analyzers and their code fixes with generated programs.</summary>
public class StringsRulesPsh1200ToPsh1217FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Psh1200AvoidCaseConversionComparisonAnalyzer),
            typeof(Psh1203StringBuilderInnerAllocationAnalyzer),
            typeof(Psh1204EmptyStringComparisonAnalyzer),
            typeof(Psh1206StringConcatenationInLoopAnalyzer),
            typeof(Psh1208Utf8LiteralAnalyzer),
            typeof(Psh1209StringCreateAnalyzer),
            typeof(Psh1210Utf8SequenceEqualAnalyzer),
            typeof(Psh1211RemoveIntermediateToStringAnalyzer),
            typeof(Psh1212AsSpanOverSubstringAnalyzer),
            typeof(Psh1213UseSearchValuesAnalyzer),
            typeof(Psh1217RedundantSequenceCopyAnalyzer),
        ],
        [
            typeof(Psh1200AvoidCaseConversionComparisonCodeFixProvider),
            typeof(Psh1203StringBuilderInnerAllocationCodeFixProvider),
            typeof(Psh1204EmptyStringComparisonCodeFixProvider),
            typeof(Psh1208Utf8LiteralCodeFixProvider),
            typeof(Psh1210Utf8SequenceEqualCodeFixProvider),
            typeof(Psh1211RemoveIntermediateToStringCodeFixProvider),
            typeof(Psh1212AsSpanOverSubstringCodeFixProvider),
            typeof(Psh1217RedundantSequenceCopyCodeFixProvider),
        ]);

    /// <summary>Class members aimed at PSH1200 to PSH1217.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public bool Equal#(string left, string right) => left.ToLower() == right.ToLower();

        public bool Upper#(string left, string right) => left.ToUpperInvariant() == right.ToUpperInvariant();

        public bool EqualsCall#(string left, string right) => left.ToLower().Equals(right.ToLower());

        public bool StaticEquals#(string left, string right) => string.Equals(left.ToUpper(), right.ToUpper());

        public int Compare#(string left, string right) => string.Compare(left.ToLower(), right.ToLower());

        public bool NotEqual#(string left, string right) => left.ToLowerInvariant() != right.ToLowerInvariant();

        public bool Mixed#(string left, string right) => left.ToLower() == right.ToUpper();

        public bool OneSide#(string left, string right) => left.ToLower() == right;

        public bool Constant#(string left) => left.ToLower() == "abc";

        public bool Culture#(string left, string right) =>
            left.ToLower(System.Globalization.CultureInfo.InvariantCulture) == right.ToLower(System.Globalization.CultureInfo.InvariantCulture);

        public bool Nullable#(string? left, string? right) => left?.ToLower() == right?.ToLower();

        public bool Trimmed#(string left, string right) => left.Trim().ToLower() == right.Trim().ToLower();
        """,
        """
        public StringBuilder Format#(StringBuilder builder, int value) => builder.Append(string.Format("{0}", value));

        public StringBuilder ToStringCall#(StringBuilder builder, int value) => builder.Append(value.ToString());

        public StringBuilder Substring#(StringBuilder builder, string text) => builder.Append(text.Substring(1, 2));

        public StringBuilder SubstringStart#(StringBuilder builder, string text) => builder.Append(text.Substring(1));

        public StringBuilder Line#(StringBuilder builder, int value) => builder.AppendLine(value.ToString());

        public StringBuilder Plain#(StringBuilder builder, string text) => builder.Append(text);

        public StringBuilder Formatted#(StringBuilder builder, double value) => builder.Append(value.ToString("N2"));

        public StringBuilder Chain#(StringBuilder builder, int x) =>
            builder.Append("a").Append(x.ToString()).Append(string.Format("{0}-{1}", x, x));

        public StringBuilder Interpolated#(StringBuilder builder, int x) => builder.Append($"{x}");

        public StringBuilder Cultured#(StringBuilder builder, int x) =>
            builder.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}", x));
        """,
        """
        public bool Equal#(string text) => text == "";

        public bool Reversed#(string text) => "" == text;

        public bool NotEqual#(string text) => text != string.Empty;

        public bool EqualsCall#(string text) => text.Equals("");

        public bool StaticEquals#(string text) => string.Equals(text, string.Empty);

        public bool Pattern#(string text) => text is "";

        public bool Length#(string text) => text.Length == 0;

        public bool NullOrEmpty#(string? text) => text == null || text == "";

        public bool Ternary#(string text) => text == "" ? true : false;

        public bool Property#(string? text) => text?.Length == 0;

        public bool NonEmpty#(string text) => text == "x";

        public bool Both#(string left, string right) => left == "" && right != "";

        public void IfStatement#(string text)
        {
            if (text == string.Empty)
            {
                Console.WriteLine();
            }
        }

        public bool Ordinal#(string text) => string.Equals(text, "", StringComparison.Ordinal);
        """,
        """
        public string Loop#(string[] parts)
        {
            var result = "";
            for (var i = 0; i < parts.Length; i++)
            {
                result += parts[i];
            }

            return result;
        }

        public string ForEach#(IEnumerable<string> parts)
        {
            var result = string.Empty;
            foreach (var part in parts)
            {
                result = result + part + ",";
            }

            return result;
        }

        public string While#(int count)
        {
            var result = "";
            var i = 0;
            while (i < count)
            {
                result += "x";
                i++;
            }

            return result;
        }

        public string DoWhile#(int count)
        {
            var result = "";
            var i = 0;
            do
            {
                result += i;
                i++;
            }
            while (i < count);

            return result;
        }

        public string Outside#(string left, string right)
        {
            var result = left;
            result += right;
            return result;
        }
        """,
        """
        public int IntLoop#(int[] values)
        {
            var total = 0;
            foreach (var value in values)
            {
                total += value;
            }

            return total;
        }

        public string InnerLocal#(string[] parts)
        {
            var last = "";
            foreach (var part in parts)
            {
                var inner = "";
                inner += part;
                last = inner;
            }

            return last;
        }

        private string _field# = "";

        public void Field#(string[] parts)
        {
            foreach (var part in parts)
            {
                _field# += part;
            }
        }

        public string Nested#(string[][] rows)
        {
            var result = "";
            foreach (var row in rows)
            {
                foreach (var cell in row)
                {
                    result += cell;
                }
            }

            return result;
        }

        public string Lambda#(string[] parts)
        {
            var result = "";
            Array.ForEach(parts, part => result += part);
            return result;
        }

        public string Reverse#(string[] parts)
        {
            var result = "";
            foreach (var part in parts)
            {
                result = part + result;
            }

            return result;
        }
        """,
        """
        public byte[] Constant#() => Encoding.UTF8.GetBytes("hello");

        public byte[] Qualified#() => System.Text.Encoding.UTF8.GetBytes("hello");

        public byte[] Variable#(string text) => Encoding.UTF8.GetBytes(text);

        public byte[] Ascii#() => Encoding.ASCII.GetBytes("hello");

        public byte[] NonAscii#() => Encoding.UTF8.GetBytes("h\u00e9llo \u2713");

        public byte[] Surrogate#() => Encoding.UTF8.GetBytes("\ud800");

        public byte[] Escaped#() => Encoding.UTF8.GetBytes("line\r\n\t\"quoted\"");

        public byte[] Empty#() => Encoding.UTF8.GetBytes("");

        public byte[] Verbatim#() => Encoding.UTF8.GetBytes(@"C:\temp");

        public byte[] Wide#() => Encoding.Unicode.GetBytes("wide");
        """,
        """
        public const string Name# = "name";

        public byte[] Const#() => Encoding.UTF8.GetBytes(Name#);

        public byte[] Concat#() => Encoding.UTF8.GetBytes("a" + "b");

        public byte[] Interpolated#() => Encoding.UTF8.GetBytes($"{Name#}x");

        public ReadOnlySpan<byte> Span#() => Encoding.UTF8.GetBytes("span");

        public int Length#() => Encoding.UTF8.GetBytes("length").Length;

        public void Local#()
        {
            byte[] bytes = Encoding.UTF8.GetBytes("local");
            Console.WriteLine(bytes.Length);
        }

        public bool Equal#(byte[] bytes) => Encoding.UTF8.GetString(bytes) == Name#;
        """,
        """
        public string Upper#(string text)
        {
            var chars = text.ToCharArray();
            for (var i = 0; i < chars.Length; i++)
            {
                chars[i] = char.ToUpperInvariant(chars[i]);
            }

            return new string(chars);
        }

        public string Reverse#(string text)
        {
            var chars = text.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        public string Single#(string text)
        {
            var chars = text.ToCharArray();
            chars[0] = 'x';
            return new string(chars);
        }

        public char[] Returned#(string text)
        {
            var chars = text.ToCharArray();
            chars[0] = 'y';
            return chars;
        }

        public string Used#(string text)
        {
            var chars = text.ToCharArray();
            chars[0] = 'z';
            var copy = new string(chars);
            return copy + chars.Length;
        }

        public string Partial#(string text)
        {
            var chars = text.ToCharArray();
            chars[0] = 'a';
            return new string(chars, 0, 1);
        }
        """,
        """
        public string NoWrite#(string text)
        {
            var chars = text.ToCharArray();
            return new string(chars);
        }

        public string Declared#(string text)
        {
            char[] chars = text.ToCharArray();
            foreach (var c in text)
            {
                chars[0] = c;
            }

            return new string(chars);
        }

        public string Other#(string text, string other)
        {
            var chars = other.ToCharArray();
            chars[0] = 'q';
            return new string(chars) + text;
        }

        public string Passed#(string text)
        {
            var chars = text.ToCharArray();
            chars[0] = 'q';
            Console.WriteLine(chars);
            return new string(chars);
        }

        public string Branch#(string text, bool flag)
        {
            var chars = text.ToCharArray();
            if (flag)
            {
                chars[0] = 'a';
            }

            return new string(chars);
        }

        public string Sort#(string text)
        {
            var chars = text.ToCharArray();
            Array.Sort(chars);
            return new string(chars);
        }
        """,
        """
        public const string Expected# = "abc";

        public bool Equal#(byte[] bytes) => Encoding.UTF8.GetString(bytes) == "abc";

        public bool NotEqual#(byte[] bytes) => Encoding.UTF8.GetString(bytes) != "abc";

        public bool Reversed#(byte[] bytes) => "abc" == Encoding.UTF8.GetString(bytes);

        public bool Span#(ReadOnlySpan<byte> bytes) => Encoding.UTF8.GetString(bytes) == "abc";

        public bool Empty#(byte[] bytes) => Encoding.UTF8.GetString(bytes) == "";

        public bool Constant#(byte[] bytes) => Encoding.UTF8.GetString(bytes) == Expected#;

        public bool Variable#(byte[] bytes, string text) => Encoding.UTF8.GetString(bytes) == text;

        public bool EqualsCall#(byte[] bytes) => Encoding.UTF8.GetString(bytes).Equals("abc");

        public bool NonAscii#(byte[] bytes) => Encoding.UTF8.GetString(bytes) == "h\u00e9llo";

        public bool Slice#(byte[] bytes) => Encoding.UTF8.GetString(bytes, 0, 2) == "ab";

        public bool Ascii#(byte[] bytes) => Encoding.ASCII.GetString(bytes) == "abc";

        public bool Pattern#(byte[] bytes) => Encoding.UTF8.GetString(bytes) is "abc";
        """,
        """
        public StringBuilder Append#(StringBuilder builder, int value) => builder.Append(value.ToString());

        public string Interpolated#(int value) => $"{value.ToString()}";

        public string InterpolatedFormat#(int value) => $"{value.ToString():N0}";

        public string Concat#(int value, string text) => string.Concat(value.ToString(), text);

        public string Plus#(int value) => "x" + value.ToString();

        public void Write#(int value)
        {
            Console.WriteLine(value.ToString());
        }

        public string Format#(int value) => string.Format("{0}", value.ToString());

        public string Text#(string text) => text.ToString();

        public string NullableValue#(int? value) => value?.ToString() + "x";

        public string FormatArgument#(int value) => value.ToString("N2");

        public string Day#(DayOfWeek day) => "d" + day.ToString();

        public string Culture#(int value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);

        public string Char#(char value) => "c" + value.ToString();

        public string Bool#(bool value) => "b" + value.ToString();

        public string Object#(object value) => "o" + value.ToString();

        public void Writer#(TextWriter writer, int value)
        {
            writer.Write(value.ToString());
        }
        """,
        """
        public int Parse#(string text) => int.Parse(text.Substring(1));

        public double ParseRange#(string text) => double.Parse(text.Substring(2, 3));

        public bool TryParse#(string text) => int.TryParse(text.Substring(1), out _);

        public Guid Identifier#(string text) => Guid.Parse(text.Substring(0, 36));

        public string FileName#(string path) => Path.GetFileName(path.Substring(1));

        public StringBuilder Append#(StringBuilder builder, string text) => builder.Append(text.Substring(1));

        public bool Starts#(string text) => text.Substring(1).StartsWith("x");

        public string Concat#(string text) => string.Concat(text.Substring(1), "a");

        public TimeSpan Time#(string text) => TimeSpan.Parse(text.Substring(1));

        public int Assigned#(string text)
        {
            var tail = text.Substring(1);
            return int.Parse(tail);
        }

        public bool Nested#(string text) => int.TryParse(text.Substring(1).Substring(1), out _);

        public int Culture#(string text) => int.Parse(text.Substring(1), System.Globalization.CultureInfo.InvariantCulture);

        public int Static#(string text) => Count#(text.Substring(1));

        private static int Count#(string value) => value.Length;

        private static int Count#(ReadOnlySpan<char> value) => value.Length;
        """,
        """
        public int IndexOfAny#(string text) => text.IndexOfAny(new[] { ';', ',' });

        public int IndexOfAnyChars#(string text) => text.IndexOfAny(new char[] { ';', ',', '|' });

        public string[] Split#(string text) => text.Split(new[] { ',', ';' });

        public int Collection#(string text) => text.IndexOfAny([';', ',']);

        public int Last#(string text) => text.LastIndexOfAny(new[] { 'a', 'b' });

        public string Trim#(string text) => text.TrimEnd(new[] { '\r', '\n' });

        public int Span#(ReadOnlySpan<char> text) => text.IndexOfAny(new[] { ';', ',' });

        public int SpanLiteral#(ReadOnlySpan<char> text) => text.IndexOfAny(';', ',');

        public int Single#(string text) => text.IndexOfAny(new[] { ';' });

        public int Empty#(string text) => text.IndexOfAny(new char[0]);

        public int Variable#(string text, char extra) => text.IndexOfAny(new[] { ';', extra });

        private static readonly char[] Separators# = { ';', ',' };

        public int Field#(string text) => text.IndexOfAny(Separators#);

        public string[] SplitOptions#(string text) => text.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

        public int Start#(string text) => text.IndexOfAny(new[] { ';', ',' }, 1);

        public int Escaped#(string text) => text.IndexOfAny(new[] { '\n', '\'', '\\' });
        """,
        """
        public string Copy#(string text) => new string(text.ToCharArray());

        public int Loop#(string text)
        {
            var total = 0;
            foreach (var c in text.ToCharArray())
            {
                total += c;
            }

            return total;
        }

        public int Length#(string text) => text.ToCharArray().Length;

        public int IndexOf#(string text) => Array.IndexOf(text.ToCharArray(), 'x');

        public bool Contains#(string text) => text.ToCharArray().Contains('x');

        public string Join#(string text) => string.Join(",", text.ToCharArray());

        public char First#(string text) => text.ToCharArray()[0];

        public void Modify#(string text)
        {
            var chars = text.ToCharArray();
            chars[0] = 'a';
        }

        public int Sum#(string text) => text.ToCharArray().Sum(c => c);

        public void CopyTo#(string text, char[] destination)
        {
            text.ToCharArray().CopyTo(destination, 0);
        }

        public int Range#(string text) => text.ToCharArray(1, 2).Length;
        """,
        """
        public int SpanLength#(ReadOnlySpan<int> span) => span.ToArray().Length;

        public int[] SpanCopy#(ReadOnlySpan<int> span) => span.ToArray();

        public int SpanLoop#(ReadOnlySpan<int> span)
        {
            var total = 0;
            foreach (var item in span.ToArray())
            {
                total += item;
            }

            return total;
        }

        public string SpanString#(ReadOnlySpan<char> span) => new string(span.ToArray());

        public int SpanIndex#(ReadOnlySpan<int> span) => Array.IndexOf(span.ToArray(), 3);
        """,
    ];

    /// <summary>Statements aimed at PSH1200 to PSH1217.</summary>
    private static readonly string[] Statements =
    [
        "s = s.ToLower() + s.ToUpper();",
        """
        if (s.ToLower() == s.ToLower())
        {
            a++;
        }
        """,
        """
        if (s == "")
        {
            a++;
        }
        """,
        """
        if (s.ToLowerInvariant().Equals(s.ToLowerInvariant()))
        {
            a++;
        }
        """,
        """
        var builder# = new StringBuilder();
        builder#.Append(a.ToString());
        builder#.Append(s.Substring(1));
        a += builder#.Length;
        """,
        """
        var text# = "";
        foreach (var x# in xs)
        {
            text# += x#;
        }

        a += text#.Length;
        """,
        """
        var joined# = "";
        for (var i# = 0; i# < a; i#++)
        {
            joined# = joined# + "x";
        }

        s = joined#;
        """,
        """
        var bytes# = Encoding.UTF8.GetBytes("abc");
        a += bytes#.Length;
        """,
        """
        var chars# = s.ToCharArray();
        chars#[0] = 'x';
        s = new string(chars#);
        """,
        "a += int.Parse(s.Substring(1));",
        "a += s.IndexOfAny(new[] { ',', ';' });",
        "a += s.ToCharArray().Length;",
        """
        if (Encoding.UTF8.GetString(new byte[] { 97 }) == "a")
        {
            a++;
        }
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
