// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2294KeepForCounterInHeaderAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Checks that the placement of the test and step, not their values or spelling, controls SST2294.</summary>
public class Sst2294KeepForCounterInHeaderFuzzTests
{
    /// <summary>Checks matching and split headers over generated bounds, steps and operand order.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public Task OnlySplitLoopHeadersAreReportedAsync(CancellationToken cancellationToken)
    {
        var programs = from bound in Gen.Int[2, 128]
                       from step in Gen.Int[1, 8]
                       from reversed in Gen.Bool
                       select Program(bound, step, reversed);

        return programs.SampleAsync(
            source => new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source }.RunAsync(cancellationToken),
            iter: AnalyzerFuzzHarness.Iterations,
            threads: 1);
    }

    /// <summary>Builds matching and split loop headers using the same counter and bound.</summary>
    /// <param name="bound">The counter's upper bound.</param>
    /// <param name="step">The counter's positive step size.</param>
    /// <param name="reversed">Whether the bound comes before the counter.</param>
    /// <returns>The program with expected diagnostic markup only on split headers.</returns>
    private static string Program(int bound, int step, bool reversed)
    {
        var stop = reversed ? $"{bound} <= index" : $"index >= {bound}";
        var keepGoing = reversed ? $"{bound} > index" : $"index < {bound}";
        return $$"""
            class C
            {
                int Count()
                {
                    var total = 0;
                    for (var index = 0; {{keepGoing}}; index += {{step}})
                    {
                        total += index;
                    }

                    for (var index = 0;; index += {{step}})
                    {
                        {|SST2294:if|} ({{stop}}) break;
                        total += index;
                    }

                    for (var index = 0; {{keepGoing}}; {|SST2294:total|}++)
                    {
                        index += {{step}};
                    }

                    return total;
                }
            }
            """;
    }
}
