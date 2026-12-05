// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST2500 to SST2507 testing analyzers and their code fixes with generated programs.</summary>
public class TestingRulesSst2500ToSst2507FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Sst2500TestWithoutAssertionAnalyzer),
            typeof(Sst2501SelfComparisonAssertionAnalyzer),
            typeof(Sst2502ReversedEqualityAssertionAnalyzer),
            typeof(Sst2503BooleanLiteralAssertionAnalyzer),
            typeof(Sst2505ParameterizedTestWithoutDataSourceAnalyzer),
            typeof(Sst2507ExpectedExceptionAnalyzer),
        ],
        [
            typeof(Sst2502ReversedEqualityAssertionCodeFixProvider),
            typeof(Sst2503BooleanLiteralAssertionCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2500 to SST2507.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public sealed class FactAttribute : Attribute
        {
        }
        public sealed class TestAttribute : Attribute
        {
        }
        public sealed class TheoryAttribute : Attribute
        {
        }
        public sealed class TestCaseAttribute : Attribute
        {
            public TestCaseAttribute(params object[] arguments)
            {
            }
        }
        public sealed class InlineDataAttribute : Attribute
        {
            public InlineDataAttribute(params object[] arguments)
            {
            }
        }
        public sealed class ExpectedExceptionAttribute : Attribute
        {
            public ExpectedExceptionAttribute(Type type)
            {
            }
        }
        public static class Assert
        {
            public static void Equal(object? expected, object? actual)
            {
            }
            public static void NotEqual(object? expected, object? actual)
            {
            }
            public static void Same(object? expected, object? actual)
            {
            }
            public static void True(bool condition)
            {
            }
            public static void False(bool condition)
            {
            }
            public static void IsTrue(bool condition)
            {
            }
            public static void IsFalse(bool condition)
            {
            }
            public static void AreEqual(object? expected, object? actual)
            {
            }
            public static void AreSame(object? expected, object? actual)
            {
            }
            public static void Null(object? value)
            {
            }
            public static void That(object? actual, object? constraint)
            {
            }
            public static void That(bool condition)
            {
            }
        }
        public static class Is
        {
            public static object EqualTo(object? value) => value!;
            public static object SameAs(object? value) => value!;
            public static object True => true;
        }
        [Fact]
        public void NoAssertion#()
        {
            var value = 1 + 1;
        }
        [Test]
        public void NoAssertionEmpty#()
        {
        }
        [Fact]
        public void Asserting#()
        {
            Assert.True(1 == 1);
        }
        [Test]
        public void ExpressionBodied#() => Assert.Null(null);
        [Fact]
        public void Throwing#()
        {
            throw new NotImplementedException();
        }
        [Fact]
        public void Debugging#()
        {
            System.Diagnostics.Debug.Assert(true);
        }
        [Fact]
        public async Task AsyncNoAssertion#()
        {
            await Task.Yield();
        }
        public void NotATest#()
        {
        }
        [Fact]
        public void SelfCompare#()
        {
            var value = 1;
            Assert.Equal(value, value);
            Assert.NotEqual(value, value);
            Assert.Same(value, value);
            Assert.AreEqual(value, value);
            Assert.AreSame(value, value);
            Assert.That(value, Is.EqualTo(value));
            Assert.That(value, Is.SameAs(value));
        }
        [Fact]
        public void SelfCompareMembers#()
        {
            var text = "a";
            Assert.Equal(text.Length, text.Length);
            Assert.Equal(text.Length, text.Length + 1);
            Assert.Equal(this, this);
            Assert.Equal(1, 1);
            Assert.Equal(Compute#(), Compute#());
        }
        public int Compute#() => 1;
        [Fact]
        public void Reversed#()
        {
            var actual = 1;
            Assert.Equal(actual, 1);
            Assert.Equal(actual, 2);
            Assert.Equal(1, actual);
            Assert.AreEqual(actual, "x".Length);
            Assert.NotEqual(actual, 3);
            Assert.Equal(actual: actual, expected: 1);
            Assert.Equal(expected: 1, actual: actual);
        }
        [Fact]
        public void ReversedNamed#()
        {
            var text = "text";
            Assert.Equal(text, "text");
            Assert.Equal(text.Length, 4);
            Assert.Equal(null, text);
            Assert.Equal(text, null);
        }
        [Fact]
        public void BooleanLiteral#()
        {
            var flag = true;
            Assert.Equal(true, flag);
            Assert.Equal(flag, true);
            Assert.Equal(false, flag);
            Assert.AreEqual(true, flag);
            Assert.NotEqual(true, flag);
            Assert.True(true);
            Assert.False(false);
            Assert.IsTrue(true);
            Assert.That(flag, Is.True);
            Assert.That(flag == true);
            Assert.That(flag, Is.EqualTo(true));
        }
        [Fact]
        public void BooleanLiteralNullable#()
        {
            bool? maybe = true;
            Assert.Equal(true, maybe);
            Assert.Equal(maybe, false);
            Assert.True(maybe == true);
        }
        [Theory]
        public void NoData#(int value)
        {
            Assert.True(value > 0);
        }
        [Theory]
        [InlineData(1)]
        public void WithData#(int value)
        {
            Assert.True(value > 0);
        }
        [Test]
        [TestCase(1, 2)]
        public void WithCases#(int first, int second)
        {
            Assert.Equal(first, second);
        }
        [Test]
        public void TestNoParameters#()
        {
            Assert.True(1 > 0);
        }
        [Test]
        public void TestNoData#(int value, string text)
        {
            Assert.True(value > 0 && text != null);
        }
        [Theory]
        public void CancellationOnly#(CancellationToken cancellationToken)
        {
            Assert.True(cancellationToken.CanBeCanceled);
        }
        [Fact]
        public void Optional#(int value = 1)
        {
            Assert.True(value > 0);
        }
        [Theory]
        public void Generic#<T>(T value)
        {
            Assert.Null(value);
        }
        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Expected#()
        {
            throw new InvalidOperationException();
        }
        [ExpectedException(typeof(ArgumentException))]
        public void ExpectedWithoutTest#()
        {
            throw new ArgumentException();
        }
        [Fact]
        [ExpectedException(typeof(Exception))]
        public void ExpectedFact#()
        {
        }
        [Test, ExpectedException(typeof(Exception))]
        public void ExpectedCombined#()
        {
            throw new Exception();
        }
        [Test]
        public void Throws#()
        {
            Assert.That(true);
        }
        """,
    ];

    /// <summary>Statements aimed at SST2500 to SST2507.</summary>
    private static readonly string[] Statements =
    [
        """
        System.Diagnostics.Debug.Assert(a == a);
        System.Diagnostics.Debug.Assert(true);
        System.Diagnostics.Trace.Assert(a == 1);
        """,
        """
        System.Diagnostics.Debug.Assert(s != null, "message");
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
