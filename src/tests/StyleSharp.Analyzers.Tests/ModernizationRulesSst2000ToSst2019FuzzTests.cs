// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the modernization analyzers and code fixes from SST2000 to SST2019 with generated programs.</summary>
public class ModernizationRulesSst2000ToSst2019FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(ArgumentGuardAnalyzer),
            typeof(PatternMatchingAnalyzer),
            typeof(Sst2008IsNotPatternAnalyzer),
            typeof(Sst2011RecordInstantsInUtcAnalyzer),
            typeof(Sst2013MergeNestedIfAnalyzer),
            typeof(Sst2018RedundantNullCheckBesidePatternAnalyzer),
            typeof(Sst2019NullCheckOverTypeCheckAnalyzer),
        ],
        [
            typeof(ArgumentGuardCodeFixProvider),
            typeof(DeclarationPatternCodeFixProvider),
            typeof(IsPatternOverAsNullCheckCodeFixProvider),
            typeof(NegatedIsPatternCodeFixProvider),
            typeof(Sst2008IsNotPatternCodeFixProvider),
            typeof(Sst2011RecordInstantsInUtcCodeFixProvider),
            typeof(Sst2013MergeNestedIfCodeFixProvider),
            typeof(Sst2018RedundantNullCheckBesidePatternCodeFixProvider),
            typeof(Sst2019NullCheckOverTypeCheckCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2000 to SST2019.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public void CheckNull#(object value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }
        }
        """,
        """
        public void CheckRefLike#<T>(T value)
            where T : allows ref struct
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }
        }

        public void CheckRefLikeWriter#<T>(T value)
            where T : System.Buffers.IBufferWriter<byte>, allows ref struct
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
        }

        public void CheckBoxable#<T>(T value)
        {
            if (value is null) throw new ArgumentNullException(nameof(value));
        }

        public void CheckNullableValue#(int? value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
        }
        """,
        """
        public void CheckEqualsNull#(string value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
        }
        """,
        """
        public void CheckLiteralName#(string value)
        {
            if (null == value)
            {
                throw new ArgumentNullException("value");
            }

            Console.WriteLine(value);
        }
        """,
        """
        public void CheckNullWithMessage#(string value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value), "must be set");
            }
        }
        """,
        """
        public void WrongParameterName#(string value, string other)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(other));
            }
        }
        """,
        """
        public void CheckEmpty#(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                throw new ArgumentException("empty", nameof(text));
            }
        }
        """,
        """
        public void CheckWhiteSpace#(string text)
        {
            // keep this comment
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("blank", nameof(text));
        }
        """,
        """
        public void CheckNullThenEmpty#(string text)
        {
            if (text is null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            if (text.Length == 0)
            {
                throw new ArgumentException("empty", nameof(text));
            }
        }
        """,
        """
        public static void CheckStatic#(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }
        }
        """,
        """
        public string CheckExpression#(string text) => text ?? throw new ArgumentNullException(nameof(text));
        """,
        """
        public void CheckLocalFunction#(string text)
        {
            void Inner(string value)
            {
                if (value is null)
                {
                    throw new ArgumentNullException(nameof(value));
                }
            }

            Inner(text);
        }
        """,
        """
        public IEnumerable<int> CheckIterator#(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            yield return text.Length;
        }
        """,
        """
        public async Task CheckAsync#(string text)
        {
            if (text is null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            await Task.Yield();
        }
        """,
        """
        private bool _disposed#;

        public void Dispose#() => _disposed# = true;

        public void UseDisposed#()
        {
            if (_disposed#) throw new ObjectDisposedException(nameof(%));
        }
        """,
        """
        private bool _closed#;

        public void Close#() => _closed# = true;

        public void UseClosed#()
        {
            if (_closed#)
            {
                throw new ObjectDisposedException(GetType().FullName);
            }
        }
        """,
        """
        public void CheckNegative#(int value)
        {
            if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
        }
        """,
        """
        public void CheckRange#(int value)
        {
            if (value < 1 || value > 10)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "out of range");
            }
        }
        """,
        """
        public void CheckZero#(int value)
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
        }
        """,
        """
        public void CheckEqual#(int value, int other)
        {
            if (value == other)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
        }
        """,
        """
        public void CheckTwoParameters#(string first, string second)
        {
            if (first is null) throw new ArgumentNullException(nameof(first));
            if (second is null) throw new ArgumentNullException(nameof(second));
        }
        """,
        """
        public void CheckThenElse#(string value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }
            else
            {
                Console.WriteLine(value);
            }
        }
        """,
        """
        public void NotAGuard#(string value)
        {
            if (value is null)
            {
                Console.WriteLine("null");
                throw new ArgumentNullException(nameof(value));
            }
        }
        """,
        """
        public void ThrowsOtherException#(string value)
        {
            if (value is null)
            {
                throw new InvalidOperationException("null");
            }
        }
        """,
        """
        public bool IsText#(object value) => (value as string) != null;
        """,
        """
        public bool IsNotText#(object value) => (value as string) == null;
        """,
        """
        public bool IsNotTextNegated#(object value) => !(value is string);
        """,
        """
        public int LengthViaCast#(object value)
        {
            if (value is string)
            {
                var text = (string)value;
                return text.Length;
            }

            return 0;
        }
        """,
        """
        public int LengthViaCastOnlyIf#(object value)
        {
            if (value is string)
            {
                return ((string)value).Length;
            }

            return 0;
        }
        """,
        """
        public int LengthWithNotPattern#(object value)
        {
            if (!(value is string text))
            {
                return 0;
            }

            return text.Length;
        }
        """,
        """
        public int LengthViaAs#(object value)
        {
            var text = value as string;
            if (text != null)
            {
                return text.Length;
            }

            return 0;
        }
        """,
        """
        public int LengthViaAsEqualsNull#(object value)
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
        public int GenericPattern#<T>(object value) where T : class
        {
            if (value is T)
            {
                var item = (T)value;
                return item.GetHashCode();
            }

            return 0;
        }
        """,
        """
        public int NullablePattern#(object value)
        {
            if (value is int)
            {
                var number = (int)value;
                return number;
            }

            return 0;
        }
        """,
        """
        public DateTime Created# { get; } = DateTime.Now;
        """,
        """
        public DateTime Stamp#() => DateTime.Now;
        """,
        """
        public DateTimeOffset Offset# { get; set; } = DateTimeOffset.Now;
        """,
        """
        public DateTime UtcStamp#() => DateTime.UtcNow;
        """,
        """
        public DateTime Today#() => DateTime.Today;
        """,
        """
        public sealed record Audit#(DateTime Created, string Name)
        {
            public DateTime Updated { get; init; } = DateTime.Now;
        }
        """,
        """
        public sealed record AuditUtc#(DateTime Created)
        {
            public DateTime Updated { get; init; } = DateTime.UtcNow;
        }
        """,
        """
        public void NestedIf#(bool first, bool second)
        {
            if (first)
            {
                if (second)
                {
                    Console.WriteLine(1);
                }
            }
        }
        """,
        """
        public void NestedIfNoBraces#(bool first, bool second)
        {
            if (first)
                if (second)
                    Console.WriteLine(1);
        }
        """,
        """
        public void NestedIfWithElse#(bool first, bool second)
        {
            if (first)
            {
                if (second)
                {
                    Console.WriteLine(1);
                }
            }
            else
            {
                Console.WriteLine(2);
            }
        }
        """,
        """
        public void NestedIfInnerElse#(bool first, bool second)
        {
            if (first)
            {
                if (second)
                {
                    Console.WriteLine(1);
                }
                else
                {
                    Console.WriteLine(2);
                }
            }
        }
        """,
        """
        public void NestedIfWithOr#(bool first, bool second, bool third)
        {
            if (first || second)
            {
                if (third)
                {
                    Console.WriteLine(1);
                }
            }
        }
        """,
        """
        public void NestedIfWithComments#(bool first, bool second)
        {
            // outer
            if (first)
            {
                // inner
                if (second)
                {
                    Console.WriteLine(1); // body
                }
            }
        }
        """,
        """
        public void NestedIfWithOtherStatement#(bool first, bool second)
        {
            if (first)
            {
                Console.WriteLine(0);
                if (second)
                {
                    Console.WriteLine(1);
                }
            }
        }
        """,
        """
        public void NestedIfThreeDeep#(bool first, bool second, bool third)
        {
            if (first)
            {
                if (second)
                {
                    if (third)
                    {
                        Console.WriteLine(1);
                    }
                }
            }
        }
        """,
        """
        public void NestedIfPreprocessor#(bool first, bool second)
        {
            if (first)
            {
        ##if DEBUG
                if (second)
                {
                    Console.WriteLine(1);
                }
        ##endif
            }
        }
        """,
        """
        public void NestedIfBlockComments#(bool first, bool second)
        {
            if (first) /* outer */
            {
                /* inner */ if (second) /* check */
                {
                    Console.WriteLine(1);
                }
            }
        }
        """,
        """
        public bool RedundantNullCheck#(object value) => value != null && value is string;
        """,
        """
        public bool RedundantNullCheckReversed#(object value) => value is string && value != null;
        """,
        """
        public bool RedundantNullCheckWithOtherCondition#(object value, bool flag) => flag && value != null && value is string;
        """,
        """
        public bool RedundantNullCheckPattern#(object value) => value is not null && value is string;
        """,
        """
        public bool NullCheckOverTypeCheck#(string value) => value is object;
        """,
        """
        public bool NullCheckOverNegatedTypeCheck#(string value) => value is not object;
        """,
        """
        public bool NullCheckOverNullableTypeCheck#(int? value) => value is object;
        """,
        """
        public bool NullCheckGeneric#<T>(T value) => value is object;
        """,
    ];

    /// <summary>Statements aimed at SST2000 to SST2019.</summary>
    private static readonly string[] Statements =
    [
        """
        if (s is null)
        {
            throw new ArgumentNullException(nameof(s));
        }
        """,
        """
        if (xs == null) throw new ArgumentNullException(nameof(xs));
        """,
        """
        if (string.IsNullOrEmpty(s))
        {
            throw new ArgumentException("empty", nameof(s));
        }
        """,
        """
        if (string.IsNullOrWhiteSpace(s)) throw new ArgumentException("blank", nameof(s));
        """,
        """
        if (a < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(a));
        }
        """,
        """
        if (a > xs.Length) throw new ArgumentOutOfRangeException(nameof(a), a, "too big");
        """,
        """
        if (a == 0 || s == null)
        {
            throw new ArgumentNullException(nameof(s));
        }
        """,
        """
        object boxed# = s;
        if (boxed# is string)
        {
            var text# = (string)boxed#;
            a += text#.Length;
        }
        """,
        """
        object boxed# = s;
        var parsed# = boxed# as string;
        if (parsed# != null)
        {
            a += parsed#.Length;
        }
        """,
        """
        object boxed# = s;
        var parsed# = boxed# as string;
        if (parsed# == null)
        {
            a = 0;
        }
        else
        {
            a += parsed#.Length;
        }
        """,
        """
        object boxed# = s;
        if ((boxed# as string) != null)
        {
            a++;
        }
        """,
        """
        object boxed# = s;
        var notText# = !(boxed# is string);
        if (notText#)
        {
            a--;
        }
        """,
        """
        object boxed# = s;
        if (!(boxed# is string text#))
        {
            a = 0;
        }
        else
        {
            a += text#.Length;
        }
        """,
        """
        object boxed# = a;
        if (boxed# is int)
        {
            var number# = (int)boxed#;
            a += number#;
        }
        """,
        """
        object boxed# = s;
        var both# = boxed# != null && boxed# is string;
        if (both#)
        {
            a++;
        }
        """,
        """
        var hasText# = s is object;
        var missingText# = s is not object;
        if (hasText# && !missingText#)
        {
            a++;
        }
        """,
        """
        var now# = DateTime.Now;
        a += now#.Year;
        """,
        """
        var today# = DateTime.Today;
        a += today#.Day;
        """,
        """
        var offset# = DateTimeOffset.Now;
        a += offset#.Hour;
        """,
        """
        var utc# = DateTime.UtcNow;
        a += utc#.Second;
        """,
        """
        if (a > 1)
        {
            if (a < 9)
            {
                a++;
            }
        }
        """,
        """
        if (a > 1)
            if (a < 9)
                a++;
        """,
        """
        if (a > 1)
        {
            if (a < 9)
            {
                a++;
            }
            else
            {
                a--;
            }
        }
        """,
        """
        if (a > 1 || a < -5)
        {
            if (a != 3 && a != 4)
            {
                a++;
            }
        }
        """,
        """
        if (s != null)
        {
            // inner comment
            if (s.Length > 0)
            {
                a += s.Length; // trailing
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
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
