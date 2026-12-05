// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using VerifyLifecycle = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2711AsyncVoidLifecycleOverrideAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for SST2711, which reports an <c>async void</c> override of a synchronous component lifecycle method.</summary>
public class Sst2711AsyncVoidLifecycleOverrideAnalyzerCoverageTests
{
    /// <summary>An in-source stub of the component base type.</summary>
    private const string ComponentsStub = """
                                          namespace Microsoft.AspNetCore.Components
                                          {
                                              public abstract class ComponentBase
                                              {
                                                  protected virtual void OnInitialized() { }
                                              }
                                          }
                                          """;

    /// <summary>Verifies an override whose chain never reaches the component base type is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OverrideOfUnrelatedBaseIsSilentAsync()
    {
        const string Source = """
                              using System.Threading.Tasks;

                              public class Plain
                              {
                                  protected virtual void OnInitialized() { }
                              }

                              public class Counter : Plain
                              {
                                  protected override async void OnInitialized() => await Task.Delay(1);
                              }
                              """;
        await VerifyAsync(Source);
    }

    /// <summary>Verifies an override reached through an intermediate component is still reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OverrideThroughIntermediateComponentIsReportedAsync()
    {
        const string Source = """
                              using System.Threading.Tasks;
                              using Microsoft.AspNetCore.Components;

                              public class Middle : ComponentBase
                              {
                                  protected override void OnInitialized() { }
                              }

                              public class Counter : Middle
                              {
                                  protected override async void {|SST2711:OnInitialized|}() => await Task.Delay(1);
                              }
                              """;
        await VerifyAsync(Source);
    }

    /// <summary>Runs the analyzer against the source plus the component marker stub.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new VerifyLifecycle.Test { TestCode = source };
        test.TestState.Sources.Add(("ComponentsStub.cs", ComponentsStub));
        await test.RunAsync(CancellationToken.None);
    }
}
