// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Fuzzes the string analyzers and code fixes PSH1200 to PSH1227 with generated programs.</summary>
public class StringsRulesPsh1200ToPsh1227FuzzTests
{
    /// <summary>The string analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Psh1200AvoidCaseConversionComparisonAnalyzer),
            typeof(Psh1201UseCharOverloadAnalyzer),
            typeof(Psh1202StringBuilderAppendCharAnalyzer),
            typeof(Psh1204EmptyStringComparisonAnalyzer),
            typeof(Psh1207SpecifyStringComparisonAnalyzer),
            typeof(Psh1208Utf8LiteralAnalyzer),
            typeof(Psh1211RemoveIntermediateToStringAnalyzer),
            typeof(Psh1212AsSpanOverSubstringAnalyzer),
            typeof(Psh1214SplitConcatenatedAppendAnalyzer),
            typeof(Psh1215UseConcatOverEmptyJoinAnalyzer),
            typeof(Psh1216UseEqualsOverCompareAnalyzer),
            typeof(Psh1217RedundantSequenceCopyAnalyzer),
            typeof(Psh1218SearchWithStartIndexAnalyzer),
            typeof(Psh1219UseIsNullOrWhiteSpaceAnalyzer),
            typeof(Psh1220RedundantLengthArgumentAnalyzer),
            typeof(Psh1221UseStartsWithOverIndexOfAnalyzer),
            typeof(Psh1222UseSpanBasedConcatAnalyzer),
            typeof(Psh1223UseCompositeFormatAnalyzer),
            typeof(Psh1224UseConvertToHexStringAnalyzer),
            typeof(Psh1225UseEncodingGetStringAnalyzer),
            typeof(Psh1226IterateStringWithoutCopyAnalyzer),
            typeof(Psh1227PreferDedicatedCallAnalyzer),
        ],
        [
            typeof(Psh1200AvoidCaseConversionComparisonCodeFixProvider),
            typeof(Psh1201UseCharOverloadCodeFixProvider),
            typeof(Psh1202StringBuilderAppendCharCodeFixProvider),
            typeof(Psh1204EmptyStringComparisonCodeFixProvider),
            typeof(Psh1207SpecifyStringComparisonCodeFixProvider),
            typeof(Psh1208Utf8LiteralCodeFixProvider),
            typeof(Psh1211RemoveIntermediateToStringCodeFixProvider),
            typeof(Psh1212AsSpanOverSubstringCodeFixProvider),
            typeof(Psh1214SplitConcatenatedAppendCodeFixProvider),
            typeof(Psh1215UseConcatOverEmptyJoinCodeFixProvider),
            typeof(Psh1216UseEqualsOverCompareCodeFixProvider),
            typeof(Psh1217RedundantSequenceCopyCodeFixProvider),
            typeof(Psh1218SearchWithStartIndexCodeFixProvider),
            typeof(Psh1219UseIsNullOrWhiteSpaceCodeFixProvider),
            typeof(Psh1220RedundantLengthArgumentCodeFixProvider),
            typeof(Psh1221UseStartsWithOverIndexOfCodeFixProvider),
            typeof(Psh1222UseSpanBasedConcatCodeFixProvider),
            typeof(Psh1223UseCompositeFormatCodeFixProvider),
            typeof(Psh1224UseConvertToHexStringCodeFixProvider),
            typeof(Psh1225UseEncodingGetStringCodeFixProvider),
            typeof(Psh1226IterateStringWithoutCopyCodeFixProvider),
            typeof(Psh1227PreferDedicatedCallCodeFixProvider),
        ]);

    /// <summary>Class members aimed at PSH1200 to PSH1227.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public bool Same#(string a, string b) => a.ToLower() == b.ToLower();
        public bool Upper#(string a) => a.ToUpper() == "X";
        public bool Equals#(string a, string b) => a.ToLowerInvariant().Equals(b.ToLowerInvariant());
        public bool Different#(string a, string b) => a.ToLower() != b;
        public bool Invariant#(string a, string b) => a.ToUpperInvariant() == b.ToUpperInvariant();
        public bool Starts#(string a, string b) => a.ToLower().StartsWith(b.ToLower());
        public bool Static#(string a, string b) => string.Equals(a.ToLower(), b.ToLower());
        public bool Culture#(string a, string b) => a.ToLower(System.Globalization.CultureInfo.InvariantCulture) == b;
        public bool Safe#(string? a) => a?.ToLower() == "x";
        public bool Mixed#(string a, string b) => a.ToLower() == b.ToUpper();
        public bool Pattern#(string a) => a.ToLower() is "x";
        public bool Index#(string a, string b) => a.ToLower().IndexOf(b.ToLower()) >= 0;
        """,
        """
        public bool Contains#(string s) => s.Contains("a");
        public int IndexOf#(string s) => s.IndexOf("a", StringComparison.Ordinal);
        public string[] Split#(string s) => s.Split(",");
        public string Replace#(string s) => s.Replace("a", "b");
        public bool Ends#(string s) => s.EndsWith("a", StringComparison.Ordinal);
        public int Last#(string s) => s.LastIndexOf("a", StringComparison.Ordinal);
        public string[] Options#(string s) => s.Split(",", StringSplitOptions.RemoveEmptyEntries);
        public bool Newline#(string s) => s.Contains("\n");
        public bool Accent#(string s) => s.Contains("é");
        public bool Long#(string s) => s.Contains("ab");
        public bool Empty#(string s) => s.Contains("");
        public bool Char#(string s) => s.Contains('a');
        public int Start#(string s) => s.IndexOf("a", 1, StringComparison.Ordinal);
        public string Quote#(string s) => s.Replace("\"", "'");
        public string Join#(string[] parts) => string.Join(",", parts);
        """,
        """
        public StringBuilder Append#(StringBuilder sb) => sb.Append("a");
        public StringBuilder Insert#(StringBuilder sb) => sb.Insert(0, "x");
        public StringBuilder Newline#(StringBuilder sb) => sb.Append("\n");
        public StringBuilder Empty#(StringBuilder sb) => sb.Append("");
        public StringBuilder Two#(StringBuilder sb) => sb.Append("ab");
        public StringBuilder Chain#(StringBuilder sb) => sb.Append("a").Append("b");
        public StringBuilder Slash#(StringBuilder sb) => sb.Append("\\");
        public StringBuilder Line#(StringBuilder sb) => sb.AppendLine("a");
        public StringBuilder Fresh#() => new StringBuilder().Append("x");
        """,
        """
        public bool Literal#(string s) => s == "";
        public bool Field#(string s) => s == string.Empty;
        public bool Not#(string s) => s != "";
        public bool Reversed#(string s) => "" == s;
        public bool Method#(string s) => s.Equals("");
        public bool Static#(string s) => string.Equals(s, "");
        public bool Pattern#(string s) => s is "";
        public bool NotPattern#(string s) => s is not "";
        public bool Or#(string? s) => s == "" || s == null;
        public bool Negated#(string s) => !(s == "");
        public bool Ordinal#(string s) => string.Equals(s, string.Empty, StringComparison.Ordinal);
        public int Ternary#(string s) => s == "" ? 1 : 2;
        public bool Length#(string s) => s.Length == 0;
        public bool Space#(string s) => s == " ";
        """,
        """
        private const string Empty# = "";
        public bool Constant#(string s) => s == Empty#;
        public int While#(string s) { var count = 0; while (s != "") { s = s.Substring(1); count++; } return count; }
        public bool Nullable#(string? s) { if (s != "") { return true; } return false; }
        public bool Both#(string s, int n) => s == "" && n > 0;
        """,
        """
        public bool Starts#(string s) => s.StartsWith("a");
        public bool Ends#(string s) => s.EndsWith("a");
        public int Index#(string s) => s.IndexOf("a");
        public int Last#(string s) => s.LastIndexOf("a");
        public int Compare#(string s) => string.Compare(s, "a");
        public int Offset#(string s) => s.IndexOf(s, 1);
        public int Count#(string s) => s.IndexOf(s, 1, 2);
        public int To#(string s) => s.CompareTo("a");
        public bool Ignore#(string s) => s.StartsWith("a", true, null);
        public bool Ordinal#(string s) => s.StartsWith("a", StringComparison.Ordinal);
        public int Flag#(string s) => string.Compare(s, "a", true);
        public int Part#(string s) => string.Compare(s, 0, "a", 0, 1);
        """,
        """
        public byte[] Hello#() => Encoding.UTF8.GetBytes("hello");
        public byte[] Empty#() => Encoding.UTF8.GetBytes("");
        public byte[] Accent#() => Encoding.UTF8.GetBytes("héllo");
        public byte[] Ascii#() => Encoding.ASCII.GetBytes("abc");
        public byte[] Dynamic#(string s) => Encoding.UTF8.GetBytes(s);
        public byte[] Concatenated#() => Encoding.UTF8.GetBytes("a" + "b");
        public byte[] Verbatim#() => Encoding.UTF8.GetBytes(@"raw\path");
        public byte[] Raw#() => Encoding.UTF8.GetBytes(@"raw ""quoted"" text");
        public byte[] Null#() => Encoding.UTF8.GetBytes("a\0b");
        public byte[] Surrogate#() => Encoding.UTF8.GetBytes("\ud800");
        public byte[] Instance#() => new UTF8Encoding().GetBytes("x");
        """,
        """
        private const string Greeting# = "hi";
        public byte[] Constant#() => Encoding.UTF8.GetBytes(Greeting#);
        private static readonly byte[] Cached# = Encoding.UTF8.GetBytes("cached");
        public int Take#(byte[] bytes) => bytes.Length;
        public int Pass#() => Take#(Encoding.UTF8.GetBytes("x"));
        public int Length#() => Encoding.UTF8.GetBytes("x").Length;
        public ReadOnlySpan<byte> Span#() => Encoding.UTF8.GetBytes("x");
        public byte[] Local#() { byte[] bytes = Encoding.UTF8.GetBytes("x"); return bytes; }
        """,
        """
        public string Concat#(int a, string s) => string.Concat(a.ToString(), s);
        public string Interpolated#(int a) => $"{a.ToString()}";
        public StringBuilder Append#(StringBuilder sb, int a) => sb.Append(a.ToString());
        public string Plus#(int a) => "x" + a.ToString();
        public string Format#(int a) => string.Format("{0}", a.ToString());
        public void Write#(int a) => Console.WriteLine(a.ToString());
        public StringBuilder Formatted#(StringBuilder sb, int a) => sb.Append(a.ToString("D"));
        public StringBuilder Text#(StringBuilder sb, string s) => sb.Append(s.ToString());
        public string Expression#(int a) => "x" + (a + 1).ToString();
        public string Align#(string s, int a) => $"{s.ToString()}{a.ToString():D2}";
        public StringBuilder Double#(StringBuilder sb) => sb.Append(1.5.ToString());
        public StringBuilder Culture#(StringBuilder sb, int a) => sb.Append(a.ToString(System.Globalization.CultureInfo.InvariantCulture));
        public string Twice#(int a) => a.ToString() + a.ToString();
        """,
        """
        public int Parse#(string s) => int.Parse(s.Substring(1));
        public int Range#(string s) => int.Parse(s.Substring(1, 2));
        public double Double#(string s) => double.Parse(s.Substring(0, 3));
        public Guid Guid#(string s) => Guid.Parse(s.Substring(1));
        public bool Try#(string s) => int.TryParse(s.Substring(1), out var v) && v > 0;
        public bool Contains#(string s) => s.Substring(1).Contains('a');
        public bool Compare#(string s) => s.Substring(1) == "x";
        public bool Equals#(string s) => string.Equals(s.Substring(1), "a");
        public byte[] Base#(string s) => Convert.FromBase64String(s.Substring(1));
        public StringBuilder Append#(StringBuilder sb, string s) => sb.Append(s.Substring(1));
        public TimeSpan Time#(string s) => TimeSpan.Parse(s.Substring(2));
        public string Combine#(string s) => System.IO.Path.Combine(s.Substring(1), s);
        """,
        """
        public StringBuilder Two#(StringBuilder sb, string a, string b) => sb.Append(a + b);
        public StringBuilder Three#(StringBuilder sb, string s) => sb.Append("x" + s + "y");
        public StringBuilder Number#(StringBuilder sb, string s, int a) => sb.Append(s + a.ToString());
        public StringBuilder Interpolated#(StringBuilder sb, string s) => sb.Append($"x{s}");
        public StringBuilder Const#(StringBuilder sb) => sb.Append("a" + "b");
        public StringBuilder Int#(StringBuilder sb, string s, int a) => sb.Append(s + a);
        public StringBuilder Line#(StringBuilder sb, string s) => sb.AppendLine(s + "x");
        public StringBuilder Sum#(StringBuilder sb) => sb.Append(1 + 2);
        public StringBuilder Pairs#(StringBuilder sb, string s) => sb.Append((s + "a") + (s + "b"));
        public StringBuilder Conditional#(StringBuilder sb, string s, int a) => sb.Append(s + (a > 1 ? "x" : "y"));
        public StringBuilder Chain#(StringBuilder sb, string s) => sb.Append(s + "x").Append(s + "y");
        public StringBuilder Insert#(StringBuilder sb, string s) => sb.Insert(0, s + "x");
        """,
        """
        public void Embedded#(StringBuilder sb, string s, int a) { if (a > 0) sb.Append(s + "x"); }
        public Action<StringBuilder> Lambda#(string s) => sb => sb.Append(s + "x");
        public int Length#(StringBuilder sb, string s) => sb.Append(s + "x").Length;
        public StringBuilder Return#(StringBuilder sb, string s) { return sb.Append(s + "x"); }
        public StringBuilder Null#(StringBuilder sb, string s) => sb.Append(s + null);
        public StringBuilder Slash#(StringBuilder sb, string s) => sb.Append(s + @"\");
        public StringBuilder Hole#(StringBuilder sb, string s, int a) => sb.Append(s + $"{a}");
        public StringBuilder Empty#(StringBuilder sb, string s) => sb.Append("" + s);
        public StringBuilder Char#(StringBuilder sb, string s) => sb.Append(s + 'c');
        public StringBuilder Trivia#(StringBuilder sb, string s) => sb.Append(s /* left */ + /* right */ "x"); // done
        """,
        """
        public StringBuilder NullLeft#(StringBuilder sb, string s) => sb.Append(null + s);
        public StringBuilder Parenthesized#(StringBuilder sb, string s) => sb.Append(s + (null));
        public StringBuilder Middle#(StringBuilder sb, string s) => sb.Append(s + null + s);
        public StringBuilder NullLine#(StringBuilder sb, string s) => sb.AppendLine(s + null);
        public StringBuilder Typed#(StringBuilder sb, string s) => sb.Append(s + (string?)null);
        public StringBuilder Joined#(StringBuilder sb, string s, string t) => sb.Append(s + t);
        """,
        """
        public FormattableString Cast#(int value) => (FormattableString)$"Value: {value.ToString()}";
        public FormattableString Parens#(int value) => ((FormattableString)($"Value: {value.ToString()}"));
        public FormattableString Natural#(int value) => $"Value: {value.ToString()}";
        public string Plain#(int value) => $"Value: {value.ToString()}";
        public string Text#(int value) => (string)$"Value: {value.ToString()}";
        public object Boxed#(int value) => (object)$"Value: {value.ToString()}";
        public IFormattable Format#(int value) => (IFormattable)$"Value: {value.ToString()}";
        """,
        """
        public string Name#(string path) => Path.GetFileName(path.Substring(1));
        public string Extension#(string path) => Path.GetExtension(path.Substring(1));
        public string Directory#(string path) => Path.GetDirectoryName(path.Substring(1)) ?? "";
        public string Stem#(string path) => Path.GetFileNameWithoutExtension(path.Substring(1));
        public string Root#(string path) => Path.GetPathRoot(path.Substring(1)) ?? "";
        public bool Has#(string path) => Path.HasExtension(path.Substring(1));
        public bool Rooted#(string path) => Path.IsPathRooted(path.Substring(1));
        public long Wide#(string s) => long.Parse(s.Substring(1, 2));
        public bool Number#(string s) => int.TryParse(s.Substring(1), out _);
        """,
        """
        public string Plain#(string[] xs) => string.Join("", xs);
        public string Empty#(List<string> xs) => string.Join(string.Empty, xs);
        public string Params#(string s) => string.Join("", s, s);
        public string Literal#(string s) => string.Join("", new[] { s, s });
        public string Select#(int[] xs) => string.Join("", xs.Select(x => x.ToString()));
        public string Cast#(List<string> xs) => string.Join("", (IEnumerable<string>)xs);
        public string Verbatim#(string[] xs) => string.Join(@"", xs);
        public string Objects#() => string.Join("", 1, 2);
        public string Alias#(string[] xs) => String.Join("", xs);
        public string Char#(string[] xs) => string.Join(',', xs);
        public string Comma#(string[] xs) => string.Join(",", xs);
        """,
        """
        public bool Ordinal#(string s) => string.Compare(s, "a", StringComparison.Ordinal) == 0;
        public bool Default#(string s) => string.Compare(s, "a") == 0;
        public bool Ignore#(string s) => string.Compare(s, "a", true) == 0;
        public bool To#(string s) => s.CompareTo("a") == 0;
        public bool Raw#(string s) => string.CompareOrdinal(s, "a") == 0;
        public bool Not#(string s) => string.Compare(s, "a") != 0;
        public bool Reversed#(string s) => 0 == string.Compare(s, "a");
        public bool Greater#(string s) => string.Compare(s, "a") > 0;
        public bool Part#(string s) => string.Compare(s, 0, "a", 0, 1) == 0;
        public bool Culture#(string s) => string.Compare(s, "a", StringComparison.CurrentCultureIgnoreCase) == 0;
        public bool Negated#(string s) => !(string.Compare(s, "a") == 0);
        public bool Options#(string s) => string.Compare(s, "a", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.CompareOptions.None) == 0;
        """,
        """
        public string Encoded#(List<byte> bytes) => Encoding.UTF8.GetString(bytes.ToArray());
        public int Span#(List<int> xs) => new ReadOnlySpan<int>(xs.ToArray()).Length;
        public string Join#(IEnumerable<string> xs) => string.Join(",", xs.ToArray());
        public string Chars#(IEnumerable<char> chars) => new string(chars.ToArray());
        public StringBuilder Append#(StringBuilder sb, IEnumerable<char> chars) => sb.Append(chars.ToArray());
        public Span<int> View#(IEnumerable<int> xs) => xs.ToArray().AsSpan();
        public ReadOnlySpan<char> Copy#(string s) => s.ToCharArray().AsSpan();
        public string Same#(string s) => new string(s.ToCharArray());
        public int Length#(string s) => s.ToCharArray().Length;
        public int Index#(IEnumerable<int> xs) => Array.IndexOf(xs.ToArray(), 1);
        public bool Equal#(IEnumerable<int> xs, IEnumerable<int> ys) => xs.ToArray().SequenceEqual(ys);
        """,
        """
        public int First#(string s) => s.Substring(2).IndexOf('a');
        public int Text#(string s) => s.Substring(1).IndexOf("a");
        public bool Has#(string s) => s.Substring(1).Contains('a');
        public int Shift#(string s, int a) => s.Substring(a).IndexOf('x') + a;
        public bool Starts#(string s) => s.Substring(1).StartsWith("a");
        public int Any#(string s) => s.Substring(1).IndexOfAny(new[] { 'a' });
        public int Range#(string s) => s.Substring(1, 2).IndexOf('a');
        public int Last#(string s) => s.Substring(1).LastIndexOf('a');
        public int Ordinal#(string s) => s.Substring(1).IndexOf("a", StringComparison.Ordinal);
        public int Trimmed#(string s) => s.Substring(1).Trim().IndexOf('a');
        public int Removed#(string s) => s.Remove(0, 1).IndexOf('a');
        """,
        """
        public bool Pair#(string? s) => string.IsNullOrEmpty(s) || s.Trim() == "";
        public bool Length#(string? s) => s == null || s.Trim().Length == 0;
        public bool Inner#(string s) => string.IsNullOrEmpty(s.Trim());
        public bool Only#(string s) => s.Trim().Length == 0;
        public bool Empty#(string s) => s.Trim() == string.Empty;
        public bool Present#(string s) => s.Trim().Length > 0;
        public bool Safe#(string? s) => string.IsNullOrEmpty(s?.Trim());
        public bool Null#(string? s) => s?.Trim().Length == 0;
        public bool Equals#(string s) => s.Trim().Equals("");
        public bool Different#(string s) => s.Trim() != "";
        public bool Guarded#(string? s) => s != null && s.Trim().Length > 0;
        public bool Start#(string s) => s.TrimStart().Length == 0;
        public bool End#(string s) => s.TrimEnd() == "";
        public bool Chars#(string s) => s.Trim(' ').Length == 0;
        public bool Pattern#(string? s) => s is null || s.Trim() is "";
        public bool Negated#(string? s) => !string.IsNullOrEmpty(s) && s.Trim() != "";
        """,
        """
        public string Tail#(string s) => s.Substring(1, s.Length - 1);
        public string Two#(string s) => s.Substring(2, s.Length - 2);
        public string Variable#(string s, int a) => s.Substring(a, s.Length - a);
        public string Short#(string s) => s.Substring(1, s.Length - 2);
        public ReadOnlySpan<char> Slice#(string s) => s.AsSpan().Slice(1, s.Length - 1);
        public ReadOnlySpan<int> Array#(int[] xs) => xs.AsSpan(1, xs.Length - 1);
        public ReadOnlySpan<char> Span#(string s) => s.AsSpan(1, s.Length - 1);
        public ArraySegment<int> Segment#(int[] xs) => new ArraySegment<int>(xs, 1, xs.Length - 1);
        public string Remove#(string s) => s.Remove(1, s.Length - 1);
        public string Chars#(char[] chars) => new string(chars, 1, chars.Length - 1);
        public string Builder#(StringBuilder sb) => sb.ToString(1, sb.Length - 1);
        public string Decode#(byte[] bytes) => Encoding.UTF8.GetString(bytes, 1, bytes.Length - 1);
        public string Whole#(string s) => s.Substring(0, s.Length);
        public string Sum#(string s, int a) => s.Substring(1 + a, s.Length - (1 + a));
        """,
        """
        public bool Starts#(string s) => s.IndexOf("a") == 0;
        public bool Char#(string s) => s.IndexOf('a') == 0;
        public bool Ordinal#(string s) => s.IndexOf("a", StringComparison.Ordinal) == 0;
        public bool Not#(string s) => s.IndexOf("a") != 0;
        public bool Reversed#(string s) => 0 == s.IndexOf("a");
        public bool Found#(string s) => s.IndexOf("a") > -1;
        public bool AtLeast#(string s) => s.IndexOf("a") >= 0;
        public bool Missing#(string s) => s.IndexOf("a") < 0;
        public bool Equal#(string s) => s.IndexOf("a") == -1;
        public bool Different#(string s) => s.IndexOf('a') != -1;
        public bool Ends#(string s) => s.LastIndexOf("a") == s.Length - 1;
        public bool EndChar#(string s) => s.LastIndexOf('a') == s.Length - 1;
        public bool Offset#(string s) => s.IndexOf("a", 1) == 1;
        public bool Ignore#(string s) => s.IndexOf(s, StringComparison.OrdinalIgnoreCase) == 0;
        public bool After#(string s) => s.IndexOf("a") > 0;
        """,
        """
        public bool Span#(string s) => s.AsSpan().IndexOf("a".AsSpan()) == 0;
        public bool Items#(int[] xs) => xs.AsSpan().IndexOf(1) == 0;
        public bool Array#(int[] xs) => Array.IndexOf(xs, 1) >= 0;
        public bool List#(int[] xs) => ((IList<int>)xs).IndexOf(1) == -1;
        public bool Typed#(List<int> xs) => xs.IndexOf(1) >= 0;
        public bool Culture#(string s) => s.IndexOf("a", StringComparison.CurrentCulture) >= 0;
        public bool Any#(string s) => s.IndexOfAny(new[] { 'a' }) >= 0;
        public bool Self#(string s) => s.IndexOf(s) == 0;
        public bool Window#(string s) => s.IndexOf("a", 1, StringComparison.Ordinal) >= 0;
        """,
        """
        public string Two#(string s) => string.Concat(s.Substring(1), s.Substring(2));
        public string Plus#(string s) => s.Substring(1) + s.Substring(2);
        public string Literal#(string s) => s.Substring(1) + "x";
        public string Three#(string s) => s.Substring(1, 2) + s.Substring(3) + s;
        public string Args#(string s) => string.Concat(s.Substring(1), "x", s);
        public string Number#(string s, int a) => s.Substring(1) + a;
        public string Interpolated#(string s) => $"{s.Substring(1)}{s.Substring(2)}";
        public string Trim#(string s) => s.Trim() + s.Trim();
        public string Remove#(string s) => s.Remove(1) + s;
        public string Null#(string s) => s.Substring(1) + null;
        public string Char#(string s) => s.Substring(1) + 'c';
        public string Leading#(string s) => s + s.Substring(1);
        public string Array#(string s) => string.Concat(new[] { s.Substring(1), s });
        """,
        """
        private const string Template# = "{0}-{1}";
        public string One#(int a, string b) => string.Format(Template#, a, b);
        public string Two#(int a, string b) => string.Format(System.Globalization.CultureInfo.InvariantCulture, Template#, a, b);
        public StringBuilder Append#(StringBuilder sb, int a, string b) => sb.AppendFormat(Template#, a, b);
        public string Three#(int a, string b) => string.Format(Template#, a, b, a);
        public string Array#(object[] values) => string.Format(Template#, values);
        public string Literal#(int a) => string.Format("{0}", a);
        public string Alignment#(int a) => string.Format(Format#, a);
        private static readonly string Format# = "{0,5:D3}";
        public string Escaped#(int a) => string.Format("{{{0}}}", a);
        public string Broken#(int a) => string.Format("{0", a);
        """,
        """
        private readonly string _format# = "{0}:{1}";
        public string Instance#(int a, int b) => string.Format(_format#, a, b);
        private static readonly string Pattern# = "{0}";
        public string Loop#(int[] xs) { var sb = new StringBuilder(); foreach (var x in xs) { sb.Append(string.Format(Pattern#, x)); } return sb.ToString(); }
        public string Again#(int a) => string.Format(Pattern#, a) + string.Format(Pattern#, a + 1);
        """,
        """
        public string Hex#(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "");
        public string Lower#(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        public string Loop#(byte[] bytes) { var sb = new StringBuilder(); foreach (var b in bytes) { sb.Append(b.ToString("x2")); } return sb.ToString(); }
        public string Format#(byte[] bytes) { var sb = new StringBuilder(); foreach (var b in bytes) { sb.AppendFormat("{0:X2}", b); } return sb.ToString(); }
        public string Concat#(byte[] bytes) => string.Concat(bytes.Select(b => b.ToString("X2")));
        public string Join#(byte[] bytes) => string.Join(string.Empty, bytes.Select(b => b.ToString("x2")));
        public string Segment#(byte[] bytes) => BitConverter.ToString(bytes, 1, 2).Replace("-", "");
        public string Dash#(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", ":");
        public string Char#(byte[] bytes) => BitConverter.ToString(bytes).Replace('-', ' ');
        public string Upper#(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "").ToUpper();
        public string Interpolated#(byte[] bytes) => string.Concat(bytes.Select(x => $"{x:x2}"));
        public string Single#(byte b) => b.ToString("x2");
        public string Library#(byte[] bytes) => Convert.ToHexString(bytes);
        """,
        """
        public string Chars#(byte[] bytes) => new string(Encoding.UTF8.GetChars(bytes));
        public string Stored#(byte[] bytes) { var chars = Encoding.UTF8.GetChars(bytes); return new string(chars); }
        public string Buffer#(byte[] bytes) { var chars = new char[bytes.Length]; var n = Encoding.UTF8.GetChars(bytes, 0, bytes.Length, chars, 0); return new string(chars, 0, n); }
        public string Span#(byte[] bytes) { Span<char> buffer = new char[bytes.Length]; var n = Encoding.UTF8.GetChars(bytes, buffer); return new string(buffer[..n]); }
        public string Ascii#(byte[] bytes) => new string(Encoding.ASCII.GetChars(bytes, 1, 2));
        public string Copy#(byte[] bytes) => new string(Encoding.Unicode.GetString(bytes).ToCharArray());
        public string Reused#(byte[] bytes) { var chars = Encoding.UTF8.GetChars(bytes); return new string(chars) + chars.Length; }
        public char[] Raw#(byte[] bytes) => Encoding.UTF8.GetChars(bytes);
        public string Variable#(byte[] bytes, Encoding e) => new string(e.GetChars(bytes));
        public string Window#(byte[] bytes) => new string(Encoding.UTF8.GetChars(bytes), 0, 1);
        """,
        """
        public int Each#(string s) { var total = 0; foreach (var c in s.ToCharArray()) { total += c; } return total; }
        public int Loop#(string s) { var total = 0; for (var i = 0; i < s.ToCharArray().Length; i++) { total += i; } return total; }
        public char First#(string s) => s.ToCharArray()[0];
        public int Stored#(string s) { var chars = s.ToCharArray(); var total = 0; foreach (var c in chars) { total += c; } return total; }
        public IEnumerable<int> Select#(string s) => s.ToCharArray().Select(c => (int)c);
        public int Find#(string s) => Array.IndexOf(s.ToCharArray(), 'a');
        public IEnumerable<char> Reverse#(string s) => s.ToCharArray().Reverse();
        public string Mutated#(string s) { var chars = s.ToCharArray(); chars[0] = 'x'; return new string(chars); }
        public string Sorted#(string s) { var chars = s.ToCharArray(); Array.Sort(chars); return new string(chars); }
        public List<char> List#(string s) => s.ToList();
        public char[] Array#(string s) => s.ToArray();
        """,
        """
        public int Compare#(string x, string y) => string.Compare(x, y, StringComparison.Ordinal);
        public int Ignore#(string x, string y) => string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
        public bool Equal#(string x, string y) => string.Compare(x, y, StringComparison.Ordinal) == 0;
        public int Stored#(string x, string y) { var r = string.Compare(x, y, StringComparison.Ordinal); return r; }
        public int Culture#(string x, string y) => string.Compare(x, y, StringComparison.CurrentCulture);
        public int Sum#(string x, string y) => string.Compare(x, y, StringComparison.Ordinal) + 1;
        public bool Less#(string x, string y) => string.Compare(x, y, StringComparison.Ordinal) < 0;
        """,
        """
        public void Assert#() { System.Diagnostics.Debug.Assert(false, "boom"); }
        public void Detail#() { System.Diagnostics.Debug.Assert(false, "boom", "detail"); }
        public void Bare#() { System.Diagnostics.Debug.Assert(false); }
        public void Condition#(bool c) { System.Diagnostics.Debug.Assert(c, "x"); }
        public void Arrow#() => System.Diagnostics.Debug.Assert(false, "arrow");
        public void Interpolated#() { System.Diagnostics.Debug.Assert(false, $"interp {1}"); }
        public void Trace#() { System.Diagnostics.Trace.Assert(false, "x"); }
        ##if DEBUG
        public void Conditional#() { System.Diagnostics.Debug.Assert(false, "region"); }
        ##endif
        """,
    ];

    /// <summary>Statements aimed at PSH1200 to PSH1227.</summary>
    private static readonly string[] Statements =
    [
        """
        var same# = s.ToLower() == "abc";
        if (same#)
        {
            a++;
        }
        """,
        """
        if (s.ToUpperInvariant().Equals("X"))
        {
            a++;
        }
        """,
        """
        var sb# = new StringBuilder();
        sb#.Append("x").Append(",");
        a += sb#.Length;
        """,
        """
        if (s == "")
        {
            a++;
        }
        """,
        """
        if (s != string.Empty && a %% 2 == 0)
        {
            a--;
        }
        """,
        """
        var epoch# = s.IndexOf("a") == 0;
        a += epoch# ? 1 : 0;
        """,
        """
        const string format# = "{0}:{1}";
        var one# = string.Format(format#, a, s);
        var two# = string.Format(format#, s, a);
        a += one#.Length + two#.Length;
        """,
        """
        foreach (var c# in s.ToCharArray())
        {
            a += c#;
        }
        """,
        """
        var chars# = s.ToCharArray();
        for (var i# = 0; i# < chars#.Length; i#++)
        {
            a += chars#[i#];
        }
        """,
        """
        var copy# = xs.ToArray();
        a += copy#.Length;
        """,
        """
        var joined# = string.Join("", xs.Select(x# => x#.ToString()));
        a += joined#.Length;
        """,
        """
        var bytes# = Encoding.UTF8.GetBytes("literal");
        a += bytes#.Length;
        """,
        """
        a += int.Parse(s.Substring(1));
        """,
        """
        ##region Trimmed
        if (string.IsNullOrEmpty(s) || s.Trim() == "")
        {
            a++;
        }
        ##endregion
        """,
        """
        var hex# = BitConverter.ToString(new byte[] { 1, 2 }).Replace("-", "");
        a += hex#.Length;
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
