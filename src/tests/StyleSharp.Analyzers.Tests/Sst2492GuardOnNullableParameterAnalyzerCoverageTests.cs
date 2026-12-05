// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

using VerifyGuard = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2492GuardOnNullableParameterAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2492 receiver and parameter type shapes.</summary>
public class Sst2492GuardOnNullableParameterAnalyzerCoverageTests
{
    /// <summary>Checks a namespace-qualified throw helper receiver is recognised.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task QualifiedReceiverIsReportedAsync() =>
        RunAsync("""
            #nullable enable

            class C
            {
                void M(string? value)
                {
                    {|SST2492:System.ArgumentNullException.ThrowIfNull(value)|};
                }
            }
            """);

    /// <summary>Checks an annotated class-constrained type parameter is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AnnotatedTypeParameterIsReportedAsync() =>
        RunAsync("""
            #nullable enable
            using System;

            class C
            {
                void M<T>(T? value) where T : class
                {
                    {|SST2492:ArgumentNullException.ThrowIfNull(value)|};
                }
            }
            """);

    /// <summary>Checks a nullable value type and a helper on another receiver are clean.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NullableValueTypeAndOtherReceiverAreCleanAsync() =>
        RunAsync("""
            #nullable enable
            using System;

            class C
            {
                void M(int? number, string text)
                {
                    ArgumentNullException.ThrowIfNull(number);
                    this.ThrowIfNull(text);
                }

                void ThrowIfNull(object value)
                {
                }
            }
            """);

    /// <summary>Runs the verifier against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyGuard.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, };

        await test.RunAsync(CancellationToken.None);
    }
}
