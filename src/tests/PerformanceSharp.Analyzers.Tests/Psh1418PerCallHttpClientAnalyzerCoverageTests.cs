// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1418PerCallHttpClientAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the entry-point and suggestion handling in <see cref="Psh1418PerCallHttpClientAnalyzer"/>.</summary>
public class Psh1418PerCallHttpClientAnalyzerCoverageTests
{
    /// <summary>Verifies a client built in the entry point is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ClientInEntryPointIsCleanAsync()
    {
        const string Source = """
                              using System.Net.Http;

                              public static class Program
                              {
                                  public static void Main()
                                  {
                                      using var client = new HttpClient();
                                      System.Console.WriteLine(client);
                                  }
                              }
                              """;

        await RunAsync(Source, null, OutputKind.ConsoleApplication);
    }

    /// <summary>Verifies a client built in a method other than the entry point is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ClientOutsideEntryPointIsReportedAsync()
    {
        const string Source = """
                              using System.Net.Http;

                              public static class Program
                              {
                                  public static void Main()
                                  {
                                      Other();
                                  }

                                  private static void Other()
                                  {
                                      using var client = {|PSH1418:new HttpClient()|};
                                      System.Console.WriteLine(client);
                                  }
                              }
                              """;

        await RunAsync(Source, null, OutputKind.ConsoleApplication);
    }

    /// <summary>Verifies a client is still reported when the client factory type is available to suggest.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ClientIsReportedWhenFactoryTypeExistsAsync()
    {
        const string Source = """
                              using System.Net.Http;

                              public class C
                              {
                                  public void M()
                                  {
                                      using var client = {|PSH1418:new HttpClient()|};
                                      System.Console.WriteLine(client);
                                  }
                              }
                              """;
        const string FactoryStub = """
                                   namespace System.Net.Http
                                   {
                                       public interface IHttpClientFactory
                                       {
                                       }
                                   }
                                   """;

        await RunAsync(Source, FactoryStub, OutputKind.DynamicallyLinkedLibrary);
    }

    /// <summary>Verifies a target-typed construction in a using declaration is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetTypedClientInUsingDeclarationIsReportedAsync()
    {
        const string Source = """
                              using System.Net.Http;

                              public class C
                              {
                                  public void M()
                                  {
                                      using HttpClient client = {|PSH1418:new()|};
                                      System.Console.WriteLine(client);
                                  }
                              }
                              """;

        await RunAsync(Source, null, OutputKind.DynamicallyLinkedLibrary);
    }

    /// <summary>Verifies a target-typed construction with no target type to spell, while the code is being written, is left alone.</summary>
    /// <param name="statement">The incomplete statement.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("using (new()) { }")]
    [Arguments("new().Dispose();")]
    public async Task TargetTypedConstructionWithoutTargetIsCleanAsync(string statement)
    {
        var source = $$"""
                       public class C
                       {
                           public void M()
                           {
                               {{statement}}
                           }
                       }
                       """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs the analyzer over a console application, with an optional extra source file.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <param name="extraSource">An extra source file, or null.</param>
    /// <param name="outputKind">The kind of assembly to compile.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, string? extraSource, OutputKind outputKind)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        test.TestState.OutputKind = outputKind;
        if (extraSource is not null)
        {
            test.TestState.Sources.Add(extraSource);
        }

        await test.RunAsync(CancellationToken.None);
    }
}
