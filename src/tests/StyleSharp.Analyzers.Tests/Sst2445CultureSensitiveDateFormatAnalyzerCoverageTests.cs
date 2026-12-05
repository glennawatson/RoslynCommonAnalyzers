// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyDateFormat = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2445CultureSensitiveDateFormatAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2445 candidate filtering and nullable handling.</summary>
public class Sst2445CultureSensitiveDateFormatAnalyzerCoverageTests
{
    /// <summary>Checks a separator literal passed to a non-date formatting method is ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonDateFormattingCallIsCleanAsync() =>
        VerifyDateFormat.VerifyAnalyzerAsync("""
            class C
            {
                string M(int value) => value.ToString("0:0");
            }
            """);

    /// <summary>Checks a nullable date in an interpolation hole is unwrapped and reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NullableDateInterpolationIsReportedAsync() =>
        VerifyDateFormat.VerifyAnalyzerAsync("""
            using System;

            class C
            {
                string M(DateTime? value) => $"{value:{|SST2445:HH:mm|}}";
            }
            """);

    /// <summary>Checks an interpolation converted to a non-string type is ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FormattableStringInterpolationIsCleanAsync() =>
        VerifyDateFormat.VerifyAnalyzerAsync("""
            using System;

            class C
            {
                FormattableString M(DateTime value) => $"{value:HH:mm}";
            }
            """);

    /// <summary>Checks an interpolation hole that is not a date is ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonDateInterpolationHoleIsCleanAsync() =>
        VerifyDateFormat.VerifyAnalyzerAsync("""
            class C
            {
                string M(int value) => $"{value:0:0}";
            }
            """);
}
