// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1218SearchWithStartIndexAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the rejection paths of <see cref="Psh1218SearchWithStartIndexAnalyzer"/>.</summary>
public class Psh1218SearchWithStartIndexAnalyzerCoverageTests
{
    /// <summary>Verifies a two-argument char search without a comparison is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TwoArgumentSearchWithoutComparisonIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            using System;

            public class C
            {
                public int M(string text, int start) => text.Substring(start).IndexOf('a', 1);
            }
            """);

    /// <summary>Verifies a culture-sensitive string search is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CultureSensitiveStringSearchIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            using System;

            public class C
            {
                public int M(string text, int start) => text.Substring(start).IndexOf("a");
            }
            """);

    /// <summary>Verifies a Substring declared on a user type is not mistaken for the string one.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SubstringOnOtherTypeIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net90,
            """
            using System;

            public class Slicer
            {
                public string Substring(int start) => "";
            }

            public class C
            {
                public int M(Slicer slicer) => slicer.Substring(1).IndexOf('a');
            }
            """);

    /// <summary>Verifies a char StartsWith, which has no span overload on .NET 8, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CharStartsWithWithoutSpanOverloadIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net80,
            """
            using System;

            public class C
            {
                public bool M(string text, int start) => text.Substring(start).StartsWith('a');
            }
            """);

    /// <summary>Verifies the rule stays silent where the span API does not exist.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FrameworkWithoutSpanApiIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net462,
            """
            using System;

            public class C
            {
                public int M(string text, int start) => text.Substring(start).IndexOf('a');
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
