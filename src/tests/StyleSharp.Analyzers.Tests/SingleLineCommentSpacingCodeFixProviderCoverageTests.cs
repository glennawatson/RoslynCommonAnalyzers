// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the single-line comment spacing fix for several blank lines and for a comment with no blank line after it.</summary>
public class SingleLineCommentSpacingCodeFixProviderCoverageTests
{
    /// <summary>The length of the comment text <c>// c</c>.</summary>
    private const int CommentLength = 4;

    /// <summary>The length of the comment line including its line break.</summary>
    private const int CommentLineLength = 5;

    /// <summary>The length of the two blank lines.</summary>
    private const int BlankLinesLength = 2;

    /// <summary>Verifies no change is made when the comment is not followed by a blank line.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommentWithoutBlankLineAfterIsIgnoredAsync()
    {
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            "[|// c|]\nint a;",
            LayoutRules.SingleLineCommentNotFollowedByBlankLine.Id,
            null,
            SingleLineCommentSpacingCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }

    /// <summary>Verifies every blank line after the comment is removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeveralBlankLinesAfterCommentAreRemovedAsync()
    {
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            "[|// c|]\n\n\nint a;",
            LayoutRules.SingleLineCommentNotFollowedByBlankLine.Id,
            null,
            SingleLineCommentSpacingCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0].Span.Start).IsEqualTo(CommentLineLength);
        await Assert.That(changes[0].Span.Length).IsEqualTo(BlankLinesLength);
    }

    /// <summary>Verifies applying the fix leaves the document alone when there is no blank line to remove.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyingWithoutBlankLineLeavesDocumentUnchangedAsync()
    {
        const string Source = "// c\nint a;";
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("CommentSpacing", LanguageNames.CSharp).AddDocument("Test.cs", Source);
        var changed = await SingleLineCommentSpacingCodeFixProvider.FixAsync(document, new(0, CommentLength), false, CancellationToken.None);
        await Assert.That((await changed.GetTextAsync()).ToString()).IsEqualTo(Source);
    }
}
