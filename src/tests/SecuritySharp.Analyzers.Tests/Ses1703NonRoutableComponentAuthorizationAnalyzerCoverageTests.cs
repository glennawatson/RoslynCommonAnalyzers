// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeComponent = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1703NonRoutableComponentAuthorizationAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the marker gating of <see cref="Ses1703NonRoutableComponentAuthorizationAnalyzer"/>.</summary>
public class Ses1703NonRoutableComponentAuthorizationAnalyzerCoverageTests
{
    /// <summary>The authorize attribute stub.</summary>
    private const string AuthorizeStub = """

                                         namespace Microsoft.AspNetCore.Authorization
                                         {
                                             public class AuthorizeAttribute : System.Attribute
                                             {
                                             }
                                         }
                                         """;

    /// <summary>The component base stub.</summary>
    private const string ComponentBaseStub = """

                                             namespace Microsoft.AspNetCore.Components
                                             {
                                                 public abstract class ComponentBase
                                                 {
                                                 }
                                             }
                                             """;

    /// <summary>The layout component stub, which derives from the component base.</summary>
    private const string LayoutStub = """

                                      namespace Microsoft.AspNetCore.Components
                                      {
                                          public class LayoutComponentBase : ComponentBase
                                          {
                                          }
                                      }
                                      """;

    /// <summary>The route attribute stub.</summary>
    private const string RouteStub = """

                                     namespace Microsoft.AspNetCore.Components
                                     {
                                         public sealed class RouteAttribute : System.Attribute
                                         {
                                             public RouteAttribute(string template)
                                             {
                                             }
                                         }
                                     }
                                     """;

    /// <summary>The component under test, which would be reported when every marker exists.</summary>
    private const string Component = """
                                      using Microsoft.AspNetCore.Authorization;
                                      using Microsoft.AspNetCore.Components;

                                      [Authorize]
                                      public class Widget : ComponentBase
                                      {
                                      }
                                      """;

    /// <summary>Verifies the rule is silent when the layout marker is missing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MissingLayoutMarkerIsSilentAsync() =>
        VerifyAsync(Component + AuthorizeStub + ComponentBaseStub + RouteStub);

    /// <summary>Verifies the rule is silent when the route marker is missing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MissingRouteMarkerIsSilentAsync() =>
        VerifyAsync(Component + AuthorizeStub + ComponentBaseStub + LayoutStub);

    /// <summary>Verifies the rule is silent when the authorize marker is missing from the compilation.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MissingAuthorizeMarkerIsSilentAsync() =>
        VerifyAsync(
            """
            using Microsoft.AspNetCore.Components;

            [System.Obsolete]
            public class Widget : ComponentBase
            {
            }
            """ + ComponentBaseStub + LayoutStub + RouteStub);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The complete source to analyse.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeComponent.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
