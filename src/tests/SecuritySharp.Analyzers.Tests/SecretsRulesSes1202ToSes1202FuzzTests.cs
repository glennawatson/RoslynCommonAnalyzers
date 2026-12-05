// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Fuzzes the SES1202 hard-coded credential argument analyzer with generated programs.</summary>
public class SecretsRulesSes1202ToSes1202FuzzTests
{
    /// <summary>The analyzers under test.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.For([typeof(Ses1202HardcodedCredentialArgumentAnalyzer)], []);

    /// <summary>Class members aimed at SES1202.</summary>
    private static readonly string[] ClassMembers =
    [
        """
        public System.Net.NetworkCredential Credential#() => new System.Net.NetworkCredential("svc-account", "literal-password-value");

        public System.Net.NetworkCredential PlaceholderCredential#() => new System.Net.NetworkCredential("svc-account", "changeme");

        public System.Net.NetworkCredential EmptyCredential#() => new System.Net.NetworkCredential("svc-account", "");

        public System.Net.NetworkCredential RepeatedCredential#() => new System.Net.NetworkCredential("svc-account", "xxxxxxxx");

        public System.Net.NetworkCredential AngleCredential#() => new System.Net.NetworkCredential("svc-account", "<your-password>");

        public System.Net.NetworkCredential EnvironmentCredential#() =>
            new System.Net.NetworkCredential("svc-account", Environment.GetEnvironmentVariable("SERVICE_PASSWORD") ?? string.Empty);
        """,
        """
        private const string Password# = "hunter2-literal";

        public System.Net.NetworkCredential ConstantCredential#() => new System.Net.NetworkCredential("svc-account", Password#);

        public System.Net.NetworkCredential NamedCredential#() => new System.Net.NetworkCredential(password: "named-literal-secret", userName: "svc");

        public System.Net.NetworkCredential DomainCredential#() => new System.Net.NetworkCredential("svc", "domain-literal-secret", "corp");
        """,
        """
        private static void Connect#(string server, string apiKey, string secret = "")
        {
        }

        private static void Authenticate#(string connectionString, string accessToken, string sas_token)
        {
        }

        private static void Plain#(string key, string name)
        {
        }

        public void CallConnect#()
        {
            Connect#("server", "abc123def456", "plain-secret-text");
            Connect#("server", apiKey: "named-api-key-value");
            Connect#("server", "<your-key>", secret: "example");
            Connect#("server", string.Empty);
        }

        public void CallAuthenticate#() =>
            Authenticate#("Server=db;User=app", "token-literal-value", "sas_token_literal");

        public void CallPlain#() => Plain#("not-a-credential", "name");
        """,
        """
        public sealed class Client#
        {
            public Client#(string clientSecret, string client_secret2)
            {
            }

            public Client#(string privateKey)
            {
            }

            public void Configure(string accessKey, string accountKey, string pwd, string passwd)
            {
            }
        }

        public Client# BuildClient#() => new Client#("literal-client-secret", "second-literal-secret");

        public Client# BuildKeyClient#() => new Client#(privateKey: "literal-private-key-text");

        public void ConfigureClient#(Client# client) => client.Configure("access-literal", "account-literal", "pwd-literal", "passwd-literal");
        """,
        """
        public sealed class AzureKeyCredential#
        {
            public AzureKeyCredential#(string key)
            {
            }
        }

        public AzureKeyCredential# Azure#() => new AzureKeyCredential#("not-checked-lookalike");
        """,
    ];

    /// <summary>Statements aimed at SES1202.</summary>
    private static readonly string[] Statements =
    [
        "var credential# = new System.Net.NetworkCredential(\"user\", \"literal-secret-text\");",
        "var fromInput# = new System.Net.NetworkCredential(\"user\", s);",
        "var placeholder# = new System.Net.NetworkCredential(\"user\", \"example\");",
        "const string stored# = \"stored-literal-secret\";\nvar viaConst# = new System.Net.NetworkCredential(\"user\", stored#);",
    ];

    /// <summary>Verifies no generated program crashes these analyzers or is broken by their code fixes.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.ProgramWith(ClassMembers, Statements), Set, cancellationToken);
}
