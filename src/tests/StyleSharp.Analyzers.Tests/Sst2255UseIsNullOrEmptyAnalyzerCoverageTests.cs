// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2255UseIsNullOrEmptyAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the operand ordering of <see cref="Sst2255UseIsNullOrEmptyAnalyzer"/> (SST2255).</summary>
public class Sst2255UseIsNullOrEmptyAnalyzerCoverageTests
{
    /// <summary>Verifies a zero written on the left of the Length comparison is still reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ZeroOnTheLeftOfLengthComparisonIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public bool M(string s) => {|SST2255:s == null || 0 == s.Length|};
            }
            """);

    /// <summary>Verifies a method-group operand with a null natural type is left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TypelessMethodGroupOperandIsCleanAsync() =>
        new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                public class C
                {
                    public void M()
                    {
                        _ = M == null || M == "";
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
