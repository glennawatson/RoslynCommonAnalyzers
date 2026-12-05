// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the record analyzer and the SST1804 code fix with generated programs.</summary>
public class RecordsRulesSst1804ToSst1804FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [typeof(RecordAnalyzer)],
        [typeof(Sst1804EmptyPositionalRecordBodyCodeFixProvider)]);

    /// <summary>Class members aimed at SST1804.</summary>
    private static readonly string[] ClassMembers =
    [
        "public sealed record Point#(int X, int Y) { }",
        "public sealed record Empty#() { }",
        "public record struct Pair#(int A, int B) { }",
        "public readonly record struct ReadonlyPair#(int A, int B) { }",
        "public record class ClassRecord#(int A) { }",
        "public sealed record Spaced#(int X)   {   }",
        "public sealed record NewLine#(int X)\n{\n}",
        "public sealed record Semicolon#(int X);",
        "public sealed record Generic#<T>(T Value) { }",
        "public sealed record Constrained#<T>(T Value) where T : class { }",
        "public sealed record Attributed#([property: System.Obsolete] int X) { }",
        "public sealed record Nullable#(string? Name, int? Count) { }",
        "public sealed record WithDefault#(int X = 1, string Name = \"n\") { }",
        "[System.Diagnostics.DebuggerDisplay(\"{X}\")] public sealed record Debug#(int X) { }",
        "public partial record Partial#(int X) { }",
        """
        public sealed record TrailingComment#(int X) // trailing
        {
        }
        """,
        """
        public sealed record BodyComment#(int X)
        {
            // nothing here
        }
        """,
        """
        public sealed record BlockComment#(int X) { /* nothing */ }
        """,
        """
        /// <summary>Documented record.</summary>
        /// <param name="X">The value.</param>
        public sealed record Documented#(int X)
        {
        }
        """,
        """
        public sealed record WithBody#(int X)
        {
            public int Y => X;
        }
        """,
        """
        public sealed record WithProperty#(int X)
        {
            public string Name { get; init; } = "";
        }
        """,
        """
        public sealed record WithMethod#(int X)
        {
            public int Double() => X * 2;
        }
        """,
        """
        public sealed record WithPrinter#(int X)
        {
            private bool PrintMembers(StringBuilder builder) => false;
        }
        """,
        """
        public record Base#(int X);

        public sealed record Derived#(int X, int Y) : Base#(X) { }
        """,
        """
        public record Open#(int X) { }

        public sealed record Closed#(int X, int Y) : Open#(X);
        """,
        """
        public interface IShape#
        {
            int Area { get; }
        }

        public sealed record Square#(int Side) : IShape#
        {
            public int Area => Side * Side;
        }
        """,
        """
        public sealed record CustomEquality#(int X)
        {
            public bool Equals(CustomEquality#? other) => other is not null && other.X == X;

            public override int GetHashCode() => X;
        }
        """,
        """
        public sealed record CustomToString#(int X)
        {
            public override string ToString() => "custom";
        }
        """,
        """
        public sealed record Mutable#(int X)
        {
            public int Y { get; set; }

            public int Z;
        }
        """,
        """
        public sealed record Positional#(int X)
        {
            public int X { get; init; } = X;
        }
        """,
        """
        public sealed record Nested#(int X)
        {
            public sealed record Inner(int Y) { }
        }
        """,
        """
        public sealed record Deconstruct#(int X, int Y)
        {
            public void Deconstruct(out int sum) => sum = X + Y;
        }
        """,
        """
        public sealed record WithConstructor#(int X)
        {
            public WithConstructor#() : this(0) { }
        }
        """,
        """
        public sealed record StaticMember#(int X)
        {
            public static readonly StaticMember# Zero = new(0);
        }
        """,
        """
        public void UseRecord#()
        {
            var point = new Point#(1, 2) with { X = 3 };
            Console.WriteLine(point);
        }

        public sealed record Point#(int X, int Y) { }
        """,
    ];

    /// <summary>Statements aimed at SST1804.</summary>
    private static readonly string[] Statements =
    [
        """
        var anonymous# = new { X = a, Y = 1 };
        var moved# = anonymous# with { X = a + 1 };
        a = moved#.X;
        """,
        """
        var tuple# = (a, s);
        var (first#, second#) = tuple#;
        a = first# + second#.Length;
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
