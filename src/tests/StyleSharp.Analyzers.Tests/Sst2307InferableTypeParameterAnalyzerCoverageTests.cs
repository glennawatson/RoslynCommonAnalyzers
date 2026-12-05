// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;

using VerifyInferable = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2307InferableTypeParameterAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2307 pointer and function pointer parameter types.</summary>
public class Sst2307InferableTypeParameterAnalyzerCoverageTests
{
    /// <summary>Checks a type parameter that appears behind a pointer is inferable.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PointerParameterInfersTypeParameterAsync() =>
        RunAsync("""
            public unsafe class C
            {
                public void M<T>(T* pointer) where T : unmanaged
                {
                }
            }
            """);

    /// <summary>Checks a function pointer parameter does not pin the type parameter.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FunctionPointerParameterDoesNotInferTypeParameterAsync() =>
        RunAsync("""
            public unsafe class C
            {
                public void M<{|SST2307:T|}>(delegate*<int, void> callback)
                {
                }
            }
            """);

    /// <summary>Runs the verifier with unsafe code enabled.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyInferable.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, };
        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var options = (CSharpCompilationOptions)solution.GetProject(projectId)!.CompilationOptions!;
            return solution.WithProjectCompilationOptions(projectId, options.WithAllowUnsafe(true));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
