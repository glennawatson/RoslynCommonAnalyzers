// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeEncoding = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1604PromptTemplateContentEncodingDisabledAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the assignment target filter of <see cref="Ses1604PromptTemplateContentEncodingDisabledAnalyzer"/>.</summary>
public class Ses1604PromptTemplateContentEncodingDisabledAnalyzerCoverageTests
{
    /// <summary>The Semantic Kernel type stubs the rule gates on.</summary>
    private const string SemanticKernelStub = """


                                              namespace Microsoft.SemanticKernel
                                              {
                                                  public class PromptTemplateConfig
                                                  {
                                                      public bool AllowDangerouslySetContent { get; set; }
                                                  }

                                                  public class InputVariable
                                                  {
                                                      public bool AllowDangerouslySetContent { get; set; }
                                                  }

                                                  public class KernelPromptTemplateFactory
                                                  {
                                                      public bool AllowDangerouslySetContent { get; set; }
                                                  }
                                              }

                                              namespace Microsoft.SemanticKernel.PromptTemplates.Handlebars
                                              {
                                                  public class HandlebarsPromptTemplateFactory
                                                  {
                                                      public bool AllowDangerouslySetContent { get; set; }
                                                  }
                                              }
                                              """;

    /// <summary>Verifies an element assignment of true is not mistaken for the content flag.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ElementAssignmentIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public void M(bool[] flags) => flags[0] = true;
            }
            """);

    /// <summary>Runs an analyzer-only verification with the Semantic Kernel stubs appended.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeEncoding.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source + SemanticKernelStub };

        await test.RunAsync(CancellationToken.None);
    }
}
