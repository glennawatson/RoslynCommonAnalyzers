// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyReadable = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1131UseReadableConditionsAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the constant-operand shapes of <see cref="Sst1131UseReadableConditionsAnalyzer"/>.</summary>
public class Sst1131UseReadableConditionsAnalyzerCoverageTests
{
    /// <summary>Verifies a signed literal on the left is treated as a constant and reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SignedLiteralOnTheLeftIsReportedAsync() => VerifyReadable.VerifyAnalyzerAsync(
            """
            public class C
            {
                public bool Negative(int count) => {|SST1131:-5 < count|};

                public bool Positive(int count) => {|SST1131:+5 < count|};
            }
            """);

    /// <summary>Verifies comparisons that do not put a lone constant on the left are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OtherOperandShapesAreCleanAsync() => VerifyReadable.VerifyAnalyzerAsync(
            """
            public class C
            {
                public bool Variable(int count) => count < 5;

                public bool Negated(int count, int other) => -other < count;

                public bool BothConstant() => 5 < 6;

                public bool Logical(bool value) => !value == true;
            }
            """);
}
