// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyAsyncVoid = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.Sst1905AsyncVoidAnalyzer,
    StyleSharp.Analyzers.Sst1905AsyncVoidCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the local function and lambda paths of <see cref="Sst1905AsyncVoidCodeFixProvider"/>.</summary>
public class Sst1905AsyncVoidCodeFixProviderCoverageTests
{
    /// <summary>Verifies an async void local function is changed to return a task.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LocalFunctionIsFixedAsync() =>
        VerifyAsyncVoid.VerifyCodeFixAsync(
            """
            using System.Threading.Tasks;

            public class C
            {
                public void M()
                {
                    {|SST1905:async|} void Local()
                    {
                        await Task.Yield();
                    }

                    Local();
                }
            }
            """,
            """
            using System.Threading.Tasks;

            public class C
            {
                public void M()
                {
                    async Task Local()
                    {
                        await Task.Yield();
                    }

                    Local();
                }
            }
            """);

    /// <summary>Verifies an async void lambda is reported but offered no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LambdaIsReportedWithoutAFixAsync()
    {
        const string Source = """
                              using System;
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public Action M() => {|SST1905:async|} () => { await Task.Yield(); };
                              }
                              """;
        var test = new VerifyAsyncVoid.Test { TestCode = Source, FixedCode = Source };

        await test.RunAsync(CancellationToken.None);
    }
}
