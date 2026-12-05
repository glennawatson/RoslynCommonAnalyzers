// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyConstantNull = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2494ConstantNullCoalesceAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2494 constant-shape filtering.</summary>
public class Sst2494ConstantNullCoalesceAnalyzerCoverageTests
{
    /// <summary>Checks a call on the left can never be a constant and is skipped.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InvocationLeftOperandIsCleanAsync() =>
        VerifyConstantNull.VerifyAnalyzerAsync("""
            class C
            {
                string M() => Get() ?? "fallback";

                static string Get() => "value";
            }
            """);

    /// <summary>Checks a parenthesized constant null on the left is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ParenthesizedNullLeftOperandIsReportedAsync() =>
        VerifyConstantNull.VerifyAnalyzerAsync("""
            class C
            {
                string M() => {|SST2494:(null) ?? "fallback"|};
            }
            """);

    /// <summary>Checks a cast constant null on the left is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CastNullLeftOperandIsReportedAsync() =>
        VerifyConstantNull.VerifyAnalyzerAsync("""
            class C
            {
                string M() => {|SST2494:(string)null ?? "fallback"|};
            }
            """);
}
