// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1420TrivialAutoPropertyAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the language-version gate of <see cref="Sst1420TrivialAutoPropertyAnalyzer"/> (SST1420).</summary>
public class Sst1420TrivialAutoPropertyAnalyzerCoverageTests
{
    /// <summary>Verifies a property is left alone when the language version predates auto-properties.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task PropertyOnCSharp2IsCleanAsync()
    {
        var test = new Verify.Test
        {
            TestCode = """
                public class C
                {
                    private int _value;

                    public int Value
                    {
                        get { return _value; }
                        set { _value = value; }
                    }
                }
                """,
        };

        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.CSharp2));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
