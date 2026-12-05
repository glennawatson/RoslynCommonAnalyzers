// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the modern syntax analyzers and code fixes of batch 05 (SST2201 to SST2287).</summary>
public class ModernSyntaxRulesSst2201ToSst2287FuzzTests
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

    /// <summary>Class members aimed at SST2201 to SST2287.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public enum Color# { Red, Green, Blue }

        public void Describe#(Color# color)
        {
            switch (color)
            {
                case Color#.Red:
                    Console.WriteLine("Stop.");
                    break;
                case Color#.Green:
                    Console.WriteLine("Go.");
                    break;
            }
        }
        """,
        """
        public enum Light# { Off, On }

        public int Map#(Light# light) => light switch
        {
            Light#.Off => 1,
        };

        public int Complete#(Light# light) => light switch
        {
            Light#.Off => 1,
            Light#.On => 2,
        };
        """,
        """
        public enum Mode# { Fast, Slow, Idle }

        public int Statement#(Mode# mode)
        {
            switch (mode)
            {
                case Mode#.Fast:
                    return 1;
                case Mode#.Slow:
                    return 2;
            }

            return 0;
        }

        public int WithDefault#(Mode# mode)
        {
            switch (mode)
            {
                case Mode#.Fast:
                    return 1;
                default:
                    return 0;
            }
        }
        """,
        """
        public enum Level# { Low = 1, High = 2 }

        public Level# Convert#() => (Level#)1;
        public Level# Missing#() => (Level#)7;
        public Level# Zero#() => (Level#)0;
        public System.Text.RegularExpressions.RegexOptions Options#() => (System.Text.RegularExpressions.RegexOptions)1;
        """,
        """
        [Flags]
        public enum Access# { None = 0, Read = 1, Write = 2, Execute = 4, All = 7 }

        [Flags]
        public enum Shifted# { None = 0, Read = 1 << 0, Write = 1 << 1, Execute = 1 << 2 }

        [Flags]
        public enum Hex# { None = 0x0, Read = 0x1, Write = 0x2, Both = 0x3 }
        """,
        """
        public int Sum#(int a, int b)
        {
            return a + b;
        }

        public void Log#(string message)
        {
            Console.WriteLine(message);
        }

        public int Block#(int a)
        {
            var doubled = a * 2;
            return doubled;
        }
        """,
        """
        public int Prop# { get { return 1; } }
        public string Name# { get { return "name"; } }
        public int Compute# => 2;
        """,
        """
        public sealed class Ctor#
        {
            private int _value;

            public Ctor#(int value)
            {
                _value = value;
            }

            public int Value => _value;
        }
        """,
        """
        public readonly record struct Money#(int Amount)
        {
            public static Money# operator +(Money# left, Money# right)
            {
                return new Money#(left.Amount + right.Amount);
            }

            public static Money# operator -(Money# value)
            {
                return new Money#(-value.Amount);
            }

            public static explicit operator int(Money# value)
            {
                return value.Amount;
            }
        }
        """,
        """
        public sealed class Indexed#
        {
            public int this[int index]
            {
                get { return index; }
            }
        }
        """,
        """
        public int WithLocal#(int a)
        {
            int Twice(int value)
            {
                return value * 2;
            }

            return Twice(a);
        }
        """,
        """
        public sealed class Holder#
        {
            private string _value;

            public Holder#(string value)
            {
                if (value is null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                _value = value;
            }

            public string Value => _value;
        }
        """,
        """
        public string Require#(string? value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            return value;
        }
        """,
        """
        public int Parse#(string text)
        {
            int value;
            if (int.TryParse(text, out value))
            {
                return value;
            }

            return 0;
        }
        """,
        """
        public Func<int, int, int> Add# = (int left, int right) => left + right;
        public Func<int, int> Inc# = (int value) => value + 1;
        public Func<int, int, int> Mixed# = (left, right) => left * right;
        """,
        """
        private int _value#;

        public int Value#
        {
            get { return _value#; }
            set { _value# = value; }
        }
        """,
        """
        public ReadOnlySpan<byte> Header#() => System.Text.Encoding.UTF8.GetBytes("GET");
        public byte[] Copy#() => System.Text.Encoding.UTF8.GetBytes("POST");
        """,
        """
        public sealed class Person#
        {
            public int Id { get; set; }

            public int Age { get; set; }

            public override int GetHashCode() => (Id.GetHashCode() * 397) ^ Age.GetHashCode();
        }
        """,
        """
        public string Format#(int value) => $"Value: {value.ToString("X")}";
        public string Plain#(int value) => $"Value: {value}";
        public string Padded#(int value) => $"Value: {value,5}";
        """,
        """
        public (int, string) Pair#() => (1, "one");

        public int Total#()
        {
            var pair = Pair#();
            var first = pair.Item1;
            var second = pair.Item2;
            return first + second.Length;
        }
        """,
        """
        private List<int> _values# = new List<int>();
        private readonly Dictionary<string, int> _map# = new Dictionary<string, int>();
        private readonly List<string> _names# = new();
        public List<int> Make#() => new() { 1, 2 };
        """,
        """
        public string Tail#(string text, int start) => text.Substring(start);
        public string Slice#(string text, int start, int length) => text.Substring(start, length);
        public int Last#(int[] items) => items[items.Length - 1];
        public int LastOf#(List<int> items) => items[items.Count - 1];
        """,
        """
        public int Switcher#(int value)
        {
            switch (value)
            {
                case 0:
                    return 1;
                default:
                    return 2;
            }
        }

        public string Named#(int value)
        {
            switch (value)
            {
                case 1:
                    return "a";
                case 2:
                    return "b";
                default:
                    throw new ArgumentOutOfRangeException(nameof(value));
            }
        }
        """,
        """
        public System.Nullable<int> GetValue#() => null;
        public Nullable<int> Other#() => 1;
        public int? Short#() => 2;
        """,
        """
        public sealed class Addr#
        {
            public string City { get; set; } = "";
        }

        public sealed class Resident#
        {
            public Addr# Address { get; set; } = new();

            public bool IsLocal() => this is { Address: { City: "Melbourne" } };

            public bool Deep(Resident# other) => other is { Address: { City: { Length: 3 } } };

            public bool Flat() => this is { Address.City: "Sydney" };
        }
        """,
        """
        public Func<int, int> Create#() => value => Square#(value);
        private static int Square#(int value) => value * value;
        public Func<int, int, int> Two#() => (x, y) => Math.Max(x, y);
        public Action Silent#() => () => Console.WriteLine();
        """,
        """
        public sealed class Store#
        {
            private readonly int _value;
            private readonly string _name;

            public Store#(int value, string name)
            {
                _value = value;
                _name = name;
            }

            public int Get() => _value + _name.Length;
        }
        """,
        """
        public sealed class Partial#
        {
            private readonly int _value;

            public Partial#(int value)
            {
                _value = value;
            }

            public Partial#(int value, int extra)
                : this(value + extra)
            {
            }

            public int Get() => _value;
        }
        """,
        """
        public string Describe#(int value)
        {
            return value == 1 ? "one" : value == 2 ? "two" : "other";
        }

        public int Lookup#(string key) => key == "a" ? 1 : key == "b" ? 2 : 3;
        """,
        """
        public int Sum#((int, int) pair)
        {
            var a = pair.Item1;
            var b = pair.Item2;
            return a + b;
        }
        """,
        """
        public bool InRange#(int x) => x >= 0 && x <= 9;
        public bool OutsideRange#(int n) => n < 0 || n > 100;
        public bool Allowed#(int x) => x != 3 && x != 5;
        public bool Mixed#(int x, int y) => x >= 0 && y <= 9;
        """,
        """
        public string Pair#(string a, string b) => string.Format("{0} {1}", a, b);
        public string Greet#(string name) => "Hello " + name + "!";
        public string Prefix#(string value) => string.Concat("prefix", value);
        public string Formatted#(double value) => string.Format("{0:N2}", value);
        public string Padded#(int value) => string.Format("{0,5}", value);
        public string Number#(int value) => "n" + value;
        """,
        """
        public int Double#(int seed)
        {
            int total;
            total = seed * 2;
            return total;
        }

        public string Branch#(bool flag)
        {
            string text;
            if (flag)
            {
                text = "yes";
            }
            else
            {
                text = "no";
            }

            return text;
        }
        """,
        """
        public bool IsEmpty#(string? s) => s == null || s.Length == 0;
        public bool HasText#(string? s) => s != null && s != "";
        public bool Blank#(string? s) => s == null || s == string.Empty;
        public bool NotEmpty#(string? s) => s != null && s.Length > 0;
        """,
        """
        public IEnumerable<int> Mapped#(IEnumerable<int> items) => Enumerable.Select(items, x => x + 1);
        public int Counted#(IEnumerable<int> items) => Enumerable.Count(items);
        public List<int> Listed#(IEnumerable<int> items) => Enumerable.ToList(items);
        public string Joined#(string[] items) => string.Join(",", items);
        """,
        """
        public Func<int, int> Make#() => x => { return x + 1; };
        public Action Report#() => () => { Console.WriteLine(); };
        public Func<int, int> Statements#() => x => { var y = x + 1; return y; };
        """,
        """
        public Action Create#()
        {
            Action action = new Action(OnChanged#);
            return action;
        }

        private void OnChanged#() { }

        public Func<int, int> Wrap#() => new Func<int, int>(x => x * x);
        """,
        """
        public sealed class Marker# { };

        public sealed class Other# { }
        """,
        """
        public string Copy#(string s)
        {
            var text = s as string;
            return text;
        }

        public object Object#(object value) => value as object;
        """,
        """
        public bool Differ#(bool x, bool y) => (x && !y) || (!x && y);
        public bool Same#(bool x, bool y) => x == y;
        public bool Xor#(bool x, bool y) => x ^ y;
        """,
        """"
        public string Text# => """plain text""";
        public string Quoted# => """say "hi" """;
        public string Multi# => """
            first line
            second line
            """;
        public string Regular# => "plain";
        """",
        """
        public void Drain#(Queue<int> queue)
        {
            while (true)
            {
                if (queue.Count == 0)
                {
                    break;
                }

                queue.Dequeue();
            }
        }
        """,
        """
        public void Write#(StringBuilder builder)
        {
            builder.Append("a");
            builder.Append("b");
        }

        public void Mixed#(StringBuilder builder, int value)
        {
            builder.Append(value);
            builder.AppendLine();
            builder.Append("tail");
        }
        """,
        """
        public int DoubleSum#(int a, int b)
        {
            var sum = a + b;
            return sum * 2;
        }

        public int Twice#(int a)
        {
            var sum = a + 1;
            return sum + sum;
        }
        """,
        """
        public void Forever#()
        {
            for (;;)
            {
                Console.WriteLine();
                break;
            }
        }

        public void Spin#()
        {
            while (true)
            {
                Console.WriteLine();
                break;
            }
        }
        """,
        """
        public sealed class Point# { public int X { get; set; } }

        public Point# Make#() => new Point#() { X = 1 };
        public Point# Plain#() => new Point#();
        public Point# Initialized#() => new Point# { X = 1 };
        """,
        """
        public int Choice#(bool ready) => (ready) ? 1 : 2;
        public int Plain#(bool ready) => ready ? 1 : 2;
        public int Nested#(bool ready, bool other) => (ready) ? ((other) ? 1 : 2) : 3;
        """,
        """
        public int[] Array#() => new int[] { 1, 2 };
        public int[] Implicit#() => new[] { 1, 2 };
        public int[] Sized#() => new int[3];
        public int[][] Jagged#() => new int[][] { new int[] { 1 }, new[] { 2 } };
        """,
        """
        public void Values#()
        {
            List<int> numbers = new List<int>();
            numbers.Add(1);
            var other = new List<int>();
            int count = 1;
            string text = "x";
            (int, string) pair = (1, "x");
        }
        """,
        """
        public void Report#(bool ready)
        {
            if (ready)
            {
                Console.WriteLine("a");
                Console.WriteLine("b");
            }
        }

        public void Branches#(bool ready)
        {
            if (ready)
            {
                Console.WriteLine("a");
            }
            else
            {
                Console.WriteLine("b");
            }
        }

        public int Value#(bool ready)
        {
            if (ready)
            {
                Console.WriteLine("a");
                return 1;
            }

            return 0;
        }
        """,
        """
        public int Measure#(object value)
        {
            var text = value as string;
            if (text != null)
            {
                return text.Length;
            }

            return 0;
        }

        public int Negated#(object value)
        {
            var text = value as string;
            if (text == null)
            {
                return -1;
            }

            return text.Length;
        }
        """,
        """
        public bool IsMissing#(string value) => ReferenceEquals(value, null);
        public bool IsPresent#(string value) => !ReferenceEquals(value, null);
        public bool Qualified#(string value) => object.ReferenceEquals(null, value);
        public bool Two#(string left, string right) => ReferenceEquals(left, right);
        """,
        """
        public sealed class Setting#
        {
            private readonly string _value;

            public Setting#(string value)
            {
                if (value is null)
                {
                    throw new InvalidOperationException();
                }

                _value = value;
            }

            public string Value => _value;
        }
        """,
        """
        public string Pick#(string? input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            var result = input;
            return result;
        }
        """,
        """
        public int Next#(int count)
        {
            count += 1;
            return count;
        }

        public int Previous#(int count)
        {
            count = count - 1;
            return count;
        }
        """,
        """
        public bool HasText#(string? text) => text != null && text.Length > 0;
        public bool IsReady#(bool? ready) => ready != null && ready.Value;
        public bool Contains#(string? text) => text != null && text.Contains('x');
        public int Length#(string? text) => text != null ? text.Length : 0;
        """,
        """
        public string Label#(string text) => "id: " + text.ToString();
        public int Length#(string text) => text.ToString().Length;
        public string Interpolated#(string text) => $"{text.ToString()}";
        public string Number#(int value) => value.ToString();
        """,
        """
        public void Print#(int count)
        {
            int i = 0;
            while (i < count)
            {
                Console.WriteLine(i);
                i++;
            }
        }
        """,
        """
        public int Forgiving#()
        {
            var value = 1;
            return value!;
        }

        public int Length#(string text) => text!.Length;
        public string Literal#() => "x"!;
        """,
        """
        ##nullable enable
        ##nullable enable
        public int Repeated#() => 1;
        ##nullable restore
        """,
        """
        public int Modulo#(int value) => value %% 3;
        public bool Odd#(int value) => value %% 2 == 1;
        """,
        """
        public bool Direct#(string? text) => !(text is null);
        public bool Object#(string? text) => text is object;
        public bool Cast#(string? text) => (object?)text != null;
        """,
        """
        public string Unbound#() => nameof(System.Collections.Generic.List<int>);
        public string Pair#() => nameof(Dictionary<string, int>);
        public Type Open#() => typeof(List<>);
        public Type Closed#() => typeof(List<int>);
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, [], []), Set, cancellationToken);
}
