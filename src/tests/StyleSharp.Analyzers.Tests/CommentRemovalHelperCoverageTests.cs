// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Text;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests comment removal for a comment on the last line of a file and one that shares its line with code.</summary>
public class CommentRemovalHelperCoverageTests
{
    /// <summary>The length of the comment text <c>// x</c>.</summary>
    private const int CommentLength = 4;

    /// <summary>Verifies a whole-line comment with no trailing line break is removed up to the end of the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommentOnLastLineWithoutBreakIsRemovedToEndAsync()
    {
        const string Source = "int a;\n// x";
        var text = SourceText.From(Source);
        var span = new TextSpan(Source.IndexOf("//", StringComparison.Ordinal), CommentLength);
        var removal = CommentRemovalHelper.ComputeRemoval(text, span);
        await Assert.That(removal.End).IsEqualTo(Source.Length);
        await Assert.That(removal.Start).IsEqualTo(span.Start);
    }

    /// <summary>Verifies a comment that follows code takes its leading blanks with it but leaves the code.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommentAfterCodeTakesLeadingBlanksAsync()
    {
        const string Source = "int a; \t// x\nint b;";
        var text = SourceText.From(Source);
        var start = Source.IndexOf("//", StringComparison.Ordinal);
        var removal = CommentRemovalHelper.ComputeRemoval(text, new(start, CommentLength));
        await Assert.That(removal.Start).IsEqualTo(Source.IndexOf(';') + 1);
        await Assert.That(removal.End).IsEqualTo(start + CommentLength);
    }
}
