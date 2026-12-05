// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using VerifyInjected = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2712SetterlessInjectedPropertyAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for SST2712, which reports an injected or cascading property that has no setter.</summary>
public class Sst2712SetterlessInjectedPropertyAnalyzerCoverageTests
{
    /// <summary>A stub that declares only the injection attribute, so the cascading marker does not resolve.</summary>
    private const string InjectOnlyStub = """
                                          namespace Microsoft.AspNetCore.Components
                                          {
                                              [System.AttributeUsage(System.AttributeTargets.Property)]
                                              public sealed class InjectAttribute : System.Attribute { }
                                          }
                                          """;

    /// <summary>Verifies a look-alike cascading attribute is ignored when the real one does not resolve.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LookAlikeCascadingAttributeWithoutRealTypeIsSilentAsync()
    {
        const string Source = """
                              namespace Look
                              {
                                  [System.AttributeUsage(System.AttributeTargets.Property)]
                                  public sealed class CascadingParameterAttribute : System.Attribute { }

                                  public class Widget
                                  {
                                      [CascadingParameter]
                                      public string Theme { get; }
                                  }
                              }
                              """;
        await VerifyAsync(Source);
    }

    /// <summary>Verifies a get-only property carrying the resolved injection attribute is reported when only that marker resolves.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InjectMarkerReportedWhenCascadingMarkerMissingAsync()
    {
        const string Source = """
                              using Microsoft.AspNetCore.Components;

                              public class Widget
                              {
                                  [Inject]
                                  public string {|SST2712:Service|} { get; }
                              }
                              """;
        await VerifyAsync(Source);
    }

    /// <summary>Verifies a look-alike injection attribute is ignored and the scan continues past it.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LookAlikeInjectAttributeIsSilentAsync()
    {
        const string Source = """
                              namespace Look
                              {
                                  [System.AttributeUsage(System.AttributeTargets.Property)]
                                  public sealed class InjectAttribute : System.Attribute { }

                                  public class Widget
                                  {
                                      [Inject]
                                      public string Service { get; }
                                  }
                              }
                              """;
        await VerifyAsync(Source);
    }

    /// <summary>Runs the analyzer against the source plus the inject-only marker stub.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new VerifyInjected.Test { TestCode = source };
        test.TestState.Sources.Add(("ComponentsStub.cs", InjectOnlyStub));
        await test.RunAsync(CancellationToken.None);
    }
}
