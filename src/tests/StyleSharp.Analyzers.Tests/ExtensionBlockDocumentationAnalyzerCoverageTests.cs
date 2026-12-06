// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;

using VerifyExtensionDoc = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.ExtensionBlockDocumentationAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the extension block documentation reference checks.</summary>
public class ExtensionBlockDocumentationAnalyzerCoverageTests
{
    /// <summary>Checks a type parameter element on a non-generic block is reported as a stray reference.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TypeParameterElementOnNonGenericBlockIsReportedAsync() =>
        RunAsync("""
            public static class SampleExtensions
            {
                /// <summary>Adds helpers.</summary>
                /// <typeparam name="{|SST1657:T|}">Not real.</typeparam>
                /// <param name="text">The text.</param>
                extension(string text)
                {
                    public bool IsEmpty => text.Length == 0;
                }
            }
            """);

    /// <summary>Checks a type parameter element without a name attribute is skipped.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TypeParameterElementWithoutNameIsIgnoredAsync() =>
        RunAsync("""
            public static class SampleExtensions
            {
                /// <summary>Adds helpers.</summary>
                /// <typeparam>No name.</typeparam>
                /// <param name="text">The text.</param>
                extension(string text)
                {
                    public bool IsEmpty => text.Length == 0;
                }
            }
            """);

    /// <summary>Checks an incomplete parameterless extension block under error recovery does not crash parameter checks.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task IncompleteExtensionBlockWithoutParameterListIsHandledAsync()
    {
        var test = new VerifyExtensionDoc.Test
        {
            CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None,
            TestCode = """
                public static class SampleExtensions
                {
                    /// <summary>Adds helpers.</summary>
                    /// <param name="{|SST1657:missing|}">Not declared.</param>
                    extension
                    {
                        public static void M() { }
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

    /// <summary>Runs the verifier with a language version that supports extension blocks.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyExtensionDoc.Test { TestCode = source };

        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.Preview));
        });

        await test.RunAsync(CancellationToken.None);
    }
}
