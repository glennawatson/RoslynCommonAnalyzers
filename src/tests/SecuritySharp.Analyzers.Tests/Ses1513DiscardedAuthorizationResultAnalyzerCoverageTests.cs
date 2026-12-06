// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;
using AnalyzeDiscard = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1513DiscardedAuthorizationResultAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the assignment shapes <see cref="Ses1513DiscardedAuthorizationResultAnalyzer"/> must not treat as a discard.</summary>
public class Ses1513DiscardedAuthorizationResultAnalyzerCoverageTests
{
    /// <summary>Inline stubs for the ASP.NET Core authorization types the rule binds to.</summary>
    private const string AuthorizationStubs = """
        namespace Microsoft.AspNetCore.Authorization
        {
            using System.Collections.Generic;
            using System.Security.Claims;
            using System.Threading.Tasks;

            public class AuthorizationResult
            {
                public bool Succeeded { get; }
            }

            public interface IAuthorizationService
            {
                Task<AuthorizationResult> AuthorizeAsync(ClaimsPrincipal user, object resource, string policyName);
            }
        }

        """;

    /// <summary>Verifies a result stored in a variable or member, a compound assignment and a call on the left of an assignment are not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonDiscardAssignmentsAreNotReportedAsync()
    {
        const string Consumer =
            """
            namespace App
            {
                using Microsoft.AspNetCore.Authorization;
                using System.Security.Claims;
                using System.Threading.Tasks;

                public class Handler
                {
                    private readonly IAuthorizationService _authz;

                    public Handler(IAuthorizationService authz) => _authz = authz;

                    public async Task StoredAsync(ClaimsPrincipal user, object resource)
                    {
                        AuthorizationResult result;
                        result = await _authz.AuthorizeAsync(user, resource, "CanDelete");
                    }

                    public void Compound(ClaimsPrincipal user, object resource)
                    {
                        Task<AuthorizationResult> pending = null;
                        _ += _authz.AuthorizeAsync(user, resource, "CanDelete");
                    }

                    public AuthorizationResult Last { get; private set; }

                    public async Task StoredInMemberAsync(ClaimsPrincipal user, object resource)
                    {
                        this.Last = await _authz.AuthorizeAsync(user, resource, "CanDelete");
                    }

                    public void CallOnTheLeft(ClaimsPrincipal user, object resource)
                    {
                        _authz.AuthorizeAsync(user, resource, "CanDelete") = null;
                    }
                }
            }
            """;
        var test = new AnalyzeDiscard.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = AuthorizationStubs + Consumer, CompilerDiagnostics = CompilerDiagnostics.None, };

        await test.RunAsync(CancellationToken.None);
    }
}
