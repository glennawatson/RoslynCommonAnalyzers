// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyArrayIdentity = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2803NewArrayIdentityComparisonAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2803 operand type checks.</summary>
public class Sst2803NewArrayIdentityComparisonAnalyzerCoverageTests
{
    /// <summary>Checks a fresh array compared to a null literal or a non-array operand is not reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ComparisonWithNonArrayOperandIsCleanAsync() =>
        VerifyArrayIdentity.VerifyAnalyzerAsync("""
            class C
            {
                bool WithNull() => new int[0] == null;

                bool WithObject(object other) => new int[0] == other;
            }
            """);
}
