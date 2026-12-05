// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the extension analyzers SST1710 to SST1712 and their code fixes with generated programs.</summary>
/// <remarks>
/// Extension methods and extension blocks sit in top-level static classes, supplied as whole type declarations.
/// The nested-class members are near misses that must stay silent: accessor shaped methods that are not
/// extensions, indexers, and calls to LINQ element accessors.
/// </remarks>
public class ExtensionsRulesSst1710ToSst1712FuzzTests
{
    /// <summary>The extension analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst1710PreferExtensionIndexerAnalyzer),
            typeof(Sst1711UnusedBlockReceiverAnalyzer),
            typeof(Sst1712UnusableReceiverNameAnalyzer),
        ],
        [
            typeof(Sst1712UnusableReceiverNameCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1710 to SST1712.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public static int ElementAt#(% owner, int index) => index;

        public static string Get#(% owner, string key) => key;

        public static int Item#(int source, int index) => index;

        public static void At#(% owner, int index)
        {
        }

        public static int GetAt#(% owner, ref int index) => index;
        """,
        """
        public static T GetItem#<T>(% owner, int index)
            where T : new() => new T();

        public static int Get#(% owner, int first, int second) => first + second;

        public static int At#(% owner, params int[] indexes) => indexes.Length;

        public static int ElementAt#(% owner, System.Index index) => index.Value;

        public static int GetAt#(% owner, System.Range range) => range.Start.Value;
        """,
        """
        public int this[string key, int count] => count + key.Length;

        public int this[long first, long second] => (int)(first + second);

        public sealed class Indexed#
        {
            private readonly int[] _items = new int[4];

            public int this[int index]
            {
                get => _items[index];
                set => _items[index] = value;
            }

            public int this[System.Index index] => _items[index];

            public int[] this[System.Range range] => _items[range];

            public int ElementAt(int index) => _items[index];
        }
        """,
        """
        public sealed class Receiver#
        {
            public static int Run(Receiver# value) => 1;

            public static int Run(Receiver# _, int other) => other;

            public static int Run(Receiver# __, string other) => other.Length;

            public static int Run(Receiver# @this, long other) => (int)other;

            public static int Run(Receiver# value1, Receiver# value2) => 2;
        }
        """,
    ];

    /// <summary>Top-level static classes aimed at SST1710 to SST1712: extension methods, extension blocks and near misses.</summary>
    private static readonly string[] Types =
    [
        """
        public sealed class AccessorSource#
        {
        }

        public static class AccessorExtensions#
        {
            // The receiver is unique to this copy of the snippet, so a string's ElementAt call never sees two
            // equally good candidates when the snippet appears twice (CS0121).
            public static int ElementAt(this AccessorSource# source, int index) => index;

            public static int ItemAt(this int[] source, int index) => source[index];

            public static string Get(this List<string> source, string key) => key;

            public static char At(this string source, System.Index index) => source[index];

            public static string GetItem(this string source, System.Range range) => source[range];

            public static int Item(this int[] source, int index)
            {
                return source[index];
            }
        }
        """,
        """
        public interface INearMissElement#
        {
        }

        public sealed class NearMissSource#
        {
        }

        public static class AccessorNearMisses#
        {
            // Every receiver and constraint is unique to this copy of the snippet, so two copies in one program
            // never both match a call on a string or an array (CS0121).
            public static int ElementAt<T>(this T[] source, int index)
                where T : INearMissElement# => index;

            public static void Get(this NearMissSource# source, int index)
            {
            }

            public static int At(this NearMissSource# source, ref int index) => index;

            public static int GetAt(this NearMissSource# source, int index, int other) => index + other;

            public static int Compute(this NearMissSource# source, int index) => index;

            public static int Get(this NearMissSource# source, params int[] indexes) => indexes.Length;

            public static int ElementAt(this NearMissSource# source, long index) => (int)index;

            public static int ElementAt(string source, int index) => index;
        }
        """,
        """
        public static class BlockExtensions#
        {
            extension(string text)
            {
                public int ReadsReceiver() => text.Length;

                public int IgnoresReceiver() => 1;

                public bool IgnoresReceiverProperty => true;

                public int ReadsInAccessor
                {
                    get { return text.Length; }
                }

                public int IgnoresInAccessor
                {
                    get { return 2; }
                }

                public static string StaticMember => "";

                public int ExpressionIgnores() => int.MaxValue;
            }
        }
        """,
        """
        public static class StaticOnlyBlocks#
        {
            extension(List<int> list)
            {
                public static int Zero => 0;

                public static List<int> Create() => new List<int>();
            }

            extension(int[] numbers)
            {
                public static int[] Empty() => System.Array.Empty<int>();
            }

            extension(string)
            {
                public static string Blank => string.Empty;
            }

            extension(IEnumerable<int> _)
            {
                public static int One => 1;
            }
        }
        """,
        """
        public static class DiscardAndMixedBlocks#
        {
            extension(string _)
            {
                public int Ignored() => 1;
            }

            extension(string value)
            {
                public static int StaticOne => 1;

                public int UsesValue() => value.Length;
            }

            extension<T>(List<T> items)
            {
                public int Total() => items.Count;

                public bool Always() => true;

                public static List<T> Fresh() => new List<T>();
            }

            extension(int number)
            {
                public int Doubled => number * 2;

                public int Constant => 7;
            }
        }
        """,
        """
        public static class EmptyBlocks#
        {
            extension(string text)
            {
            }

            extension(int)
            {
            }

            public static int Plain(this int value) => value;
        }
        """,
    ];

    /// <summary>Statements aimed at SST1710 to SST1712.</summary>
    private static readonly string[] Statements =
    [
        """
        a += xs.ElementAt(0);
        """,
        """
        a += s.ElementAt(0);
        """,
        """
        a += xs.ElementAtOrDefault(1);
        """,
        """
        a += xs[^1];
        a += xs[..1].Length;
        """,
        """
        var memory# = xs.AsMemory();
        a += memory#.Length;
        """,
        """
        var words# = new List<string> { s };
        a += words#[0].Length;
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
