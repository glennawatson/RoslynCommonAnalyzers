// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using VerifyTimeSpan = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2292TimeSpanZeroAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the factory names and operand checks of <see cref="Sst2292TimeSpanZeroAnalyzer"/>.</summary>
public class Sst2292TimeSpanZeroAnalyzerCoverageTests
{
    /// <summary>Verifies each unit factory called with zero is reported.</summary>
    /// <param name="factory">The factory name.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("FromDays")]
    [Arguments("FromHours")]
    [Arguments("FromMinutes")]
    [Arguments("FromSeconds")]
    [Arguments("FromMilliseconds")]
    [Arguments("FromTicks")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EveryFactoryWithZeroIsReportedAsync(string factory) =>
        RunAsync($$"""using System; class C { TimeSpan Duration => {|SST2292:TimeSpan.{{factory}}(0)|}; }""");

    /// <summary>Verifies calls that are not a zero-valued TimeSpan factory are left alone.</summary>
    /// <param name="members">The members of the test class.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("TimeSpan Duration => TimeSpan.FromHours(1);")]
    [Arguments("TimeSpan Duration(double value) => TimeSpan.FromMinutes(value);")]
    [Arguments("TimeSpan Duration => TimeSpan.FromTicks(5L);")]
    [Arguments("TimeSpan Duration => TimeSpan.Zero.Add(TimeSpan.Zero);")]
    [Arguments("int Duration => Other.FromSeconds(0);")]
    [Arguments("int Duration => new Other().Seconds(0);")]
    [Arguments("TimeSpan Duration(Func<double, TimeSpan> factory) => factory(0);")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task OtherCallsAreCleanAsync(string members) =>
        RunAsync(
            $$"""
            using System;

            class Other
            {
                public static int FromSeconds(double value) => 0;

                public int Seconds(double value) => 0;
            }

            class C
            {
                {{members}}
            }
            """);

    /// <summary>Runs the analyzer against the .NET 8 reference set.</summary>
    /// <param name="source">The markup source.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task RunAsync(string source) =>
        new VerifyTimeSpan.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(CancellationToken.None);
}
