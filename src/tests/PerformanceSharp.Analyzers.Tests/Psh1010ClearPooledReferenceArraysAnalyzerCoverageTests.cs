// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;

using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1010ClearPooledReferenceArraysAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1010ClearPooledReferenceArraysAnalyzer"/> clear flag values.</summary>
public class Psh1010ClearPooledReferenceArraysAnalyzerCoverageTests
{
    /// <summary>Verifies a Return call that already clears the array, or computes the flag, stays clean.</summary>
    /// <param name="flag">The clear flag expression.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("true")]
    [Arguments("clear")]
    public async Task NonFalseClearFlagIsCleanAsync(string flag)
    {
        var source = $$"""
            using System.Buffers;

            public class C
            {
                public void M(string[] values, bool clear)
                {
                    ArrayPool<string>.Shared.Return(values, {{flag}});
                }
            }
            """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
