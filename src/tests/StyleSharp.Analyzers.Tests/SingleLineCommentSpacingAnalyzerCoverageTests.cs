// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.SingleLineCommentSpacingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the single-line comment spacing rules, where the previous line carries padding.</summary>
public class SingleLineCommentSpacingAnalyzerCoverageTests
{
    /// <summary>Verifies a comment after an indented preprocessor directive is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CommentAfterIndentedDirectiveIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class C
            {
                #pragma warning disable CS0169
                // the field below is unused on purpose
                private int _x;
            }
            """);

    /// <summary>Verifies a comment after a line ending in an opening brace and trailing spaces is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CommentAfterBraceWithTrailingSpacesIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("public class C {   \n    // heads the body\n    private int _x;\n}\n");

    /// <summary>Verifies a comment after an expression-body arrow with trailing spaces is clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CommentAfterArrowWithTrailingSpacesIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("public class C\n{\n    public int M() =>   \n        // heads the body\n        1;\n}\n");
}
