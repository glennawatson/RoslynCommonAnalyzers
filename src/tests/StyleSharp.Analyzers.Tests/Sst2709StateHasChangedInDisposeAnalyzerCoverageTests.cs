// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;

using VerifyDispose = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2709StateHasChangedInDisposeAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for SST2709, which reports <c>StateHasChanged</c> called from a component's disposal method.</summary>
public class Sst2709StateHasChangedInDisposeAnalyzerCoverageTests
{
    /// <summary>An in-source stub of the component base type.</summary>
    private const string ComponentsStub = """
                                          #nullable disable
                                          namespace Microsoft.AspNetCore.Components
                                          {
                                              using System;
                                              using System.Threading.Tasks;

                                              public abstract class ComponentBase
                                              {
                                                  protected void StateHasChanged() { }
                                              }
                                          }
                                          """;

    /// <summary>Verifies a same-named method the component declares itself is not the framework render request.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task HidingStateHasChangedMethodIsSilentAsync()
    {
        const string Source = """
                              using System;
                              using Microsoft.AspNetCore.Components;

                              public class Counter : ComponentBase, IDisposable
                              {
                                  public void Dispose()
                                  {
                                      StateHasChanged();
                                  }

                                  private new void StateHasChanged() { }
                              }
                              """;
        await VerifyAsync(Source, CompilerDiagnostics.Errors);
    }

    /// <summary>Verifies a render requested from a constructor is not treated as a disposal call.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StateHasChangedInConstructorIsSilentAsync()
    {
        const string Source = """
                              using Microsoft.AspNetCore.Components;

                              public class Counter : ComponentBase
                              {
                                  public Counter()
                                  {
                                      StateHasChanged();
                                  }
                              }
                              """;
        await VerifyAsync(Source, CompilerDiagnostics.Errors);
    }

    /// <summary>Verifies a call in a top-level statement, outside any type, is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StateHasChangedInTopLevelStatementIsSilentAsync()
    {
        const string Source = """
                              StateHasChanged();
                              """;
        await VerifyAsync(Source, CompilerDiagnostics.None);
    }

    /// <summary>Runs the analyzer against the source plus the component marker stub.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <param name="compilerDiagnostics">The compiler diagnostics to check.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source, CompilerDiagnostics compilerDiagnostics)
    {
        var test = new VerifyDispose.Test { TestCode = source, ReferenceAssemblies = ReferenceAssemblies.Net.Net80, CompilerDiagnostics = compilerDiagnostics, };
        test.TestState.Sources.Add(("ComponentBaseStub.cs", ComponentsStub));
        await test.RunAsync(CancellationToken.None);
    }
}
