// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyEnumLines = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1136EnumValuesOnSeparateLinesAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for enums with fewer than two members in <see cref="Sst1136EnumValuesOnSeparateLinesAnalyzer"/>.</summary>
public class Sst1136EnumValuesOnSeparateLinesAnalyzerCoverageTests
{
    /// <summary>Verifies empty and single-member enums are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SmallEnumsAreCleanAsync() => VerifyEnumLines.VerifyAnalyzerAsync(
            """
            public enum Empty
            {
            }

            public enum Single { Only }
            """);
}
