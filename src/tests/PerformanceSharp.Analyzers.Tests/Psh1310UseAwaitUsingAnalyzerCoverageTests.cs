// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1310UseAwaitUsingAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the resource shapes <see cref="Psh1310UseAwaitUsingAnalyzer"/> inspects.</summary>
public class Psh1310UseAwaitUsingAnalyzerCoverageTests
{
    /// <summary>The resource types shared by the tests.</summary>
    private const string ResourceTypes = """
        using System;
        using System.Threading.Tasks;

        public sealed class Both : IDisposable, IAsyncDisposable
        {
            public void Dispose()
            {
            }

            public ValueTask DisposeAsync() => default;
        }

        public sealed class SyncOnly : IDisposable
        {
            public void Dispose()
            {
            }
        }
        """;

    /// <summary>Verifies a using statement over an expression that is async-disposable is reported on the keyword.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UsingStatementOverAsyncDisposableExpressionIsReportedAsync()
    {
        const string Source = """
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public async Task M(Both resource)
                                  {
                                      {|PSH1310:using|} (resource)
                                      {
                                          await Task.Yield();
                                      }
                                  }
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Verifies a using statement over an expression that is only synchronously disposable is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UsingStatementOverSyncOnlyExpressionIsCleanAsync()
    {
        const string Source = """
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public async Task M(SyncOnly resource)
                                  {
                                      using (resource)
                                      {
                                          await Task.Yield();
                                      }
                                  }
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Verifies resource declarations that have no initializer are not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ResourceDeclarationsWithoutInitializerAreCleanAsync()
    {
        const string Source = """
                              using System;
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public async Task Statement()
                                  {
                                      using (Both {|CS0210:first|})
                                      {
                                          await Task.Yield();
                                      }
                                  }

                                  public async Task Declaration()
                                  {
                                      using Both {|CS0210:second|};
                                      await Task.Yield();
                                  }
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Verifies a using statement with no resource, or a resource with no type, is left alone while the code is being written.</summary>
    /// <param name="resource">The text between the using statement's parentheses.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("")]
    [Arguments("System")]
    public async Task UsingStatementWithoutTypedResourceIsCleanAsync(string resource)
    {
        var source = $$"""
                       using System.Threading.Tasks;

                       public class C
                       {
                           public async Task M()
                           {
                               using ({{resource}})
                               {
                               }

                               await Task.Yield();
                           }
                       }
                       """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs the analyzer against the .NET 9 reference assemblies with the resource types added.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        test.TestState.Sources.Add(ResourceTypes);

        await test.RunAsync(CancellationToken.None);
    }
}
