// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.LinqUsageAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the invocation shapes <see cref="LinqUsageAnalyzer"/> inspects when the hot-path rule is on.</summary>
public class LinqUsageAnalyzerCoverageTests
{
    /// <summary>The path of the editorconfig file that switches the hot-path rule on.</summary>
    private const string EditorConfigPath = "/.editorconfig";

    /// <summary>The editorconfig that enables the hot-path rule as a warning.</summary>
    private const string Config = "root = true\n[*.cs]\ndotnet_diagnostic.PSH1100.severity = warning\nperformancesharp.avoid_linq_on_hot_path = true\n";

    /// <summary>Verifies an unqualified call to a user method that shares a LINQ operator name is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnqualifiedStaticCallToUserMethodIsCleanAsync()
    {
        const string Source = """
                              using System.Collections.Generic;
                              using static Helpers;

                              public static class Helpers
                              {
                                  public static int Count(List<int> values) => values.Count;
                              }

                              public class C
                              {
                                  public int M(List<int> values) => Count(values);
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Verifies an unqualified generic call to a user method that shares a LINQ operator name is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnqualifiedGenericStaticCallToUserMethodIsCleanAsync()
    {
        const string Source = """
                              using System.Collections;
                              using System.Collections.Generic;
                              using static Helpers;

                              public static class Helpers
                              {
                                  public static IEnumerable<T> OfType<T>(IEnumerable values) => new List<T>();
                              }

                              public class C
                              {
                                  public IEnumerable<int> M(IEnumerable values) => OfType<int>(values);
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Verifies an invocation whose target is neither a name nor a member access is not inspected.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InvocationOfAnInvocationResultIsCleanAsync()
    {
        const string Source = """
                              using System;

                              public class C
                              {
                                  private static Func<int> Make() => () => 1;

                                  public int M(Func<int> callback) => Make()() + ((callback))();
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Verifies a hot-path name that is not bound to the framework operators is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SameNamedUserMethodIsCleanAsync()
    {
        const string Source = """
                              public class Counter
                              {
                                  public int Count() => 1;

                                  public int Sum() => 2;

                                  public int Zip() => 3;

                                  public int ToList() => 4;
                              }

                              public class C
                              {
                                  public int M(Counter counter) => counter.Count() + counter.Sum() + counter.Zip() + counter.ToList();
                              }
                              """;

        await RunAsync(Source);
    }

    /// <summary>Runs the analyzer with the hot-path rule enabled.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        test.TestState.AnalyzerConfigFiles.Add((EditorConfigPath, Config));

        await test.RunAsync(CancellationToken.None);
    }
}
