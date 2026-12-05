// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1413UseUnixEpochFieldAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the argument and constructor checks in <see cref="Psh1413UseUnixEpochFieldAnalyzer"/>.</summary>
public class Psh1413UseUnixEpochFieldAnalyzerCoverageTests
{
    /// <summary>Verifies named arguments, other constructed types and non-epoch components are all left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonEpochCreationsAreCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System;
                       using System.Globalization;

                       public class C
                       {
                           private static readonly TimeSpan Zero = TimeSpan.FromHours(1);

                           public DateTime Named() => new DateTime(year: 1970, month: 1, day: 1);

                           public TimeSpan OtherType() => new TimeSpan(1970, 1, 1);

                           public DateTime WrongYear() => new DateTime(1971, 1, 1);

                           public DateTime WrongMonth() => new DateTime(1970, 2, 1);

                           public DateTime LocalKind() => new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);

                           public DateTime KindFromLocal()
                           {
                               var kind = DateTimeKind.Utc;
                               return new DateTime(1970, 1, 1, 0, 0, 0, kind);
                           }

                           public DateTime WithCalendar() => new DateTime(1970, 1, 1, 0, 0, 0, new GregorianCalendar());

                           public DateTimeOffset OffsetOfAnHour() => new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.FromHours(1));

                           public DateTimeOffset OffsetFromMaxValue() => new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.MaxValue);

                           public DateTimeOffset OffsetFromUserField() => new DateTimeOffset(1970, 1, 1, 0, 0, 0, Zero);
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies the offset overload that spells out a zero offset is still reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OffsetEpochWithZeroOffsetIsReportedAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System;

                       public class C
                       {
                           public DateTimeOffset M() => {|PSH1413:new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero)|};
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
