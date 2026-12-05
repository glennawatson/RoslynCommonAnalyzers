// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyCodeTag = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1661CodeTagContentAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1661 code tags that have no text.</summary>
public class Sst1661CodeTagContentAnalyzerCoverageTests
{
    /// <summary>Checks empty inline and block code tags are not reported as mismatched.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EmptyCodeTagsAreCleanAsync() =>
        VerifyCodeTag.VerifyAnalyzerAsync("""
            /// <summary>An empty <c></c> tag.</summary>
            /// <remarks><code></code></remarks>
            public class C
            {
            }
            """);
}
