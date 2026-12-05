// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1600RenderLoopDelegateAllocationAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the capture check in <see cref="Psh1600RenderLoopDelegateAllocationAnalyzer"/>.</summary>
public class Psh1600RenderLoopDelegateAllocationAnalyzerCoverageTests
{
    /// <summary>Minimal Blazor stubs so the marker types resolve without the framework reference.</summary>
    private const string Stubs = """

        namespace Microsoft.AspNetCore.Components.Rendering
        {
            public sealed class RenderTreeBuilder
            {
                public void AddAttribute(int sequence, string name, System.Action value) { }
            }
        }

        namespace Microsoft.AspNetCore.Components
        {
            using Microsoft.AspNetCore.Components.Rendering;

            public abstract class ComponentBase
            {
                protected virtual void BuildRenderTree(RenderTreeBuilder builder) { }
            }
        }
        """;

    /// <summary>Verifies a lambda that only reads a local declared outside the loop is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LambdaCapturingOnlyAnOuterLocalIsCleanAsync()
    {
        const string Source = """
                              using Microsoft.AspNetCore.Components;
                              using Microsoft.AspNetCore.Components.Rendering;

                              public sealed class Rows : ComponentBase
                              {
                                  private void Select(int value) { }

                                  protected override void BuildRenderTree(RenderTreeBuilder builder)
                                  {
                                      var outer = 3;
                                      for (var i = 0; i < 2; i++)
                                      {
                                          builder.AddAttribute(1, "onclick", () => Select(outer));
                                      }
                                  }
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Verifies a block-bodied lambda that captures the loop variable is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task BlockBodiedLambdaCapturingLoopVariableIsReportedAsync()
    {
        const string Source = """
                              using Microsoft.AspNetCore.Components;
                              using Microsoft.AspNetCore.Components.Rendering;

                              public sealed class Rows : ComponentBase
                              {
                                  private void Select(int value) { }

                                  protected override void BuildRenderTree(RenderTreeBuilder builder)
                                  {
                                      for (var i = 0; i < 2; i++)
                                      {
                                          builder.AddAttribute(1, "onclick", {|PSH1600:() => { Select(i); }|});
                                      }
                                  }
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Runs the analyzer over the source with the Blazor stubs appended.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = $"{source}\n{Stubs}" };

        await test.RunAsync(CancellationToken.None);
    }
}
