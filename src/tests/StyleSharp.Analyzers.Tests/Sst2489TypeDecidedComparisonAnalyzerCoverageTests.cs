// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyDecided = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2489TypeDecidedComparisonAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2489 operand orientation and literal filtering.</summary>
public class Sst2489TypeDecidedComparisonAnalyzerCoverageTests
{
    /// <summary>Checks a bound written on the left is flipped for each relational operator.</summary>
    /// <param name="comparison">The comparison text with the bound on the left.</param>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("0 <= value")]
    [Arguments("255 >= value")]
    [Arguments("0 > value")]
    [Arguments("255 < value")]
    public Task LeftBoundComparisonsAreReportedAsync(string comparison) =>
        VerifyDecided.VerifyAnalyzerAsync($$"""
            class C
            {
                bool M(byte value) => {|SST2489:{{comparison}}|};
            }
            """);

    /// <summary>Checks a non-numeric literal is not treated as a range bound.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CharacterLiteralIsNotABoundAsync() =>
        VerifyDecided.VerifyAnalyzerAsync("""
            class C
            {
                bool M(int value) => value > 'a';
            }
            """);
}
