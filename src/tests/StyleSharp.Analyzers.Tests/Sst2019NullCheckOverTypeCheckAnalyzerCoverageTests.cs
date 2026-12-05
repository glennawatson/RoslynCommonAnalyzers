// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using VerifyNullCheck = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2019NullCheckOverTypeCheckAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the type and language-version gates of <see cref="Sst2019NullCheckOverTypeCheckAnalyzer"/>.</summary>
public class Sst2019NullCheckOverTypeCheckAnalyzerCoverageTests
{
    /// <summary>Verifies a type test against <c>object</c> is left alone before C# 9 can spell the null pattern.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ObjectTypeTestIsCleanBeforeCSharp9Async() => RunAsync(
            """
            internal class C
            {
                public bool M(object o) => o is object;
            }
            """,
            LanguageVersion.CSharp8);

    /// <summary>Verifies type tests against other types are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OtherTypeTestsAreCleanAsync() => RunAsync(
            """
            internal class C
            {
                public bool M(object o) => o is string;

                public bool N(object o) => o is not string;
            }
            """,
            LanguageVersion.Preview);

    /// <summary>Runs the analyzer at the requested language version.</summary>
    /// <param name="source">The markup source.</param>
    /// <param name="languageVersion">The language version to parse with.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, LanguageVersion languageVersion)
    {
        var test = new VerifyNullCheck.Test { TestCode = source };

        test.SolutionTransforms.Add((solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(languageVersion));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
