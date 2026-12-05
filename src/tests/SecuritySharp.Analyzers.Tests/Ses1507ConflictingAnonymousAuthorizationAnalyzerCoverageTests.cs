// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;
using AnalyzeAuthorization = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1507ConflictingAnonymousAuthorizationAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for attributes that are not in a method's own attribute data in <see cref="Ses1507ConflictingAnonymousAuthorizationAnalyzer"/>.</summary>
public class Ses1507ConflictingAnonymousAuthorizationAnalyzerCoverageTests
{
    /// <summary>The inline stub of the ASP.NET Core authorization markers, matched by metadata name.</summary>
    private const string AuthorizationStub =
        """

        namespace Microsoft.AspNetCore.Authorization
        {
            public class AuthorizeAttribute : System.Attribute
            {
            }

            public sealed class AllowAnonymousAttribute : System.Attribute
            {
            }
        }
        """;

    /// <summary>Verifies a return-targeted [Authorize] next to [AllowAnonymous] is reported through the syntax-bound attribute.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ReturnTargetedAuthorizeIsReportedAsync()
    {
        const string Source =
            """
            using Microsoft.AspNetCore.Authorization;

            public class HomeController
            {
                [AllowAnonymous]
                [return: {|SES1507:Authorize|}]
                public int Index() => 0;
            }
            """;
        var test = new AnalyzeAuthorization.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = Source + AuthorizationStub };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a return-targeted [AllowAnonymous] next to [Authorize] is reported on the [Authorize] attribute.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ReturnTargetedAllowAnonymousIsReportedAsync()
    {
        const string Source =
            """
            using Microsoft.AspNetCore.Authorization;

            public class HomeController
            {
                [{|SES1507:Authorize|}]
                [return: AllowAnonymous]
                public int Index() => 0;
            }
            """;
        var test = new AnalyzeAuthorization.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = Source + AuthorizationStub };

        await test.RunAsync(CancellationToken.None);
    }
}
