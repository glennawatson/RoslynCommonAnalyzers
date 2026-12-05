// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1423TooManySwitchLabelsAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the small-switch early exit of <see cref="Sst1423TooManySwitchLabelsAnalyzer"/> (SST1423).</summary>
public class Sst1423TooManySwitchLabelsAnalyzerCoverageTests
{
    /// <summary>Verifies switches with no section or one section are never reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SwitchWithZeroOrOneSectionIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int value)
                {
                    switch (value)
                    {
                    }

                    switch (value)
                    {
                        case 1:
                            return 1;
                    }

                    return 0;
                }
            }
            """);
}
