// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    StyleSharp.Analyzers.Sst2700RouteTemplateBackslashAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the route-template backslash rule (SST2700).</summary>
public class Sst2700RouteTemplateBackslashAnalyzerCoverageTests
{
    /// <summary>The routing attribute stubs, with a derived attribute whose parameters are not named <c>template</c>.</summary>
    private const string RoutingStubs = """

        namespace Microsoft.AspNetCore.Mvc.Routing
        {
            public abstract class HttpMethodAttribute : System.Attribute
            {
                protected HttpMethodAttribute(string value) { }
            }
        }

        namespace Microsoft.AspNetCore.Mvc
        {
            public sealed class RouteAttribute : System.Attribute
            {
                public RouteAttribute(string template) { }
            }

            public sealed class PathAttribute : Routing.HttpMethodAttribute
            {
                public PathAttribute(string path) : base(path) { }
            }

            public sealed class SeparatorAttribute : Routing.HttpMethodAttribute
            {
                public SeparatorAttribute(char template) : base(template.ToString()) { }
            }
        }
        """;

    /// <summary>Verifies a backslash argument bound to a parameter not named <c>template</c> is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BackslashInNonTemplateParameterIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using Microsoft.AspNetCore.Mvc;

            public class Endpoints
            {
                [Path(@"api\products")]
                public void Get() { }
            }
            """ + RoutingStubs);

    /// <summary>Verifies a character literal holding a backslash is not treated as a route template.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CharacterLiteralBackslashIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using Microsoft.AspNetCore.Mvc;

            public class Endpoints
            {
                [Separator('\\')]
                public void Get() { }
            }
            """ + RoutingStubs);

    /// <summary>Verifies a non-routing attribute carrying a backslash string is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonRoutingAttributeIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System;

            public class Endpoints
            {
                [Obsolete(@"use api\products")]
                public void Get() { }
            }
            """ + RoutingStubs);
}
