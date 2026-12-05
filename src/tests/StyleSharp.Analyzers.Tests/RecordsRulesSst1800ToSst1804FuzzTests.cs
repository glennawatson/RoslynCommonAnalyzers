// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST1800 to SST1804 record analyzer and its code fixes with generated programs.</summary>
public class RecordsRulesSst1800ToSst1804FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(RecordAnalyzer),
        ],
        [
            typeof(RecordInitOnlyCodeFixProvider),
            typeof(RecordReadonlyCodeFixProvider),
            typeof(Sst1804EmptyPositionalRecordBodyCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1800 to SST1804.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public record Open#(int Value);
        public sealed record Sealed#(int Value);
        public record class Explicit#(int Value);
        public sealed record class SealedExplicit#(int Value);
        public abstract record Abstract#(int Value);
        public partial record Partial#(int Value);
        public partial record Partial#
        {
            public int Extra { get; init; }
        }
        """,
        """
        public record struct Mutable#(int X, int Y);
        public readonly record struct Immutable#(int X, int Y);
        public record struct Fields#
        {
            public int X;
            public int Y { get; set; }
        }
        public readonly record struct ReadonlyFields#
        {
            public int X { get; init; }
        }
        public partial record struct PartialStruct#(int X);
        public partial record struct PartialStruct#
        {
            public int Z { get; set; }
        }
        """,
        """
        public record Lower#(int value, string text);
        public record Mixed#(int Value, string text);
        public record Underscore#(int _value);
        public record Upper#(int ID, string URL);
        public record Generic#<T>(T item, int Count);
        public record struct LowerStruct#(int x);
        public record Documented#(int First, int second);
        """,
        """
        public record EmptyBody#(int Value)
        {
        }
        public sealed record EmptyBodyComment#(int Value)
        {
            // Nothing here.
        }
        public record EmptyBodyStruct#(int Value);
        public record struct EmptyStructBody#(int Value)
        {
        }
        public record NoParameters#
        {
        }
        public record NoParametersBody#()
        {
        }
        public record FilledBody#(int Value)
        {
            public int Doubled => Value * 2;
        }
        """,
        """
        public record MutableClass#
        {
            public int First { get; set; }
            public string Second { get; set; } = string.Empty;
            public int Third { get; init; }
            public int Fourth { get; private set; }
            public int Fifth { get; }
            public int Sixth;
            public static int Seventh { get; set; }
        }
        public sealed record MutablePositional#(int Value)
        {
            public int Extra { get; set; }
            public int Value2 { get; set; } = 1;
        }
        public record struct MutableStruct#
        {
            public int First { get; set; }
            public int Second { get; init; }
        }
        """,
        """
        public record Base#(int A);
        public sealed record Derived#(int A, int B) : Base#(A);
        public record MiddleDerived#(int A, int c) : Base#(A);
        public sealed record Leaf#(int A, int B, int c) : MiddleDerived#(A, B);
        public sealed record Override#(int A) : Base#(A)
        {
            public override string ToString() => "x";
            public override int GetHashCode() => 1;
        }
        public record Interface#(int Value) : IEquatable<Interface#>;
        """,
        """
        [Obsolete]
        public record Attributed#([property: Obsolete] int Value);
        public record Wrapped#(
            int Value,
            string Text);
        public record Nested#(int Value)
        {
            public record Inner#(int inner);
            public record struct InnerStruct#(int inner);
        }
        public readonly struct NotRecord# { public int X { get; init; } }
        public struct StructNotRecord# { public int X { get; set; } }
        public class ClassNotRecord# { public int X { get; set; } }
        """,
        """
        ##if NET8_0_OR_GREATER
        public record Conditional#(int Value);
        ##else
        public record Conditional#(int Value) { }
        ##endif
        public record Nullable#(string? Text, int? Number);
        public record Members#(int Value)
        {
            public int Field = 1;
            public event EventHandler? Changed;
            public Members#() : this(0) { }
            public static Members# Create() => new Members#(1);
            public virtual int Compute() => Value;
        }
        """,
        """
        public partial record struct SplitSettable#(int X);
        public partial record struct SplitSettable#
        {
            public int Z { get; set; }
        }

        public partial record struct SplitField#
        {
            public int X { get; init; }
        }
        public partial record struct SplitField#
        {
            public int Y;
        }

        public partial record struct SplitInit#
        {
            public int X { get; init; }
        }
        public partial record struct SplitInit#
        {
            public int Y { get; init; }
        }

        public record struct Whole#(int X);
        public record struct WholeSettable#
        {
            public int X { get; set; }
        }
        """,
    ];

    /// <summary>Statements aimed at SST1800 to SST1804.</summary>
    private static readonly string[] Statements =
    [
        """
        var anonymous# = new { Value = a, Text = s };
        var copy# = anonymous# with { Value = 2 };
        a += copy#.Value;
        """,
        """
        var other# = new { Flag = a > 1 };
        var changed# = other# with { Flag = false };
        a += changed#.Flag ? 1 : 0;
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
