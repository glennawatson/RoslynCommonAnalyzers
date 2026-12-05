// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;

using VerifyApiAction = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    StyleSharp.Analyzers.Sst2704ApiActionMissingHttpVerbAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for SST2704 (an API controller action should declare an HTTP verb).</summary>
public class Sst2704ApiActionMissingHttpVerbAnalyzerCoverageTests
{
    /// <summary>MVC stubs that omit the verb-provider interface and the non-action attribute.</summary>
    private const string MinimalMvcStubs = """

        namespace Microsoft.AspNetCore.Mvc.Routing
        {
            public abstract class HttpMethodAttribute : System.Attribute
            {
                protected HttpMethodAttribute(System.Collections.Generic.IEnumerable<string> httpMethods) { }
            }
        }

        namespace Microsoft.AspNetCore.Mvc
        {
            public sealed class ApiControllerAttribute : System.Attribute { }

            public abstract class ControllerBase { }
        }
        """;

    /// <summary>Verifies an unrelated attribute does not count as a verb when the provider interface is absent.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnrelatedAttributeWithoutProviderInterfaceStillReportedAsync() =>
        VerifyAsync(
            """
            using Microsoft.AspNetCore.Mvc;

            [ApiController]
            public class WidgetController : ControllerBase
            {
                [System.Obsolete]
                public object {|SST2704:List|}() => new object();
            }
            """);

    /// <summary>Runs an analyzer-only verification against the .NET 9 reference assemblies with the minimal MVC stubs appended.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new VerifyApiAction.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = source + MinimalMvcStubs };

        await test.RunAsync(CancellationToken.None);
    }
}
