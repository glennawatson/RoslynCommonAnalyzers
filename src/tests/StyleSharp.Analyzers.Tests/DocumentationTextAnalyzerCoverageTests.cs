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

    /// <summary>Checks an XML comment ahead of lowercase summary text is stepped past by the capital-letter check.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task XmlCommentBeforeLowercaseTextIsReportedAsync()
    {
        var test = new VerifyDocumentationText.Test
        {
            TestCode = """
                /// {|SST1628:<summary><!-- note -->starts lowercase here.</summary>|}
                public class C
                {
                }
                """,
        };
        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", "root = true\n[*.cs]\ndotnet_diagnostic.SST1628.severity = warning\n"));
        await test.RunAsync(CancellationToken.None);
    }
}
