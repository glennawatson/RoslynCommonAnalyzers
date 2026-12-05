// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the Extensions analyzers SST1703 to SST1709 and their code fixes with generated programs.</summary>
public class ExtensionsRulesSst1703ToSst1709FuzzTests
{
    /// <summary>The analyzers and code fixes of SST1703 to SST1709.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(ExtensionBlockAnalyzer),
            typeof(Sst1703PreferExtensionBlockAnalyzer),
            typeof(Sst1708UnusedExtensionReceiverAnalyzer),
            typeof(Sst1709AlmostExtensionMethodAnalyzer),
        ],
        [
            typeof(ExtensionBlockMemberCodeFixProvider),
            typeof(ExtensionContainerNamingCodeFixProvider),
            typeof(Sst1709AlmostExtensionMethodCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1703 to SST1709.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public static class Strings#
        {
            public static int Length#(string value) => value.Length;
            public static string Join#(IEnumerable<string> parts, string separator) => string.Join(separator, parts);
            public static T First#<T>(IEnumerable<T> items) => items.First();
            public static void Ref#(ref int value) { value++; }
            public static int InParam#(in int value) => value;
            public static int Params#(params int[] values) => values.Length;
            public static int NoParams#() => 1;
            private static int Private#(string value) => value.Length;
            public static int Opt#(string value, int count = 1) => value.Length + count;
            public static int Span#(ReadOnlySpan<char> value) => value.Length;
            public static int Obj#(object value) => 1;
            public static int Nullable#(string? value) => value?.Length ?? 0;
            public static int Delegate#(Func<int> f) => f();
        }
        """,
        """
        public static class Empty# { }
        public static class GenHelpers#<T>
        {
            public static int Count#(IEnumerable<T> items) => items.Count();
        }
        public static partial class PartialHelpers# { public static int A#(string s) => 1; }
        public static partial class PartialHelpers# { public static int B#(string s) => 2; }
        """,
        """
        public sealed class NonStatic#
        {
            public static int Count#(string s) => s.Length;
            public int Instance#(string s) => 1;
        }
        public struct StaticHolder#
        {
            public static int Count#(string s) => s.Length;
        }
        public static int Plain#(string value) => value.Length;
        """,
        """
        public static class StringExtensions#
        {
            public static int Len#(string s) => s.Length;
            public static bool IsEmpty#(string s) => s.Length == 0;
        }
        public static class Extensions#
        {
            public static T Id#<T>(T value) => value;
        }
        public static class Helper#
        {
            public static int Len#(string s) => s.Length;
        }
        public static class ListExt#
        {
            public static int Total#(List<int> items) => items.Sum();
            public static int Last#(IList<int> items) => items[^1];
            public static int Item#(IReadOnlyList<int> items, int index) => items[index];
        }
        """,
        """
        public static class Mixed#
        {
            public static int Receiver#(string value, int count) => value.Length + count;
            public static void Action#(Action action) { action(); }
            public static Task Async#(Task task) => task;
            public static async Task<int> AwaitAsync#(Task<int> task) => await task;
            public static IEnumerable<int> Seq#(IEnumerable<int> items) { foreach (var item in items) { yield return item; } }
            public static int Tuple#((int, int) pair) => pair.Item1 + pair.Item2;
            public static int Array#(int[] values) => values.Length;
            public static int Enum#(DayOfWeek day) => (int)day;
            public static int Struct#(DateTime value) => value.Year;
        }
        """,
    ];

    /// <summary>Statements aimed at SST1703 to SST1709.</summary>
    private static readonly string[] Statements =
    [
        """
        var first# = xs.Select(x => x + 1).First();
        a += first#;
        """,
        """
        var length# = s.Length;
        var reversed# = xs.Reverse().ToArray();
        a += length# + reversed#.Length;
        """,
        """
        var extension# = a + 1;
        a = extension#;
        """,
    ];

    /// <summary>Whole top-level declarations aimed at SST1703 to SST1709.</summary>
    private static readonly string[] Types =
    [
        """
        public static class StringExtensions#
        {
            public static int Len#(this string value) => value.Length;
            public static bool IsBlank#(this string value) => value.Length == 0;
            public static int Unused#(this string value) => 1;
            public static T Id#<T>(this T value) => value;
            public static int Total#(this IEnumerable<int> items) => items.Sum();
            public static int Count#(this int[] items, int extra) => items.Length + extra;
            public static void Bump#(this ref int value) { value++; }
            public static int Many#(this string value, params int[] rest) => value.Length + rest.Length;
            public static int Plain#(string value) => value.Length;
        }
        """,
        """
        public static class BlockExtensions#
        {
            extension(string value)
            {
                public int Length# => value.Length;
                public bool IsBlank#() => value.Length == 0;
                public static string Make#() => "";
            }

            extension(string value)
            {
                public int Unused#() => 1;
            }

            extension<T>(IEnumerable<T> items)
            {
                public int Total#() => items.Count();
            }

            extension(int)
            {
                public static int Zero# => 0;
            }
        }
        """,
        """
        public static class MixedExtensions#
        {
            public static int Old#(this string value) => value.Length;

            extension(string value)
            {
                public int New#() => value.Length;
            }

            public static string Other#(string value, int count) => value + count;
        }
        """,
        """
        public static class Helpers#
        {
            public static int Len#(string value) => value.Length;
            public static int Other#(IEnumerable<int> items) => items.Count();
            public static void Run#(Action action) { action(); }
        }
        """,
        """
        public static partial class SplitExtensions# { public static int A#(this string value) => 1; }
        public static partial class SplitExtensions# { public static int B#(this string value) => 2; }
        """,
        """
        public static class BadlyNamed#
        {
            public static int Len#(this string value) => value.Length;
        }
        public static class Utilities#
        {
            extension(string value)
            {
                public int Len#() => value.Length;
            }
        }
        """,
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements, Types), Set, cancellationToken);
}
