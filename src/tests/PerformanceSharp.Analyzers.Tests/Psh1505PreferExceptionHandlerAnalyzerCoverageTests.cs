// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1505PreferExceptionHandlerAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the partial-marker handling in <see cref="Psh1505PreferExceptionHandlerAnalyzer"/>.</summary>
public class Psh1505PreferExceptionHandlerAnalyzerCoverageTests
{
    /// <summary>The exception-handler interface that gates the rule.</summary>
    private const string HandlerSource = """
        namespace Microsoft.AspNetCore.Diagnostics
        {
            public interface IExceptionHandler
            {
            }
        }
        """;

    /// <summary>Only the synchronous MVC exception filter interface.</summary>
    private const string SyncFilterSource = """
        namespace Microsoft.AspNetCore.Mvc.Filters
        {
            public interface IExceptionFilter
            {
            }
        }
        """;

    /// <summary>Verifies a project with the handler type but no MVC filter interfaces is never reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task HandlerWithoutFilterInterfacesIsCleanAsync()
    {
        const string Source = """
                              public interface IExceptionFilter
                              {
                              }

                              public class Filter : IExceptionFilter
                              {
                              }
                              """;

        await RunAsync(Source, HandlerSource);
    }

    /// <summary>Verifies the synchronous filter is reported while a same-named lookalike of the async filter is not.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OnlyTheResolvedFilterInterfaceIsReportedAsync()
    {
        const string Source = """
                              using Microsoft.AspNetCore.Mvc.Filters;

                              namespace Mine
                              {
                                  public interface IAsyncExceptionFilter
                                  {
                                  }

                                  public class Lookalike : IAsyncExceptionFilter
                                  {
                                  }
                              }

                              public class {|PSH1505:Filter|} : IExceptionFilter
                              {
                              }
                              """;

        await RunAsync(Source, HandlerSource, SyncFilterSource);
    }

    /// <summary>Runs the analyzer over the source with the given stub files added.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <param name="stubs">The stub files to add to the compilation.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, params string[] stubs)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        for (var i = 0; i < stubs.Length; i++)
        {
            test.TestState.Sources.Add(stubs[i]);
        }

        await test.RunAsync(CancellationToken.None);
    }
}
