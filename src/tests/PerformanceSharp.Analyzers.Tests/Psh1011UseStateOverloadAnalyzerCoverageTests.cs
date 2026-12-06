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

    /// <summary>Verifies which sibling callback shapes count as a state overload of the original callback.</summary>
    /// <param name="siblingCallback">The callback type the sibling overload takes.</param>
    /// <param name="reported">Whether the sibling is a state overload, so the call is reported.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("Action<int, object?, object?>", false)]
    [Arguments("Action<string, object?>", false)]
    [Arguments("Action<object?, int>", true)]
    [Arguments("Action<int>", true)]
    [Arguments("Action<string>", false)]
    public async Task SiblingCallbackShapeDecidesStateOverloadAsync(string siblingCallback, bool reported)
    {
        var call = reported ? "{|PSH1011:value => Console.WriteLine(label)|}" : "value => Console.WriteLine(label)";
        var source = $$"""
            #nullable enable
            using System;

            public static class Registry
            {
                public static void Run(Action<int> callback) { }

                public static void Run({{siblingCallback}} callback, object? state) { }
            }

            public static class C
            {
                public static void M(string label)
                    => Registry.Run({{call}});
            }
            """;
        await RunAsync(source);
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
