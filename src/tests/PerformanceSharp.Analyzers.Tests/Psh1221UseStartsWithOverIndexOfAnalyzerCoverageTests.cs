// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1221UseStartsWithOverIndexOfAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the overload probe and rejection paths of <see cref="Psh1221UseStartsWithOverIndexOfAnalyzer"/>.</summary>
public class Psh1221UseStartsWithOverIndexOfAnalyzerCoverageTests
{
    /// <summary>Verifies the overload set reports nothing available when every overload is missing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NoOverloadsMeansNothingIsAvailableAsync()
    {
        var overloads = new Psh1221UseStartsWithOverIndexOfAnalyzer.StartsWithOverloads(false, false, false);

        await Assert.That(overloads.HasAny).IsFalse();
    }

    /// <summary>Verifies a lone char overload counts as available.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CharOverloadAloneIsAvailableAsync()
    {
        var overloads = new Psh1221UseStartsWithOverIndexOfAnalyzer.StartsWithOverloads(true, false, false);

        await Assert.That(overloads.HasAny).IsTrue();
    }

    /// <summary>Verifies a lone string overload counts as available.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StringOverloadAloneIsAvailableAsync()
    {
        var overloads = new Psh1221UseStartsWithOverIndexOfAnalyzer.StartsWithOverloads(false, true, false);

        await Assert.That(overloads.HasAny).IsTrue();
    }

    /// <summary>Verifies a lone string-comparison overload counts as available.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StringComparisonOverloadAloneIsAvailableAsync()
    {
        var overloads = new Psh1221UseStartsWithOverIndexOfAnalyzer.StartsWithOverloads(false, false, true);

        await Assert.That(overloads.HasAny).IsTrue();
    }

    /// <summary>Verifies a char search is left alone where no char StartsWith exists.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CharSearchWithoutCharStartsWithIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net462,
            """
            public class C
            {
                public bool M(string text) => text.IndexOf('a') == 0;
            }
            """);

    /// <summary>Verifies a string search with a start index is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StringSearchWithStartIndexIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            public class C
            {
                public bool M(string text) => text.IndexOf("a", 1) == 0;
            }
            """);

    /// <summary>Verifies a char search with a start index is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CharSearchWithStartIndexIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            public class C
            {
                public bool M(string text) => text.IndexOf('a', 1) == 0;
            }
            """);

    /// <summary>Verifies an IndexOf on another type is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task IndexOfOnOtherTypeIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            using System;

            public class C
            {
                public bool M(int[] items) => Array.IndexOf(items, 1) == 0;
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="references">The reference assemblies.</param>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(ReferenceAssemblies references, string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = references, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
