// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifySingleLine = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1653SingleLineSummaryAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1653 comments that have no summary element.</summary>
public class Sst1653SingleLineSummaryAnalyzerCoverageTests
{
    /// <summary>Checks a documentation comment with no summary is skipped.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CommentWithoutSummaryIsCleanAsync() =>
        VerifySingleLine.VerifyAnalyzerAsync("""
            /// <remarks>
            /// Spread over
            /// two lines.
            /// </remarks>
            public class C
            {
            }
            """);
}
