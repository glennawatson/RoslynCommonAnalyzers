// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynCommon.Analyzers.Tests;

using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<PerformanceSharp.Analyzers.Psh1319PassMemberCancellationTokenAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Tests opt-in forwarding of cancellation tokens exposed by instance members.</summary>
public class Psh1319PassMemberCancellationTokenAnalyzerUnitTest
{
    /// <summary>The analyzer configuration at the root of the test sources.</summary>
    private const string ConfigPath = "/.editorconfig";

    /// <summary>The configuration consumers use to enable the rule.</summary>
    private const string OptIn = """
        [*.cs]
        dotnet_diagnostic.PSH1319.severity = warning
        """;

    /// <summary>Verifies the rule is silent when the compilation does not enable it.</summary>
    /// <param name="cancellationToken">The test cancellation token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisabledByDefaultAsync(CancellationToken cancellationToken)
    {
        const string Source = """
            using System.Threading;
            using System.Threading.Tasks;

            class Worker
            {
                private CancellationToken Token => default;
                public Task Run() => Task.Delay(50);
            }
            """;
        var tree = CSharpSyntaxTree.ParseText(Source, cancellationToken: cancellationToken);
        var compilation = CSharpCompilation.Create(
            "MemberToken",
            [tree],
            RuntimeMetadataReferences.Platform,
            new(OutputKind.DynamicallyLinkedLibrary));
        var diagnostics = await compilation.WithAnalyzers([new Psh1319PassMemberCancellationTokenAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(cancellationToken);

        await Assert.That(diagnostics).IsEmpty();
    }

    /// <summary>Verifies a context member's token is suggested when the rule is enabled.</summary>
    /// <param name="cancellationToken">The test cancellation token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContextMemberTokenIsReportedAsync(CancellationToken cancellationToken)
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                using System.Threading;
                using System.Threading.Tasks;

                struct RegistrationContext
                {
                    public CancellationToken CancellationToken { get; }
                }

                class Document
                {
                    public Task GetTextAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
                }

                class Benchmark
                {
                    private RegistrationContext _registrationContext;
                    public Task ReadAsync(Document document) => {|#0:document.GetTextAsync()|};
                }
                """,
        };
        test.TestState.AnalyzerConfigFiles.Add((ConfigPath, OptIn));
        test.ExpectedDiagnostics.Add(Verify.Diagnostic().WithLocation(0).WithArguments("this._registrationContext.CancellationToken", "GetTextAsync"));

        await test.RunAsync(cancellationToken);
    }

    /// <summary>Verifies omitted tokens in an overload or a skipped optional slot are found.</summary>
    /// <param name="call">The invocation to analyze.</param>
    /// <param name="cancellationToken">The test cancellation token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("{|PSH1319:Task.Delay(50)|}")]
    [Arguments("{|PSH1319:SendAsync(force: true)|}")]
    [Arguments("Task.Delay(50, CancellationToken.None)")]
    [Arguments("SendAsync(force: true, token: default)")]
    [Arguments("SendAsync(token: _token)")]
    [Arguments("Task.FromResult(1)")]
    public async Task CallOnlyReportsWhenTokenIsOmittedAsync(string call, CancellationToken cancellationToken)
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = $$"""
                using System.Threading;
                using System.Threading.Tasks;

                class Worker
                {
                    private readonly CancellationToken _token;
                    public Worker(CancellationToken token) => _token = token;
                    public Task RunAsync() => {{call}};
                    private static Task SendAsync(CancellationToken token = default, bool force = false) => Task.CompletedTask;
                }
                """,
        };
        test.TestState.AnalyzerConfigFiles.Add((ConfigPath, OptIn));
        await test.RunAsync(cancellationToken);
    }

    /// <summary>Verifies the rule does not guess a token or recommend one outside its scope.</summary>
    /// <param name="declaration">The token sources available on the type.</param>
    /// <param name="method">The method containing the cancellable call.</param>
    /// <param name="cancellationToken">The test cancellation token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("private CancellationToken Token => default;", "public static Task Run() => Task.Delay(50);")]
    [Arguments("private CancellationToken Token => default;", "public Func<Task> Run() => static () => Task.Delay(50);")]
    [Arguments("private CancellationToken Token => default;", "public Task Run(CancellationToken token) => Task.Delay(50);")]
    [Arguments("private CancellationToken First => default; private CancellationToken Second => default;", "public Task Run() => Task.Delay(50);")]
    [Arguments("private Hidden _holder = new();", "public Task Run() => Task.Delay(50);")]
    [Arguments("private CancellationTokenSource? _source;", "public Task Run() => Task.Delay(50);")]
    public async Task UnavailableOrAmbiguousMemberTokensAreCleanAsync(string declaration, string method, CancellationToken cancellationToken)
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = $$"""
                #nullable enable
                using System;
                using System.Threading;
                using System.Threading.Tasks;

                class Worker
                {
                    {{declaration}}
                    {{method}}
                }

                class Hidden
                {
                    private CancellationToken Token => default;
                }
                """,
        };
        test.TestState.AnalyzerConfigFiles.Add((ConfigPath, OptIn));
        await test.RunAsync(cancellationToken);
    }

    /// <summary>Verifies nested functions can use a capturable class instance but not a struct instance.</summary>
    /// <param name="cancellationToken">The test cancellation token.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NestedFunctionRequiresCapturableInstanceAsync(CancellationToken cancellationToken)
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                using System;
                using System.Threading;
                using System.Threading.Tasks;

                class ClassWorker
                {
                    private CancellationToken Token => default;
                    public Func<Task> Run() => () => {|PSH1319:Task.Delay(50)|};
                }

                struct StructWorker
                {
                    private CancellationToken Token => default;
                    public Func<Task> Run() => () => Task.Delay(50);
                }
                """,
        };
        test.TestState.AnalyzerConfigFiles.Add((ConfigPath, OptIn));
        await test.RunAsync(cancellationToken);
    }
}
