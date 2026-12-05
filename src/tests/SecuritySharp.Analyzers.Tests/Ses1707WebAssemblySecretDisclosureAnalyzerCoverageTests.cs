// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeDisclosure = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1707WebAssemblySecretDisclosureAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the marker gating of <see cref="Ses1707WebAssemblySecretDisclosureAnalyzer"/>.</summary>
public class Ses1707WebAssemblySecretDisclosureAnalyzerCoverageTests
{
    /// <summary>A WebAssembly render mode type without the base render-mode attribute.</summary>
    private const string RenderModeOnlyStub = """

                                              namespace Microsoft.AspNetCore.Components.Web
                                              {
                                                  public sealed class InteractiveWebAssemblyRenderMode
                                                  {
                                                  }
                                              }
                                              """;

    /// <summary>An AWS access-key-shaped test value built from plain fixture text.</summary>
    private static readonly string SyntheticAwsId = $"AKIA{Convert.ToHexString("WasmTest"u8)}";

    /// <summary>Verifies a secret is left alone when there is no host builder and no base render-mode attribute.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NoHostAndNoRenderModeAttributeIsSilentAsync() =>
        VerifyAsync(
            $$"""
              public class Counter
              {
                  private const string Key = "{{SyntheticAwsId}}";
              }
              """ + RenderModeOnlyStub);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The complete source to analyse.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeDisclosure.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
