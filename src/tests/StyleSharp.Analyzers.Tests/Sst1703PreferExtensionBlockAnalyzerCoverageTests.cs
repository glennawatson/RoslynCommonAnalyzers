// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;

using VerifyPreferBlock = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1703PreferExtensionBlockAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1703 language version gate.</summary>
public class Sst1703PreferExtensionBlockAnalyzerCoverageTests
{
    /// <summary>Checks a classic extension method is not reported when the language cannot write extension blocks.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OlderLanguageVersionIsCleanAsync() =>
        RunAsync(
            """
            public static class StringExtensions
            {
                public static bool IsBlank(this string value) => value.Length == 0;
            }
            """);

    /// <summary>Runs the verifier with C# 13.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyPreferBlock.Test { TestCode = source };

        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.CSharp13));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
