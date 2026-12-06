// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;

using VerifyAlmostExtension = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1709AlmostExtensionMethodAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1709 delegate-typed first parameter.</summary>
public class Sst1709AlmostExtensionMethodAnalyzerCoverageTests
{
    /// <summary>Checks a helper whose first parameter is a delegate is not offered as an extension.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task DelegateFirstParameterIsCleanAsync()
    {
        var test = new VerifyAlmostExtension.Test
        {
            TestCode = """
                using System;

                public static class CallbackExtensions
                {
                    public static void Run(Action callback) => callback();

                    public static void Parameterless()
                    {
                    }
                }
                """,
        };

        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.Preview));
        });

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Checks pre-C# 14 compilations skip the rule before analyzing candidate methods.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task PreCSharp14LanguageVersionIsCleanAsync()
    {
        var test = new VerifyAlmostExtension.Test
        {
            TestCode = """
                public static class SampleExtensions
                {
                    public static int Size(string text) => text.Length;
                }
                """,
        };
        test.SolutionTransforms.Add(static (solution, projectId) =>
            solution.WithProjectParseOptions(projectId, new CSharpParseOptions(LanguageVersion.CSharp13)));
        await test.RunAsync(CancellationToken.None);
    }
}
