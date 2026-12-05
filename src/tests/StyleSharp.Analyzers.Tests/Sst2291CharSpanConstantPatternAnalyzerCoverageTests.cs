// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;
using VerifyCharSpan = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2291CharSpanConstantPatternAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the receiver, argument and language-version checks of <see cref="Sst2291CharSpanConstantPatternAnalyzer"/>.</summary>
public class Sst2291CharSpanConstantPatternAnalyzerCoverageTests
{
    /// <summary>Verifies a mutable char span compared with a literal is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MutableSpanIsReportedAsync() => RunAsync(
            """
            using System;

            class C
            {
                bool IsEnd(Span<char> text) => {|SST2291:text.SequenceEqual("end")|};
            }
            """,
            LanguageVersion.Preview);

    /// <summary>Verifies shapes that are not a single-literal span comparison are left alone.</summary>
    /// <param name="members">The members of the test class.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("bool M(ReadOnlySpan<char> text, IEqualityComparer<char> comparer) => text.SequenceEqual(\"end\", comparer);")]
    [Arguments("bool M(ReadOnlySpan<int> values, ReadOnlySpan<int> other) => values.SequenceEqual(other);")]
    [Arguments("bool M(Other other) => other.SequenceEqual(\"end\");")]
    [Arguments("bool M(ReadOnlySpan<char> text) => text.SequenceEqual(\"end\".AsSpan());")]
    [Arguments("bool M(ReadOnlySpan<char> text) => Equal(text);\n    bool Equal(ReadOnlySpan<char> text) => text.Length == 0;")]
    public Task OtherShapesAreCleanAsync(string members) => RunAsync(
            $$"""
            using System;
            using System.Collections.Generic;

            class Other
            {
                public bool SequenceEqual(string value) => value.Length == 0;
            }

            class C
            {
                {{members}}
            }
            """,
            LanguageVersion.Preview);

    /// <summary>Verifies the rule is silent before C# 11 can use a span constant pattern.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OlderLanguageVersionIsCleanAsync() => RunAsync(
            """
            using System;

            class C
            {
                bool IsEnd(ReadOnlySpan<char> text) => text.SequenceEqual("end");
            }
            """,
            LanguageVersion.CSharp10);

    /// <summary>Runs the analyzer at the requested language version.</summary>
    /// <param name="source">The markup source.</param>
    /// <param name="languageVersion">The language version to parse with.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, LanguageVersion languageVersion)
    {
        var test = new VerifyCharSpan.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source };

        test.SolutionTransforms.Add((solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(languageVersion));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
