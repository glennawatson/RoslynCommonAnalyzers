// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyCombination = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2330FlagsCombinationLiteralAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2330 enums with too few single-bit members.</summary>
public class Sst2330FlagsCombinationLiteralAnalyzerCoverageTests
{
    /// <summary>Checks a flags enum with a single bit member has nothing to combine.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FlagsEnumWithOneSingleBitIsCleanAsync() =>
        VerifyCombination.VerifyAnalyzerAsync("""
            using System;

            [Flags]
            public enum Sample
            {
                None = 0,
                First = 1,
                Mask = 3,
            }
            """);
}
