// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Fuzzes the SST2005 to SST2019 modernization analyzers and their code fixes with generated programs.</summary>
public class ModernizationRulesSst2005ToSst2019FuzzTests
{
    /// <summary>The analyzers and code fixes under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(PatternMatchingAnalyzer),
            typeof(Sst2008IsNotPatternAnalyzer),
            typeof(Sst2010UseTimeProviderAnalyzer),
            typeof(Sst2011RecordInstantsInUtcAnalyzer),
            typeof(Sst2012UseGuidEmptyAnalyzer),
            typeof(Sst2014AvoidGotoAnalyzer),
            typeof(Sst2015IsolateIncrementAnalyzer),
            typeof(Sst2016PreferDateTimeOffsetAnalyzer),
            typeof(Sst2017UseDateOnlyOrTimeOnlyAnalyzer),
            typeof(Sst2019NullCheckOverTypeCheckAnalyzer),
        ],
        [
            typeof(IsPatternOverAsNullCheckCodeFixProvider),
            typeof(NegatedIsPatternCodeFixProvider),
            typeof(DeclarationPatternCodeFixProvider),
            typeof(Sst2008IsNotPatternCodeFixProvider),
            typeof(Sst2011RecordInstantsInUtcCodeFixProvider),
            typeof(Sst2012UseGuidEmptyCodeFixProvider),
            typeof(Sst2019NullCheckOverTypeCheckCodeFixProvider),
        ]);

    /// <summary>Class members aimed at SST2005 to SST2019.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public int IsCast#(object value)
        {
            if (value is string)
            {
                var text = (string)value;
                return text.Length;
            }

            return 0;
        }
        public int IsCastReused#(object value)
        {
            if (value is string)
            {
                var text = (string)value;
                return text.Length + ((string)value).Length;
            }

            return 0;
        }
        public int IsCastValue#(object value)
        {
            if (value is int)
            {
                int number = (int)value;
                return number;
            }

            return 0;
        }
        public int IsCastElse#(object value)
        {
            if (value is string && value != null)
            {
                var text = (string)value;
                return text.Length;
            }
            else
            {
                return 0;
            }
        }
        """,
        """
        public int AsNull#(object value)
        {
            var text = value as string;
            if (text != null)
            {
                return text.Length;
            }

            return 0;
        }
        public int AsNullEquals#(object value)
        {
            var text = value as string;
            if (text == null)
            {
                return 0;
            }

            return text.Length;
        }
        public int AsNullDeclared#(object value)
        {
            string? text = value as string;
            return text != null ? text.Length : 0;
        }
        """,
        """
        public bool NotIs#(object value) => !(value is string);
        public bool NotIsNull#(object? value) => !(value is null);
        public bool NotIsPattern#(object value) => !(value is string { Length: > 3 });
        public bool NotIsNested#(object value, object other) => !(value is string) && !(other is int);
        public int NotIsStatement#(object value)
        {
            if (!(value is string text))
            {
                return 0;
            }

            return text.Length;
        }
        public bool NotIsParenthesised#(object value) => !((value is string));
        """,
        """
        public DateTime Now#() => DateTime.UtcNow;
        public DateTimeOffset OffsetNow#() => DateTimeOffset.UtcNow;
        public DateTime LocalNow#() => DateTime.Now;
        public DateTimeOffset LocalOffsetNow#() => DateTimeOffset.Now;
        public DateTime Today#() => DateTime.Today;
        public long Ticks#() => DateTime.UtcNow.Ticks;
        public bool Expired#(DateTime deadline) => DateTime.UtcNow > deadline;
        public DateTime Provider#(TimeProvider provider) => provider.GetUtcNow().UtcDateTime;
        """,
        """
        public sealed record Stamp#(DateTime Created, DateTimeOffset Updated);

        public sealed class Entity#
        {
            public DateTime Created { get; set; } = DateTime.Now;
            public DateTimeOffset Updated { get; set; } = DateTimeOffset.Now;
            public DateTime Utc { get; set; } = DateTime.UtcNow;
            public DateTime Fixed { get; set; } = new DateTime(2020, 1, 1);
            public DateTime Specified { get; set; } = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            public DateTime Converted { get; set; } = DateTime.Now.ToUniversalTime();
        }
        """,
        """
        public Guid Empty#() => new Guid();
        public Guid EmptyDefault#() => default(Guid);
        public Guid EmptyLiteral#() => default;
        public Guid EmptyText#() => new Guid("00000000-0000-0000-0000-000000000000");
        public Guid EmptyBytes#() => new Guid(new byte[16]);
        public bool IsEmpty#(Guid value) => value == new Guid() || value == default || value != Guid.Empty;
        public Guid Fresh#() => Guid.NewGuid();
        public Guid? EmptyNullable#() => new Guid();
        """,
        """
        public int Jump#(int value)
        {
            if (value > 3)
            {
                goto done;
            }

            value++;
        done:
            return value;
        }
        public int JumpSwitch#(int value)
        {
            switch (value)
            {
                case 1:
                    value++;
                    goto case 2;
                case 2:
                    value++;
                    goto default;
                default:
                    value++;
                    break;
            }

            return value;
        }
        public int JumpLoop#(int[] values)
        {
            var total = 0;
            foreach (var value in values)
            {
                if (value < 0)
                {
                    goto exit;
                }

                total += value;
            }

        exit:
            return total;
        }
        """,
        """
        public int Increment#(int[] values, int index)
        {
            values[index++] = 1;
            values[--index] = 2;
            var copy = index++;
            return copy + index--;
        }
        public int IncrementArgument#(int value) => Math.Max(value++, 1);
        public int IncrementCondition#(int value) => value++ > 3 ? value-- : value;
        public int IncrementStatement#(int value)
        {
            value++;
            ++value;
            value--;
            return value;
        }
        public int IncrementLoop#(int[] values)
        {
            var total = 0;
            for (var i = 0; i < values.Length; i++)
            {
                total += values[i++];
            }

            return total;
        }
        public int IncrementMember# = 0;
        public int IncrementField#() => IncrementMember#++ + IncrementMember#++;
        """,
        """
        public DateTime Created# = DateTime.Now;
        public DateTime CreatedProperty# { get; set; }
        public DateTime? Maybe# { get; set; }
        public DateTime Convert#(DateTime value, DateTime other) => value > other ? value : other;
        public List<DateTime> Many#() => new List<DateTime> { DateTime.UtcNow };
        public DateTimeOffset Offset# = DateTimeOffset.UtcNow;
        public Dictionary<string, DateTime> Map# { get; } = new Dictionary<string, DateTime>();
        public (DateTime Start, DateTime End) Range#() => (DateTime.UtcNow, DateTime.UtcNow);
        """,
        """
        public DateTime Date#(DateTime value) => value.Date;
        public TimeSpan Time#(DateTime value) => value.TimeOfDay;
        public DateTime TodayDate#() => DateTime.Today;
        public DateTime NowDate#() => DateTime.Now.Date;
        public DateTime Midnight#() => new DateTime(2020, 1, 1);
        public DateTime Midnight#(int year) => new DateTime(year, 1, 1, 0, 0, 0);
        public DateTime Clock#() => new DateTime(1, 1, 1, 10, 30, 0);
        public DateTime Both#() => new DateTime(2020, 1, 1, 10, 30, 0);
        public DateTime DateAndTime#(DateTime value) => value.Date.Add(value.TimeOfDay);
        public DateOnly Only#(DateTime value) => DateOnly.FromDateTime(value);
        public int Parts#(DateTime value) => value.Year + value.Month + value.Hour;
        """,
        """
        public bool NullCheck#(object value) => value is object;
        public bool NullCheckNegated#(object value) => !(value is object);
        public bool NullCheckTyped#(string value) => value is string;
        public bool NullCheckNegatedTyped#(string value) => !(value is string);
        public bool NullCheckNullable#(string? value) => value is string;
        public bool NullCheckBase#(string value) => value is object;
        public bool NullCheckGeneric#<T>(T value) => value is T;
        public bool NullCheckConstraint#<T>(T value) where T : class => value is T;
        public bool NullCheckDerived#(object value) => value is string;
        public bool NullCheckStruct#(int value) => value is int;
        public bool NullCheckDeclaration#(string value) => value is string text && text.Length > 0;
        """,
        """
        public class Indexed#
        {
            public int this[DateTime stamp] => 0;
        }

        public class IndexedSecond#
        {
            public string this[int index, DateTime when] => string.Empty;
        }

        public class IndexedNullable#
        {
            public int this[DateTime? stamp] => 0;
        }

        public class IndexedOffset#
        {
            public int this[DateTimeOffset stamp] => 0;
        }

        private class IndexedHidden#
        {
            public int this[DateTime stamp] => 0;
        }

        public class IndexedSetter#
        {
            public DateTime this[int index]
            {
                get => DateTime.UnixEpoch;
                set { }
            }
        }
        """,
    ];

    /// <summary>Statements aimed at SST2005 to SST2019.</summary>
    private static readonly string[] Statements =
    [
        """
        object boxed# = s;
        if (boxed# is string)
        {
            var text# = (string)boxed#;
            a += text#.Length;
        }
        """,
        """
        object boxedAs# = s;
        var textAs# = boxedAs# as string;
        if (textAs# != null)
        {
            a += textAs#.Length;
        }
        """,
        """
        object boxedNot# = s;
        if (!(boxedNot# is string))
        {
            a--;
        }
        if (!(boxedNot# is null))
        {
            a++;
        }
        """,
        """
        var now# = DateTime.UtcNow;
        var offset# = DateTimeOffset.UtcNow;
        var local# = DateTime.Now;
        a += now#.Year + offset#.Year + local#.Year;
        """,
        """
        var empty# = new Guid();
        var also# = default(Guid);
        if (empty# == also# || empty# == Guid.Empty)
        {
            a++;
        }
        """,
        """
        if (a > 100)
        {
            goto skip#;
        }

        a++;
        skip#:
        a++;
        """,
        """
        var cursor# = 0;
        xs[cursor#++] = 1;
        a += cursor#++;
        a += xs[--cursor#];
        """,
        """
        var day# = DateTime.Today;
        var time# = DateTime.Now.TimeOfDay;
        var date# = new DateTime(2020, 1, 1);
        a += day#.Day + time#.Hours + date#.Day;
        """,
        """
        object any# = s;
        if (any# is object)
        {
            a++;
        }
        if (!(any# is object))
        {
            a--;
        }
        """,
        """
        TimeProvider provider# = TimeProvider.System;
        var instant# = provider#.GetUtcNow();
        a += instant#.Second;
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
