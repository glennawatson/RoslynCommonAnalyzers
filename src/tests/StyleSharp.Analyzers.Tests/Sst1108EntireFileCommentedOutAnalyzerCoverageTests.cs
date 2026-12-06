// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using VerifyCommentedOut = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1108EntireFileCommentedOutAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for header comments that precede the commented-out code in <see cref="Sst1108EntireFileCommentedOutAnalyzer"/>.</summary>
public class Sst1108EntireFileCommentedOutAnalyzerCoverageTests
{
    /// <summary>Verifies a documentation-style comment line, read as a plain comment, is skipped before the code comment.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DocumentationStyleLineIsSkippedAsync()
    {
        var test = new VerifyCommentedOut.Test { TestCode = "/// public class Header { }\n{|SST1108:// public class C { }|}\n", };

        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var parseOptions = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, parseOptions.WithDocumentationMode(DocumentationMode.None));
        });

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies an empty comment line before the code comment is skipped.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task EmptyCommentLineIsSkippedAsync()
    {
        var test = new VerifyCommentedOut.Test { TestCode = "//\n{|SST1108:// public class C { }|}\n", };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a comment too short to hold any keyword is skipped before the code comment.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ShortCommentLineIsSkippedAsync()
    {
        var test = new VerifyCommentedOut.Test { TestCode = "// a\n{|SST1108:// public class C { }|}\n", };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies commented-out delegates report while top-level statements and malformed brace comments stay clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CommentedDelegateAndNonDeclarationShapesAreDistinguishedAsync()
    {
        await new VerifyCommentedOut.Test { TestCode = "{|SST1108:// public delegate void Callback();|}\n" }.RunAsync(CancellationToken.None);
        await new VerifyCommentedOut.Test { TestCode = "// static void Local() { }\n" }.RunAsync(CancellationToken.None);
        await new VerifyCommentedOut.Test { TestCode = "// class{}\n" }.RunAsync(CancellationToken.None);
    }
}
