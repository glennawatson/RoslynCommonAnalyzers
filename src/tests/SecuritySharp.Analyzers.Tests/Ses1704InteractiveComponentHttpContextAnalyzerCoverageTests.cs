// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeComponent = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1704InteractiveComponentHttpContextAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the member scanning of <see cref="Ses1704InteractiveComponentHttpContextAnalyzer"/>.</summary>
public class Ses1704InteractiveComponentHttpContextAnalyzerCoverageTests
{
    /// <summary>The Blazor and ASP.NET Core marker stubs the rule gates on.</summary>
    private const string BlazorStub = """


                                      namespace Microsoft.AspNetCore.Components
                                      {
                                          public abstract class ComponentBase
                                          {
                                          }

                                          public abstract class RenderModeAttribute : System.Attribute
                                          {
                                          }

                                          public sealed class InjectAttribute : System.Attribute
                                          {
                                          }

                                          public class CascadingParameterAttribute : System.Attribute
                                          {
                                          }
                                      }

                                      namespace Microsoft.AspNetCore.Components.Web
                                      {
                                          public sealed class InteractiveServerRenderModeAttribute : Microsoft.AspNetCore.Components.RenderModeAttribute
                                          {
                                          }
                                      }

                                      namespace Microsoft.AspNetCore.Http
                                      {
                                          public interface IHttpContextAccessor
                                          {
                                          }

                                          public class HttpContext
                                          {
                                          }
                                      }
                                      """;

    /// <summary>Verifies an attributed component with no capture candidate member is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ComponentWithoutCandidateMembersIsSilentAsync() =>
        VerifyAsync(
            """
            using Microsoft.AspNetCore.Components;
            using Microsoft.AspNetCore.Components.Web;

            [InteractiveServerRenderMode]
            public class Widget : ComponentBase
            {
                public void Run()
                {
                }
            }
            """ + BlazorStub);

    /// <summary>Verifies the rule is silent when the Blazor marker types are absent.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MissingMarkersAreSilentAsync() =>
        VerifyAsync(
            """
            [System.Obsolete]
            public class Widget
            {
                [System.Obsolete]
                public int Value { get; set; }
            }
            """);

    /// <summary>Verifies only accessor captures are reported among a mix of members.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MixedMembersReportOnlyCapturesAsync() =>
        VerifyAsync(
            """
            using Microsoft.AspNetCore.Components;
            using Microsoft.AspNetCore.Components.Web;
            using Microsoft.AspNetCore.Http;

            [InteractiveServerRenderMode]
            public class Widget : ComponentBase
            {
                [Inject]
                public IHttpContextAccessor {|SES1704:Accessor|} { get; set; }

                [Inject]
                public int Count { get; set; }

                [Inject]
                public IHttpContextAccessor {|SES1704:FirstField|}, {|SES1704:SecondField|};

                public int Plain { get; set; }

                public Widget(int size, IHttpContextAccessor {|SES1704:accessor|})
                {
                }

                public void Run()
                {
                }
            }
            """ + BlazorStub);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The complete source to analyse.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeComponent.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
