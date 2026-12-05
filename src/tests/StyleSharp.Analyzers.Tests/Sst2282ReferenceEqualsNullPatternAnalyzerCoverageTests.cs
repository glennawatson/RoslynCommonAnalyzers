// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using VerifyReferenceEquals = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2282ReferenceEqualsNullPatternAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the language-version gate of <see cref="Sst2282ReferenceEqualsNullPatternAnalyzer"/>.</summary>
public class Sst2282ReferenceEqualsNullPatternAnalyzerCoverageTests
{
    /// <summary>Verifies a plain null check is left alone before C# 7 can spell the null pattern.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PlainCheckIsCleanBeforeCSharp7Async() => RunAsync(
            """
            internal class C
            {
                public bool M(object o) => object.ReferenceEquals(o, null);
            }
            """,
            LanguageVersion.CSharp6);

    /// <summary>Verifies a negated null check is left alone before C# 9 can spell the <c>not</c> pattern.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NegatedCheckIsCleanBeforeCSharp9Async() => RunAsync(
            """
            internal class C
            {
                public bool M(object o) => !object.ReferenceEquals(o, null);
            }
            """,
            LanguageVersion.CSharp8);

    /// <summary>Runs the analyzer at the requested language version.</summary>
    /// <param name="source">The markup source.</param>
    /// <param name="languageVersion">The language version to parse with.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, LanguageVersion languageVersion)
    {
        var test = new VerifyReferenceEquals.Test { TestCode = source };

        test.SolutionTransforms.Add((solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(languageVersion));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
