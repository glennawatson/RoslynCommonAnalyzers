// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2248UseComparisonPatternAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the comparison kinds of <see cref="Sst2248UseComparisonPatternAnalyzer"/> (SST2248).</summary>
public class Sst2248UseComparisonPatternAnalyzerCoverageTests
{
    /// <summary>Verifies operands that are not comparisons are left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonComparisonOperandsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public bool M(int x, bool flag) => flag && x > 5;

                public bool N(int x, int y) => x + 1 > 5 || y < 1;
            }
            """);
}
