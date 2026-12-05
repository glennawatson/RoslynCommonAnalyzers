// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using VerifyIndexer = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    StyleSharp.Analyzers.Sst1710PreferExtensionIndexerAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the index-parameter shape checks of the prefer-extension-indexer rule (SST1710).</summary>
public class Sst1710PreferExtensionIndexerAnalyzerCoverageTests
{
    /// <summary>Verifies a by-reference index parameter is not treated as an indexer shape.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RefIndexParameterIsCleanAsync() =>
        RunAsync(
            """
            public static class Ext
            {
                public static int ElementAt(this int[] source, ref int index) => source[index];
            }
            """);

    /// <summary>Verifies a params index parameter is not treated as an indexer shape.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ParamsIndexParameterIsCleanAsync() =>
        RunAsync(
            """
            public static class Ext
            {
                public static int ElementAt(this int[] source, params int[] index) => source[index[0]];
            }
            """);

    /// <summary>Verifies an <c>Index</c> typed parameter is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task IndexTypedParameterReportedAsync() =>
        RunAsync(
            """
            public static class Ext
            {
                public static int {|SST1710:ElementAt|}(this int[] source, System.Index index) => source[index];
            }
            """);

    /// <summary>Verifies a <c>Range</c> typed parameter is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RangeTypedParameterReportedAsync() =>
        RunAsync(
            """
            public static class Ext
            {
                public static int[] {|SST1710:Get|}(this int[] source, System.Range range) => source[range];
            }
            """);

    /// <summary>Verifies an index parameter of an unrelated type is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnrelatedParameterTypeIsCleanAsync() =>
        RunAsync(
            """
            public static class Ext
            {
                public static int ElementAt(this int[] source, long index) => source[(int)index];
            }
            """);

    /// <summary>Runs the analyzer verifier at the preview language version.</summary>
    /// <param name="source">The source code, including diagnostic markup, to analyze.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyIndexer.Test { TestCode = source };

        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.Preview));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
