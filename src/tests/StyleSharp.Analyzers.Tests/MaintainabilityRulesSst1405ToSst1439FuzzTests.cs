// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the debug message and empty code analyzers SST1405 to SST1439 and their code fixes with generated programs.</summary>
public class MaintainabilityRulesSst1405ToSst1439FuzzTests
{
    /// <summary>The maintainability analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(DebugMessageAnalyzer),
            typeof(EmptyCodeAnalyzer),
        ],
        [
            typeof(EmptyNamespaceCodeFixProvider),
            typeof(RedundantConstructorCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST1405 to SST1439.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public void EmptyMethod#()
        {
        }
        """,
        """
        public void EmptyMethodWithComment#()
        {
            // Intentionally empty.
        }

        public void EmptyMethodWithBlockComment#()
        {
            /* Intentionally empty. */
        }
        """,
        """
        public static void EmptyStatic#() { }

        public static void EmptyGeneric#<T>(T value) { }

        public async Task EmptyAsync#() { }

        [Obsolete("Kept for compatibility.")]
        public void EmptyAttributed#() { }

        public void EmptyExpression#() => Console.Write(string.Empty);
        """,
        """
        public sealed class NullDisposable# : IDisposable
        {
            public void Dispose()
            {
            }
        }

        public interface IHandler#
        {
            void Handle(int value);
        }

        public sealed class EmptyHandler# : IHandler#
        {
            public void Handle(int value)
            {
            }
        }
        """,
        """
        public sealed class EmptyClass#
        {
        }

        public struct EmptyStruct#
        {
        }

        public sealed record EmptyRecord#
        {
        }

        public record struct EmptyRecordStruct#
        {
        }
        """,
        """
        public sealed record NotEmptyRecord#(int Value);

        public sealed class PrimaryConstructor#(int value)
        {
        }

        public sealed class WithBase# : Exception
        {
        }

        public interface IEmpty#
        {
        }

        public interface IDerived# : IDisposable
        {
        }

        public interface IFull#
        {
            int Value { get; }
        }
        """,
        """
        public sealed class RedundantConstructor#
        {
            public RedundantConstructor#()
            {
            }
        }

        public sealed class RedundantWithField#
        {
            private int _value# = 1;

            public RedundantWithField#()
            {
            }
        }
        """,
        """
        public struct StructWithInitializer#
        {
            public StructWithInitializer#()
            {
            }

            public int Value { get; set; } = 1;
        }

        public struct StructWithoutInitializer#
        {
            public StructWithoutInitializer#()
            {
            }

            public int Value { get; set; }
        }

        public struct StructWithField#
        {
            public int Value = 1;

            public StructWithField#()
            {
            }
        }
        """,
        """
        public sealed class TwoConstructors#
        {
            public TwoConstructors#()
            {
            }

            public TwoConstructors#(int value)
            {
                Value = value;
            }

            public int Value { get; }
        }

        public sealed class ConstructorWithInitializer#
        {
            public ConstructorWithInitializer#(int value)
            {
                Value = value;
            }

            public ConstructorWithInitializer#()
                : this(1)
            {
            }

            public int Value { get; }
        }
        """,
        """
        public sealed class ConstructorShapes#
        {
            static ConstructorShapes#()
            {
            }

            private ConstructorShapes#()
            {
            }

            [Obsolete("Use the factory.")]
            public ConstructorShapes#(string text)
            {
            }

            internal ConstructorShapes#(int value)
            {
            }
        }
        """,
        """
        public void DebugCalls#(int value)
        {
            System.Diagnostics.Debug.Assert(value > 0);
            System.Diagnostics.Debug.Assert(value > 0, "The value must be positive.");
            System.Diagnostics.Debug.Assert(value > 0, "");
            System.Diagnostics.Debug.Assert(value > 0, "   ");
            System.Diagnostics.Debug.Assert(value > 0, string.Empty);
            System.Diagnostics.Debug.Assert(value > 0, "short", "detail");
            System.Diagnostics.Debug.Assert(value > 0, $"The value was {value}.");
            System.Diagnostics.Debug.Fail("");
            System.Diagnostics.Debug.Fail("   ");
            System.Diagnostics.Debug.Fail("Never reached.");
            System.Diagnostics.Debug.Fail("Never reached.", "detail");
            System.Diagnostics.Debug.Fail(string.Empty);
        }
        """,
        """
        public static class Fake#Debug
        {
            public static void Assert(bool condition)
            {
            }

            public static void Fail(string message)
            {
            }
        }

        public void LookAlikeCalls#(int value)
        {
            Fake#Debug.Assert(value > 0);
            Fake#Debug.Fail("");
        }
        """,
        """
        public void EmptyBlocks#(int[] values)
        {
            if (values.Length > 0)
            {
            }

            for (var i = 0; i < values.Length; i++)
            {
            }

            foreach (var value in values)
            {
            }

            while (values.Length < 0)
            {
            }

            do
            {
            }
            while (values.Length < 0);

            lock (values)
            {
            }

            using (var stream = new MemoryStream())
            {
            }

            if (values.Length > 1)
            {
                values[0]++;
            }
            else
            {
            }
        }
        """,
        """
        public void FreeStandingBlocks#(int value)
        {
            {
                value++;
            }

            {
            }

            {
                // Only a comment.
            }

            {
                var inner = value;
                value = inner;
            }

            {
                if (int.TryParse("1", out var parsed))
                {
                    value = parsed;
                }
            }

            {
                void Local()
                {
                }
            }

            {
                label:
                value++;
            }

            {
                _ = int.TryParse("2", out var leaked);
            }

            {
                int.TryParse("3", out _);
            }

            {
                var lambda = () =>
                {
                    var scoped = value;
                    return scoped;
                };
                value = lambda();
            }
        }
        """,
        """
        public void EmptyInDirective#()
        {
        ##if DEBUG
        ##endif
        }

        ##if DEBUG
        public void EmptyConditional#()
        {
        }
        ##endif

        ##region Empty types
        public sealed class EmptyInRegion#
        {
        }
        ##endregion
        """,
        """
        public void DebugInDirective#(int value)
        {
        ##if DEBUG
            System.Diagnostics.Debug.Assert(value > 0);
            System.Diagnostics.Debug.Fail("");
        ##endif
        ##pragma warning disable CS0168
            int unused;
        ##pragma warning restore CS0168
        }

        public sealed class RedundantInDirective#
        {
        ##if DEBUG
            public RedundantInDirective#()
            {
            }
        ##endif
        }
        """,
        """
        public void NestedEmptyBlocks#(int value)
        {
            if (value > 0)
            {
                {
                }
            }

            try
            {
            }
            catch (InvalidOperationException)
            {
            }
            finally
            {
            }

            switch (value)
            {
                case 1:
                {
                }
                break;
            }
        }
        """,
    ];

    /// <summary>Statements aimed at SST1405 to SST1439.</summary>
    private static readonly string[] Statements =
    [
        """
        System.Diagnostics.Debug.Assert(a > 0);
        """,
        """
        System.Diagnostics.Debug.Assert(a > 0, "The value must be positive.");
        System.Diagnostics.Debug.Assert(a > 0, "");
        """,
        """
        System.Diagnostics.Debug.Fail("");
        System.Diagnostics.Debug.Fail("Never reached.");
        """,
        """
        if (a > 100)
        {
        }
        """,
        """
        for (var i# = 0; i# < xs.Length; i#++)
        {
        }
        """,
        """
        foreach (var x# in xs) { }
        """,
        """
        while (a < -100)
        {
            // Intentionally empty.
        }
        """,
        """
        do { } while (a < -200);
        """,
        """
        lock (xs) { }
        """,
        """
        using (var stream# = new MemoryStream()) { }
        """,
        """
        {
            a++;
        }
        """,
        """
        {
        }
        """,
        """
        {
            var inner# = a;
            a = inner#;
        }
        """,
        """
        {
            if (int.TryParse(s, out var parsed#))
            {
                a = parsed#;
            }
        }
        """,
        """
        {
            _ = int.TryParse(s, out var leaked#);
            a += leaked#;
        }
        """,
        """
        if (a > 5)
        {
            a++;
        }
        else
        {
        }
        """,
        """
        void EmptyLocal#()
        {
        }
        EmptyLocal#();
        """,
        """
        ##if DEBUG
        System.Diagnostics.Debug.Assert(a > 0);
        ##endif
        if (a > 400)
        {
        ##if DEBUG
            a++;
        ##endif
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
