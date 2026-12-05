// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1603RenderLoopParameterAllocationAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the allocation classification in <see cref="Psh1603RenderLoopParameterAllocationAnalyzer"/>.</summary>
public class Psh1603RenderLoopParameterAllocationAnalyzerCoverageTests
{
    /// <summary>Minimal Blazor stubs so the marker types resolve without the framework reference.</summary>
    private const string Stubs = """

        namespace Microsoft.AspNetCore.Components.Rendering
        {
            public sealed class RenderTreeBuilder
            {
                public void AddComponentParameter(int sequence, string name, object value) { }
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

    /// <summary>Verifies a delegate allocation is left to the delegate rule and is not reported here.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DelegateAllocationIsCleanAsync()
    {
        const string Source = """
                              using Microsoft.AspNetCore.Components.Rendering;

                              class C
                              {
                                  private static void Handler()
                                  {
                                  }

                                  void BuildRenderTree(RenderTreeBuilder builder)
                                  {
                                      for (var i = 0; i < 2; i++)
                                      {
                                          builder.AddComponentParameter(0, "Callback", new System.Action(Handler));
                                      }
                                  }
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Verifies an array creation in a render loop is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ArrayAllocationIsReportedAsync()
    {
        const string Source = """
                              using Microsoft.AspNetCore.Components.Rendering;

                              class C
                              {
                                  void BuildRenderTree(RenderTreeBuilder builder)
                                  {
                                      for (var i = 0; i < 2; i++)
                                      {
                                          builder.AddComponentParameter(0, "Data", {|PSH1603:new[] { 1, 2 }|});
                                      }
                                  }
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Verifies a materializing call that is not on the query type is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MaterializerNotOnTheQueryTypeIsCleanAsync()
    {
        const string Source = """
                              using Microsoft.AspNetCore.Components.Rendering;

                              class Bag
                              {
                                  public int[] ToArray() => new int[1];
                              }

                              class C
                              {
                                  void BuildRenderTree(RenderTreeBuilder builder)
                                  {
                                      var bag = new Bag();
                                      for (var i = 0; i < 2; i++)
                                      {
                                          builder.AddComponentParameter(0, "Data", bag.ToArray());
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
