// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;
using AnalyzeLdap = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1310AnonymousLdapBindAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the created-type confirmation of <see cref="Ses1310AnonymousLdapBindAnalyzer"/>.</summary>
public class Ses1310AnonymousLdapBindAnalyzerCoverageTests
{
    /// <summary>Minimal source-declared stubs for the directory types the rule gates on.</summary>
    private const string DirectoryServicesStubs =
        """

        namespace System.DirectoryServices
        {
            public enum AuthenticationTypes
            {
                None,
                Secure,
                Anonymous,
            }

            public sealed class DirectoryEntry
            {
                public DirectoryEntry() { }
                public DirectoryEntry(string path, string username, string password) { }
                public DirectoryEntry(string path, string username, string password, AuthenticationTypes authenticationType) { }
            }
        }

        namespace Other
        {
            public sealed class Lookalike
            {
                public Lookalike(string path, string username, string password) { }
            }
        }
        """;

    /// <summary>Verifies a target-typed creation of an unrelated type with an empty-credential shape is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetTypedCreationOfAnotherTypeIsNotReportedAsync()
    {
        const string Source =
            """
            public class C
            {
                public void M()
                {
                    Other.Lookalike entry = new("LDAP://ad.example.com", "", "");
                }
            }
            """;
        var test = new AnalyzeLdap.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = Source + DirectoryServicesStubs };

        await test.RunAsync(CancellationToken.None);
    }
}
