// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for line counting over empty and multi-line spans.</summary>
public class CodeLineCounterCoverageTests
{
    /// <summary>The length of the first line without its terminator.</summary>
    private const int FirstLineLength = 3;

    /// <summary>The length of a span that reaches into the third line.</summary>
    private const int ThreeLineSpanLength = 9;

    /// <summary>The number of lines the three-line span touches.</summary>
    private const int ThreeLines = 3;

    /// <summary>The number of lines in the sample class that carry a token.</summary>
    private const int TokenCarryingLines = 4;

    /// <summary>Verifies an empty span counts as one line and a span across lines counts each line it touches.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SpannedLinesCountsEmptyAndMultiLineSpansAsync()
    {
        var text = SourceText.From("one\ntwo\nthree\n");

        await Assert.That(CodeLineCounter.SpannedLines(text, new(0, 0))).IsEqualTo(1);
        await Assert.That(CodeLineCounter.SpannedLines(text, new(0, FirstLineLength))).IsEqualTo(1);
        await Assert.That(CodeLineCounter.SpannedLines(text, new(0, ThreeLineSpanLength))).IsEqualTo(ThreeLines);
    }

    /// <summary>Verifies only lines carrying a token are counted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CountSkipsBlankAndCommentOnlyLinesAsync()
    {
        const string Source = "class C\n{\n\n    // note\n    int x;\n}\n";
        var tree = CSharpSyntaxTree.ParseText(Source);

        var text = await tree.GetTextAsync();
        var root = await tree.GetRootAsync();

        await Assert.That(CodeLineCounter.Count(text, root)).IsEqualTo(TokenCarryingLines);
    }
}
