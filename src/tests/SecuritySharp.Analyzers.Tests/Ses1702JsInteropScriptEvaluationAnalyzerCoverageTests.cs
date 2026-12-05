// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Testing;
using AnalyzeInterop = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1702JsInteropScriptEvaluationAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the unresolved-call path of <see cref="Ses1702JsInteropScriptEvaluationAnalyzer"/>.</summary>
public class Ses1702JsInteropScriptEvaluationAnalyzerCoverageTests
{
    /// <summary>Inline stubs of the JS interop surface the rule gates on.</summary>
    private const string InteropStub =
        """

        namespace Microsoft.JSInterop
        {
            public interface IJSRuntime
            {
                System.Threading.Tasks.ValueTask<TValue> InvokeAsync<TValue>(string identifier, object[] args);
            }

            public interface IJSObjectReference : System.IAsyncDisposable
            {
                System.Threading.Tasks.ValueTask<TValue> InvokeAsync<TValue>(string identifier, object[] args);
            }
        }
        """;

    /// <summary>Verifies an interop-named call that binds to no method is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnresolvedInvokeCallIsNotReportedAsync()
    {
        const string Source =
            """
            using Microsoft.JSInterop;

            public class C
            {
                public void M(IJSRuntime js, object[] args) => js.InvokeAsync("eval", args);
            }
            """;
        var test = new AnalyzeInterop.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = Source + InteropStub, CompilerDiagnostics = CompilerDiagnostics.None, };

        await test.RunAsync(CancellationToken.None);
    }
}
