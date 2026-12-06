// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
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
    [Arguments("FromMicroseconds")]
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

    /// <summary>Verifies lookalike TimeSpan types in other namespaces or without a public static Zero field are clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task CustomTimeSpanShapesAreCleanAsync()
    {
        await new VerifyTimeSpan.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.NetStandard20,
            TestCode = """
                namespace Other
                {
                    public struct TimeSpan
                    {
                        public static readonly TimeSpan Zero;

                        public static TimeSpan FromDays(int days) => default;
                    }
                }

                class C
                {
                    Other.TimeSpan M() => Other.TimeSpan.FromDays(0);
                }
                """,
        }.RunAsync(CancellationToken.None);

        var stubs = new[]
        {
            "public TimeSpan FromDays(int days) => default; public static readonly TimeSpan Zero;",
            "public static TimeSpan FromDays(int days) => default;",
            "public static TimeSpan FromDays(int days) => default; public static TimeSpan Zero() => default;",
            "public static TimeSpan FromDays(int days) => default; public readonly TimeSpan Zero;",
            "public static TimeSpan FromDays(int days) => default; private static readonly TimeSpan Zero;",
            "public static TimeSpan FromDays(int days, int hours = 0) => default; public static readonly TimeSpan Zero;",
        };

        foreach (var members in stubs)
        {
            var diagnostics = await AnalyzeStubTimeSpanAsync(members);
            await Assert.That(diagnostics).IsEmpty();
        }
    }

    /// <summary>Verifies an int-typed factory overload on System.TimeSpan with a public static Zero field is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task IntegerZeroFactoryOnTimeSpanIsReportedAsync()
    {
        var diagnostics = await AnalyzeStubTimeSpanAsync(
            "public static readonly TimeSpan Zero; public static TimeSpan FromDays(int days) => default;");
        await Assert.That(diagnostics).Count().IsEqualTo(1);
    }

    /// <summary>Runs <see cref="Sst2292TimeSpanZeroAnalyzer"/> against a custom <c>System.TimeSpan</c> stub.</summary>
    /// <param name="members">The members inside <c>System.TimeSpan</c>.</param>
    /// <returns>The analyzer diagnostics.</returns>
    private static Task<ImmutableArray<Diagnostic>> AnalyzeStubTimeSpanAsync(string members)
    {
        var tree = CSharpSyntaxTree.ParseText(
            $$"""
            namespace System
            {
                public struct TimeSpan
                {
                    {{members}}
                }
            }

            class C
            {
                System.TimeSpan Run() => System.TimeSpan.FromDays(0);

                System.TimeSpan NonZero() => System.TimeSpan.FromDays(1);
            }
            """);
        var compilation = CSharpCompilation.Create(
            "StubTimeSpan",
            [tree],
            [RuntimeMetadataReferences.CoreLibrary],
            new(OutputKind.DynamicallyLinkedLibrary));
        return compilation
            .WithAnalyzers([new Sst2292TimeSpanZeroAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(CancellationToken.None);
    }

    /// <summary>Runs the analyzer against the .NET 8 reference set.</summary>
    /// <param name="source">The markup source.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task RunAsync(string source) =>
        new VerifyTimeSpan.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(CancellationToken.None);
}
