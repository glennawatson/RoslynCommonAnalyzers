// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using VerifyOrPattern = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1144PreferOrPatternAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the language-version gate of <see cref="Sst1144PreferOrPatternAnalyzer"/>.</summary>
public class Sst1144PreferOrPatternAnalyzerCoverageTests
{
    /// <summary>Verifies stacked case labels are left alone before C# 9 has an <c>or</c> pattern.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StackedLabelsAreCleanBeforeCSharp9Async()
    {
        var test = new VerifyOrPattern.Test
        {
            TestCode = """
                       public class C
                       {
                           public int M(int value)
                           {
                               switch (value)
                               {
                                   case 1:
                                   case 2:
                                       return 1;
                                   default:
                                       return 0;
                               }
                           }
                       }
                       """,
        };

        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.CSharp8));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
