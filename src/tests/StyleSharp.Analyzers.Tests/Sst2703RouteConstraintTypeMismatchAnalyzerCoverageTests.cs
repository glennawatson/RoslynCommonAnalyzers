// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

using VerifyRoute = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2703RouteConstraintTypeMismatchAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the route constraint type mismatch rule (SST2703), covering name and template edge shapes.</summary>
public class Sst2703RouteConstraintTypeMismatchAnalyzerCoverageTests
{
    /// <summary>In-source stubs of the route and parameter marker attributes.</summary>
    private const string ComponentsStub = """
                                          namespace Microsoft.AspNetCore.Components
                                          {
                                              [System.AttributeUsage(System.AttributeTargets.Class, AllowMultiple = true)]
                                              public sealed class RouteAttribute : System.Attribute
                                              {
                                                  public RouteAttribute(string template) { }
                                              }

                                              [System.AttributeUsage(System.AttributeTargets.Property)]
                                              public sealed class ParameterAttribute : System.Attribute
                                              {
                                              }
                                          }
                                          """;

    /// <summary>Verifies a segment with no parameter name before the colon is ignored.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SegmentWithoutNameIsSilentAsync()
    {
        const string Source = """
                              #nullable disable
                              using Microsoft.AspNetCore.Components;

                              [Route("/user/{:int}")]
                              public class UserPage
                              {
                                  [Parameter] public string Id { get; set; }
                              }
                              """;
        await VerifyAsync(Source);
    }

    /// <summary>Verifies an optional marker before the colon is dropped from the parameter name.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OptionalMarkerBeforeColonIsDroppedFromNameAsync()
    {
        const string Source = """
                              #nullable disable
                              using Microsoft.AspNetCore.Components;

                              [Route("/user/{id?:int}")]
                              public class UserPage
                              {
                                  [Parameter] public string {|SST2703:Id|} { get; set; }
                              }
                              """;
        await VerifyAsync(Source);
    }

    /// <summary>Verifies a default value before the colon is dropped from the parameter name.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DefaultValueBeforeColonIsDroppedFromNameAsync()
    {
        const string Source = """
                              #nullable disable
                              using Microsoft.AspNetCore.Components;

                              [Route("/user/{id=5:int}")]
                              public class UserPage
                              {
                                  [Parameter] public string {|SST2703:Id|} { get; set; }
                              }
                              """;
        await VerifyAsync(Source);
    }

    /// <summary>Verifies a route attribute with an empty template is ignored.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task EmptyTemplateIsSilentAsync()
    {
        const string Source = """
                              #nullable disable
                              using Microsoft.AspNetCore.Components;

                              [Route("")]
                              public class UserPage
                              {
                                  [Parameter] public string Id { get; set; }
                              }
                              """;
        await VerifyAsync(Source);
    }

    /// <summary>Verifies missing optional constraint types (such as <c>DateOnly</c> on netstandard2.0) are skipped cleanly.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MissingMetadataConstraintTypeIsSkippedAsync()
    {
        const string CorlibStub = """
            namespace System
            {
                public class Object { }
                public class String { }
                public class Attribute { }
                public struct Boolean { }
                public enum AttributeTargets { Class = 4, Property = 128 }
                public sealed class AttributeUsageAttribute : Attribute
                {
                    public AttributeUsageAttribute(AttributeTargets validOn) { }
                    public bool AllowMultiple { get; set; }
                }
            }
            """;
        const string PageSource = """
            [Microsoft.AspNetCore.Components.Route("/d/{id:guid}")]
            public class P
            {
                [Microsoft.AspNetCore.Components.Parameter]
                public string Id { get; set; }
            }
            """;
        var compilation = CSharpCompilation.Create(
            nameof(MissingMetadataConstraintTypeIsSkippedAsync),
            [CSharpSyntaxTree.ParseText(CorlibStub), CSharpSyntaxTree.ParseText(ComponentsStub), CSharpSyntaxTree.ParseText(PageSource)]);
        var diagnostics = await compilation
            .WithAnalyzers([new Sst2703RouteConstraintTypeMismatchAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(CancellationToken.None);
        await Assert.That(diagnostics).IsEmpty();
    }

    /// <summary>Runs the analyzer against the source plus the route and parameter marker stubs.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new VerifyRoute.Test { ReferenceAssemblies = ReferenceAssemblies.NetStandard.NetStandard20, TestCode = source, };
        test.TestState.Sources.Add(("ComponentsStub.cs", ComponentsStub));
        await test.RunAsync(CancellationToken.None);
    }
}
