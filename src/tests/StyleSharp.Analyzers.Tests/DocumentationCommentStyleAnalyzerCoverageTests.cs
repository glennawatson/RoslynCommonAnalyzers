// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyCommentStyle = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.DocumentationCommentStyleAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1626 placement check on local functions and the SST1651 empty placeholder element.</summary>
public class DocumentationCommentStyleAnalyzerCoverageTests
{
    /// <summary>Checks a self-closing placeholder element is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EmptyPlaceholderElementIsReportedAsync() =>
        VerifyCommentStyle.VerifyAnalyzerAsync("""
            /// <summary>Some text {|SST1651:<placeholder/>|} here.</summary>
            public class C
            {
            }
            """);

    /// <summary>Checks a documentation comment on a local function counts as documenting an element.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LocalFunctionDocumentationIsCleanAsync() =>
        VerifyCommentStyle.VerifyAnalyzerAsync("""
            public class C
            {
                public void M()
                {
                    /// <summary>Does the local work.</summary>
                    void Local()
                    {
                    }

                    Local();
                }
            }
            """);
}
