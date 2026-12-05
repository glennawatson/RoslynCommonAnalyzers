// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1304UsePeriodicTimerAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the loop shapes <see cref="Psh1304UsePeriodicTimerAnalyzer"/> accepts and rejects.</summary>
public class Psh1304UsePeriodicTimerAnalyzerCoverageTests
{
    /// <summary>Verifies an unbounded do-while and an embedded-statement while that are paced by a delay are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnboundedDoWhileAndEmbeddedWhileAreReportedAsync() => RunAsync(
            """
            using System;
            using System.Threading.Tasks;

            public class C
            {
                public async Task DoWhile()
                {
                    do
                    {
                        {|PSH1304:await Task.Delay(TimeSpan.FromSeconds(1))|};
                    }
                    while (true);
                }

                public async Task EmbeddedWhile()
                {
                    while (true)
                        {|PSH1304:await Task.Delay(TimeSpan.FromSeconds(1))|};
                }
            }
            """);

    /// <summary>Verifies bounded loops, and delays that do not directly pace a loop, are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BoundedLoopsAndConditionalDelaysAreCleanAsync() => RunAsync(
            """
            using System;
            using System.Threading.Tasks;

            public class C
            {
                public async Task BoundedDoWhile(int limit)
                {
                    var count = 0;
                    do
                    {
                        count++;
                        await Task.Delay(TimeSpan.FromSeconds(1));
                    }
                    while (count < limit);
                }

                public async Task CompoundCondition(int limit, bool enabled)
                {
                    var count = 0;
                    while (enabled && count < limit)
                    {
                        count++;
                        await Task.Delay(TimeSpan.FromSeconds(1));
                    }
                }

                public async Task ConditionalDelay(bool flag)
                {
                    while (true)
                    {
                        if (flag)
                        {
                            await Task.Delay(TimeSpan.FromSeconds(1));
                        }
                    }
                }

                public async Task DelayResultUsed()
                {
                    while (true)
                    {
                        var delay = Task.Delay(TimeSpan.FromSeconds(1));
                        await delay;
                    }
                }

                public async Task AwaitNotADelay()
                {
                    while (true)
                    {
                        await Task.Yield();
                    }
                }
            }
            """);

    /// <summary>Runs the analyzer against the .NET 9 reference assemblies, where <c>PeriodicTimer</c> exists.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
