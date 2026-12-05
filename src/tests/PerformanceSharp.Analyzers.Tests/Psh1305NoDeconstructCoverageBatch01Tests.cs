// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    PerformanceSharp.Analyzers.Psh1305NoConcurrentSnapshotEnumerationAnalyzer,
    PerformanceSharp.Analyzers.Psh1305NoConcurrentSnapshotEnumerationCodeFixProvider>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the PSH1305 fix on a framework whose key/value pair has no Deconstruct method.</summary>
public class Psh1305NoDeconstructCoverageBatch01Tests
{
    /// <summary>Verifies the diagnostic is reported but no fix is offered when KeyValuePair has no Deconstruct.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task KeysEnumerationOnNetStandard20HasNoFixAsync()
    {
        const string Source = """
            using System.Collections.Concurrent;

            public class C
            {
                public int M(ConcurrentDictionary<string, int> map)
                {
                    var total = 0;
                    foreach (var key in {|PSH1305:map.Keys|})
                    {
                        total += key.Length;
                    }

                    return total;
                }
            }
            """;

        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.NetStandard20, TestCode = Source, FixedCode = Source, };
        await test.RunAsync(CancellationToken.None);
    }
}
