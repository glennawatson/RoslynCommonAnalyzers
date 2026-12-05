// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyRepeatedWords = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1658NoRepeatedWordsAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1658 word chain across nested elements, empty elements and entities.</summary>
public class Sst1658NoRepeatedWordsAnalyzerCoverageTests
{
    /// <summary>Checks nested prose elements, empty elements and entity references do not create false pairs.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ElementsAndEntitiesBreakTheWordChainAsync() =>
        VerifyRepeatedWords.VerifyAnalyzerAsync("""
            /// <summary>
            /// Use <b>bold text</b> and <see cref="C"/> and <br/> here &amp; and there.
            /// </summary>
            public class C
            {
            }
            """);
}
