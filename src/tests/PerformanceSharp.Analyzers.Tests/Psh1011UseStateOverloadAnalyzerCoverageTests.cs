// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;

using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1011UseStateOverloadAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1011UseStateOverloadAnalyzer"/> capture and binding checks.</summary>
public class Psh1011UseStateOverloadAnalyzerCoverageTests
{
    /// <summary>Verifies a lambda that captures nothing from its scope stays clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LambdaWithoutCapturesIsCleanAsync()
    {
        const string Source = """
            using System;
            using System.Threading.Tasks;

            public class C
            {
                public void M(Task task)
                    => task.ContinueWith(t => Console.WriteLine("done"));
            }
            """;
        await RunAsync(Source);
    }

    /// <summary>Verifies a lambda whose only capture is a local of its own body stays clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LambdaCapturingOnlyItsOwnLocalIsCleanAsync()
    {
        const string Source = """
            using System;
            using System.Threading.Tasks;

            public class C
            {
                public void M(Task task)
                    => task.ContinueWith(t =>
                    {
                        var local = 1;
                        Action print = () => Console.WriteLine(local);
                        print();
                    });
            }
            """;
        await RunAsync(Source);
    }

    /// <summary>Verifies a call that does not bind to a method stays clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnboundCallIsCleanAsync()
    {
        const string Source = """
            using System;
            using System.Threading.Tasks;

            public class C
            {
                public void M(Task task, string label)
                    => task.{|CS1061:Missing|}(() => Console.WriteLine(label));
            }
            """;
        await RunAsync(Source);
    }

    /// <summary>Runs the analyzer over a source against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
