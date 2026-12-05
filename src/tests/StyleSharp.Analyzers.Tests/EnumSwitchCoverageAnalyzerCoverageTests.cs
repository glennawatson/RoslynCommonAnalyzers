// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.EnumSwitchCoverageAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the governing type and arm pattern checks of <see cref="EnumSwitchCoverageAnalyzer"/> (SST2205 and SST2206).</summary>
public class EnumSwitchCoverageAnalyzerCoverageTests
{
    /// <summary>Verifies switches over a type that is not an enum are never reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SwitchOverNonEnumIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public string M(int value) => value switch
                {
                    < 0 => "negative",
                    0 => "zero",
                    > 0 => "positive",
                };

                public void N(int value)
                {
                    switch (value)
                    {
                        case 1:
                            break;
                    }
                }
            }
            """);

    /// <summary>Verifies arms written as simple names, member accesses and casts are matched to enum members by symbol.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ArmShapesAreMatchedToEnumMembersAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using static Color;

            public enum Color
            {
                Red = 0,
                Green = 1,
                Blue = 2,
            }

            public class C
            {
                public int Complete(Color color) => color switch
                {
                    Red => 0,
                    Color.Green => 1,
                    Blue => 2,
                };

                public int Missing(Color color) => color {|SST2206:switch|}
                {
                    Green => 1,
                    (Color)2 => 2,
                };
            }
            """);
}
