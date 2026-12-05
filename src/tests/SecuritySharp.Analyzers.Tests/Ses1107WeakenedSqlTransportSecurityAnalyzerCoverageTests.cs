// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;
using AnalyzeSqlTransport = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1107WeakenedSqlTransportSecurityAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for creations without an argument list in <see cref="Ses1107WeakenedSqlTransportSecurityAnalyzer"/>.</summary>
public class Ses1107WeakenedSqlTransportSecurityAnalyzerCoverageTests
{
    /// <summary>Minimal source-declared stubs for the SQL client types the rule gates on.</summary>
    private const string SqlClientStubs =
        """
        namespace Microsoft.Data.SqlClient
        {
            public sealed class SqlConnectionEncryptOption
            {
                public static SqlConnectionEncryptOption Optional { get; } = new SqlConnectionEncryptOption();
            }

            public sealed class SqlConnection
            {
                public SqlConnection() { }
                public SqlConnection(string connectionString) { }
                public string ConnectionString { get; set; }
            }
        }

        """;

    /// <summary>Verifies a creation written without parentheses has no constructor arguments to inspect.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CreationWithoutArgumentListIsNotReportedAsync()
    {
        const string Source =
            """
            class C
            {
                void M()
                {
                    var connection = new Microsoft.Data.SqlClient.SqlConnection { ConnectionString = "Server=a" };
                    Microsoft.Data.SqlClient.SqlConnection other = new() { ConnectionString = "Server=a" };
                }
            }
            """;
        var test = new AnalyzeSqlTransport.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = SqlClientStubs + Source };

        await test.RunAsync(CancellationToken.None);
    }
}
