// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyDocumentationText = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.DocumentationTextAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the documentation text checks on comments without usable summary text.</summary>
public class DocumentationTextAnalyzerCoverageTests
{
    /// <summary>Checks a documentation comment with no summary element is skipped by the summary checks.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CommentWithoutSummaryIsCleanAsync() =>
        VerifyDocumentationText.VerifyAnalyzerAsync("""
            /// <remarks>Some remarks text.</remarks>
            public class C
            {
            }
            """);

    /// <summary>Checks a summary with no text is skipped by the summary checks.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EmptySummaryIsCleanAsync() =>
        VerifyDocumentationText.VerifyAnalyzerAsync("""
            /// <summary></summary>
            public class C
            {
            }
            """);
}
