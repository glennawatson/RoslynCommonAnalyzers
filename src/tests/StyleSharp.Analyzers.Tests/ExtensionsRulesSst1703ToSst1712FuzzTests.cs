// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST1703 to SST1712 extension analyzers and their code fixes with generated programs.</summary>
public class ExtensionsRulesSst1703ToSst1712FuzzTests
{
    /// <summary>The numeric value of the C# 14 language version, the first to accept extension blocks.</summary>
    private const int ExtensionBlockLanguageVersion = 1400;

    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(ExtensionBlockAnalyzer),
            typeof(Sst1703PreferExtensionBlockAnalyzer),
            typeof(Sst1712UnusableReceiverNameAnalyzer),
        ],
        [
            typeof(ExtensionBlockMemberCodeFixProvider),
            typeof(ExtensionContainerNamingCodeFixProvider),
            typeof(Sst1712UnusableReceiverNameCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1703 to SST1712.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public static bool Check#(string text) => text.Length == 0;
        """,
    ];

    /// <summary>Statements aimed at SST1703 to SST1712.</summary>
    private static readonly string[] Statements =
    [
        """
        var blank# = s.Length == 0;
        a += blank# ? 1 : 0;
        """,
    ];

    /// <summary>Top-level types holding classic extension methods, which every compiler accepts.</summary>
    private static readonly string[] ClassicTypes =
    [
        """
        public static class Strings#Extensions
        {
            public static bool IsBlank(this string text) => text.Length == 0;

            public static string Wrap<T>(this T value, string left) => left + value;
        }
        """,
        """
        /// <summary>Helpers.</summary>
        public static class Docs#Extensions
        {
            /// <summary>Checks for blank text.</summary>
            /// <param name="text">The text.</param>
            /// <returns>True when blank.</returns>
            public static bool IsBlank(this string text) => text.Length == 0;
        }
        """,
        """
        public static class Generic#Extensions
        {
            public static T Only<T>(this IEnumerable<T> source)
                where T : class => source.First();

            public static void Bump(this ref int value) => value++;

            public static int Unused(this string text) => 1;
        }
        """,
        """
        public static class Helpers#
        {
            public static int Twice(this int value) => value * 2;

            public static int Plain(int value) => value;
        }
        """,
    ];

    /// <summary>Top-level types holding C# 14 extension blocks, used only when the compiler accepts them.</summary>
    private static readonly string[] BlockTypes =
    [
        """
        public static class Block#Extensions
        {
            extension(string text)
            {
                public bool IsBlank() => text.Length == 0;

                public int Size => text.Length;
            }
        }
        """,
        """
        public static class Static#Extensions
        {
            extension(string text)
            {
                public static string Blank => "   ";
            }
        }
        """,
        """
        public static class BadName#
        {
            extension(int value)
            {
                public int Twice() => value * 2;
            }
        }
        """,
        """
        public static class Mixed#Extensions
        {
            public static bool IsBlank(this string text) => text.Length == 0;

            extension(int value)
            {
                public int Twice() => value * 2;
            }
        }
        """,
        """
        public static class Two#Extensions
        {
            extension(string text)
            {
                public int A() => text.Length;
            }

            extension(string other)
            {
                public int B() => other.Length;
            }
        }
        """,
        """
        public static class Unnamed#Extensions
        {
            extension(string)
            {
                public static string Nothing => "";
            }
        }
        """,
        """
        public static class Receivers#Extensions
        {
            // Unused receiver name in a block of instance members.
            extension(string text)
            {
                public static int Constant => 1;

                public int Length2 => 2;
            }

            extension<T>(List<T> list)
            {
                public static int Zero => 0;
            }
        }
        """,
    ];

    /// <summary>All top-level snippets the running compiler accepts.</summary>
    private static readonly string[] Types = Enum.IsDefined(typeof(LanguageVersion), ExtensionBlockLanguageVersion)
        ? [.. ClassicTypes, .. BlockTypes]
        : ClassicTypes;

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements, Types), Set, cancellationToken);
}
