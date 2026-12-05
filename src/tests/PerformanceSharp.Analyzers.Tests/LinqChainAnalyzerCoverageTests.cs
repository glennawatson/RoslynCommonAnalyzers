// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.LinqChainAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the receiver checks in <see cref="LinqChainAnalyzer"/>.</summary>
public class LinqChainAnalyzerCoverageTests
{
    /// <summary>Verifies a filter that follows a projection rather than a sort or another filter is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task WhereAfterProjectionIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System.Collections.Generic;
                       using System.Linq;

                       public class C
                       {
                           public IEnumerable<int> M(List<int> values) => values.Select(x => x + 1).Where(x => x > 0);
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
