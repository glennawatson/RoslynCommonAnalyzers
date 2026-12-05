// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST2503 boolean literal assertion analyzer and code fix with generated programs.</summary>
/// <remarks>
/// The rule only fires when xUnit, NUnit or MSTest is referenced, and the fuzz compilation references none of them, so
/// these snippets exercise the near misses: lookalike assertion types that must stay silent.
/// </remarks>
public class TestingRulesSst2503ToSst2503FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [typeof(Sst2503BooleanLiteralAssertionAnalyzer)],
        [typeof(Sst2503BooleanLiteralAssertionCodeFixProvider)]);

    /// <summary>Class members aimed at SST2503.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public static class Assert#
        {
            public static void Equal(bool expected, bool actual) { }

            public static void Equal<T>(T expected, T actual) { }

            public static void AreEqual(bool expected, bool actual) { }

            public static void True(bool condition) { }

            public static void False(bool condition) { }

            public static void IsTrue(bool condition) { }

            public static void IsFalse(bool condition) { }
        }

        public void CheckPaid#(bool isPaid)
        {
            Assert#.Equal(true, isPaid);
            Assert#.Equal(false, isPaid);
            Assert#.Equal(isPaid, true);
            Assert#.AreEqual(true, isPaid);
            Assert#.AreEqual(false, isPaid);
            Assert#.True(isPaid);
        }
        """,
        """
        public static class Check#
        {
            public static void Equal(object expected, object actual) { }
        }

        public void CheckObjects#(bool flag, object other)
        {
            Check#.Equal(true, flag);
            Check#.Equal(other, true);
            Check#.Equal(null, other);
        }
        """,
        """
        public void Equal#(bool expected, bool actual) { }

        public void CallLocal#(bool flag)
        {
            Equal#(true, flag);
            Equal#(false, flag);
        }
        """,
        """
        public sealed class Assertions#
        {
            public void Equal(bool expected, bool actual) { }

            public void AreEqual(bool expected, bool actual) { }
        }

        public void CheckInstance#(Assertions# assertions, bool flag)
        {
            assertions.Equal(true, flag);
            assertions.AreEqual(true, flag);
        }
        """,
        """
        public void CheckDelegate#(Action<bool, bool> equal, bool flag)
        {
            equal(true, flag);
            equal.Invoke(false, flag);
        }
        """,
    ];

    /// <summary>Statements aimed at SST2503.</summary>
    private static readonly string[] Statements =
    [
        """
        var same# = Equals(true, a > 1);
        a += same# ? 1 : 0;
        """,
        """
        var equal# = object.Equals(false, s is null);
        a += equal# ? 1 : 0;
        """,
        """
        var literal# = true.Equals(a > 1);
        a += literal# ? 1 : 0;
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
