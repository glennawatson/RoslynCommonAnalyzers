// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Fuzzes the SES1107 and SES1108 transport analyzers with generated programs.</summary>
/// <remarks>
/// The SQL connection look-alike types stand in for SqlClient, which the fuzz compilation does not reference.
/// </remarks>
public class TransportRulesSes1107ToSes1108FuzzTests
{
    /// <summary>The analyzers under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For(
        [
            typeof(Ses1107WeakenedSqlTransportSecurityAnalyzer),
            typeof(Ses1108AlwaysTrueServerCertificateValidationAnalyzer),
        ],
        []);

    /// <summary>Class members aimed at SES1107 and SES1108.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public sealed class SqlConnection#
        {
            public SqlConnection#(string connectionString)
            {
                ConnectionString = connectionString;
            }

            public string ConnectionString { get; set; }
        }

        public sealed class SqlConnectionStringBuilder#
        {
            public bool Encrypt { get; set; }

            public bool TrustServerCertificate { get; set; }

            public string ConnectionString { get; set; } = string.Empty;
        }

        public SqlConnection# Weak#() => new SqlConnection#("Server=db;Encrypt=false;TrustServerCertificate=true");

        public SqlConnection# WeakSpaced#() => new SqlConnection#("Server=db; encrypt = No ; trustservercertificate = YES");

        public SqlConnection# Optional#() => new SqlConnection#("Server=db;Encrypt=optional");

        public SqlConnection# Strong#() => new SqlConnection#("Server=db;Encrypt=true;TrustServerCertificate=false");

        public SqlConnection# Dynamic#(string connectionString) => new SqlConnection#(connectionString);

        public SqlConnection# Interpolated#(string server) => new SqlConnection#($"Server={server};Encrypt=false");

        public void AssignWeak#(SqlConnection# connection) => connection.ConnectionString = "Server=db;Encrypt=false";

        public void AssignBuilder#(SqlConnectionStringBuilder# builder)
        {
            builder.TrustServerCertificate = true;
            builder.Encrypt = false;
            builder.ConnectionString = "Server=db;TrustServerCertificate=yes";
        }

        public SqlConnectionStringBuilder# BuilderInitializer#() => new SqlConnectionStringBuilder# { Encrypt = false, TrustServerCertificate = true };

        public SqlConnectionStringBuilder# StrongBuilder#() => new SqlConnectionStringBuilder# { Encrypt = true, TrustServerCertificate = false };
        """,
        """
        public System.Net.Http.HttpClientHandler AcceptAll#() => new()
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true,
        };

        public System.Net.Http.HttpClientHandler AcceptAllParenthesized#() => new()
        {
            ServerCertificateCustomValidationCallback = (_, _, _, _) => (true),
        };

        public System.Net.Http.HttpClientHandler AcceptAllBlock#() => new()
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
            {
                return true;
            },
        };

        public System.Net.Http.HttpClientHandler AcceptAllDelegate#() => new()
        {
            ServerCertificateCustomValidationCallback = delegate { return true; },
        };

        public System.Net.Http.HttpClientHandler CheckErrors#() => new()
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => errors == System.Net.Security.SslPolicyErrors.None,
        };

        public System.Net.Http.HttpClientHandler Conditional#(bool lenient) => new()
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
            {
                if (lenient)
                {
                    return true;
                }

                return false;
            },
        };

        public System.Net.Http.HttpClientHandler DangerousValidator#() => new()
        {
            ServerCertificateCustomValidationCallback = System.Net.Http.HttpClientHandler.DangerousAcceptAnyServerCertificateValidator,
        };
        """,
        """
        private static bool AcceptEverything#(
            System.Net.Http.HttpRequestMessage message,
            System.Security.Cryptography.X509Certificates.X509Certificate2? certificate,
            System.Security.Cryptography.X509Certificates.X509Chain? chain,
            System.Net.Security.SslPolicyErrors errors) => true;

        private static bool RejectInvalid#(
            System.Net.Http.HttpRequestMessage message,
            System.Security.Cryptography.X509Certificates.X509Certificate2? certificate,
            System.Security.Cryptography.X509Certificates.X509Chain? chain,
            System.Net.Security.SslPolicyErrors errors) => errors == System.Net.Security.SslPolicyErrors.None;

        public System.Net.Http.HttpClientHandler MethodGroup#() => new() { ServerCertificateCustomValidationCallback = AcceptEverything# };

        public System.Net.Http.HttpClientHandler CheckedMethodGroup#() => new() { ServerCertificateCustomValidationCallback = RejectInvalid# };

        public void AssignLater#(System.Net.Http.HttpClientHandler handler)
        {
            handler.ServerCertificateCustomValidationCallback = (_, _, _, _) => true;
            handler.ServerCertificateCustomValidationCallback = null;
        }

        public System.Net.Http.HttpClientHandler LocalFunction#()
        {
            bool AcceptLocal(
                System.Net.Http.HttpRequestMessage message,
                System.Security.Cryptography.X509Certificates.X509Certificate2? certificate,
                System.Security.Cryptography.X509Certificates.X509Chain? chain,
                System.Net.Security.SslPolicyErrors errors) => true;

            return new() { ServerCertificateCustomValidationCallback = AcceptLocal };
        }
        """,
    ];

    /// <summary>Statements aimed at SES1107 and SES1108.</summary>
    private static readonly string[] Statements =
    [
        "using var handler# = new System.Net.Http.HttpClientHandler();\nhandler#.ServerCertificateCustomValidationCallback = (_, _, _, _) => true;",
        "using var checkedHandler# = new System.Net.Http.HttpClientHandler { ServerCertificateCustomValidationCallback = (_, _, _, errors) => errors == 0 };",
        "var connection# = \"Server=db;Encrypt=false;TrustServerCertificate=true\" + s;",
        "var strong# = \"Server=db;Encrypt=true\";",
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
