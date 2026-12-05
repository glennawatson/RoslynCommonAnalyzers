// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1506SynchronousBodyIoAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the reader-construction shapes in <see cref="Psh1506SynchronousBodyIoAnalyzer"/>.</summary>
public class Psh1506SynchronousBodyIoAnalyzerCoverageTests
{
    /// <summary>The HTTP request type whose body the rule watches.</summary>
    private const string HttpStubSource = """
        namespace Microsoft.AspNetCore.Http
        {
            public class HttpRequest
            {
                public System.IO.Stream Body { get; } = new System.IO.MemoryStream();
            }
        }
        """;

    /// <summary>Verifies readers built over something other than the body are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ReadersOverOtherSourcesAreCleanAsync()
    {
        const string Source = """
                              using System.IO;

                              public class C
                              {
                                  public string FromStream() => new StreamReader(new MemoryStream()).ReadToEnd();

                                  public string FromPath() => new StreamReader("data.txt").ReadToEnd();

                                  public string NotAReader() => new StringReader("text").ReadToEnd();
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Verifies a reader built directly over the request body is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ReaderOverRequestBodyIsReportedAsync()
    {
        const string Source = """
                              using System.IO;
                              using Microsoft.AspNetCore.Http;

                              public class C
                              {
                                  public string M(HttpRequest request) => {|PSH1506:new StreamReader(request.Body).ReadToEnd()|};
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Runs the analyzer over the source with the HTTP stubs added.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        test.TestState.Sources.Add(HttpStubSource);

        await test.RunAsync(CancellationToken.None);
    }
}
