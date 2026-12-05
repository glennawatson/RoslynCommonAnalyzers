// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1502LazyEnumerableRouteResultAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the routing-namespace check in <see cref="Psh1502LazyEnumerableRouteResultAnalyzer"/>.</summary>
public class Psh1502LazyEnumerableRouteResultAnalyzerCoverageTests
{
    /// <summary>Verifies a <c>Microsoft.*.Builder</c> namespace that is not the ASP.NET Core one is ignored.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MicrosoftBuilderNamespaceOutsideAspNetCoreIsIgnoredAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System.Collections.Generic;
                       using System.Linq;

                       class C
                       {
                           void M(List<int> items) => Microsoft.Other.Builder.Routes.MapGet("/", () => items.Where(w => w > 0));
                       }

                       namespace Microsoft.Other.Builder
                       {
                           static class Routes
                           {
                               public static void MapGet(string pattern, System.Delegate handler)
                               {
                               }
                           }
                       }

                       namespace Microsoft.AspNetCore.Builder
                       {
                           public sealed class WebApplication
                           {
                           }
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
