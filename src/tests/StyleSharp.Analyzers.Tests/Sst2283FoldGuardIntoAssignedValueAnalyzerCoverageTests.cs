// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using VerifyFoldGuard = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2283FoldGuardIntoAssignedValueAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the guarded-value and language-version checks of <see cref="Sst2283FoldGuardIntoAssignedValueAnalyzer"/>.</summary>
public class Sst2283FoldGuardIntoAssignedValueAnalyzerCoverageTests
{
    /// <summary>Verifies a guarded field is left alone because a field read may have side effects through a property or race.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GuardedFieldIsCleanAsync() => RunAsync(
            """
            internal class C
            {
                public string Source;
                public string Target;

                public void M()
                {
                    if (Source == null)
                    {
                        throw new System.InvalidOperationException();
                    }

                    Target = Source;
                }
            }
            """,
            LanguageVersion.Preview);

    /// <summary>Verifies the guard is left alone before C# 7 introduces throw expressions.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GuardIsCleanBeforeCSharp7Async() => RunAsync(
            """
            internal class C
            {
                public string Target;

                public void M(string value)
                {
                    if (value == null)
                    {
                        throw new System.InvalidOperationException();
                    }

                    Target = value;
                }
            }
            """,
            LanguageVersion.CSharp6);

    /// <summary>Runs the analyzer at the requested language version.</summary>
    /// <param name="source">The markup source.</param>
    /// <param name="languageVersion">The language version to parse with.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, LanguageVersion languageVersion)
    {
        var test = new VerifyFoldGuard.Test { TestCode = source };

        test.SolutionTransforms.Add((solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(languageVersion));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
