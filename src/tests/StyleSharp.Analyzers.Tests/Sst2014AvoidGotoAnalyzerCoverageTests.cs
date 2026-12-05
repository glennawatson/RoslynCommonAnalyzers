// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using VerifyGoto = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2014AvoidGotoAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for unbound labels and top-level jumps in <see cref="Sst2014AvoidGotoAnalyzer"/>.</summary>
public class Sst2014AvoidGotoAnalyzerCoverageTests
{
    /// <summary>Verifies a jump to a label that does not exist inside a loop is still reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task JumpToMissingLabelInLoopIsReportedAsync() => RunAsync(
            """
            public class C
            {
                public void M(int[] values)
                {
                    foreach (var value in values)
                    {
                        {|SST2014:goto {|CS0159:Missing|};|}
                    }
                }
            }
            """,
            OutputKind.DynamicallyLinkedLibrary);

    /// <summary>Verifies a jump in a top-level statement has no enclosing loop and is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TopLevelJumpIsReportedAsync() => RunAsync(
            """
            {|SST2014:goto Done;|}

            Done:
            System.Console.WriteLine();
            """,
            OutputKind.ConsoleApplication);

    /// <summary>Runs the analyzer at the preview language version, where a labelled break exists.</summary>
    /// <param name="source">The markup source.</param>
    /// <param name="outputKind">The kind of assembly to compile.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, OutputKind outputKind)
    {
        var test = new VerifyGoto.Test { TestCode = source };
        test.TestState.OutputKind = outputKind;

        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.Preview));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
