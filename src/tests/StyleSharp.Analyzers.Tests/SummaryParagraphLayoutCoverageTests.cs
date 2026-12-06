// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for reading the physical line layout of a summary element.</summary>
public class SummaryParagraphLayoutCoverageTests
{
    /// <summary>Verifies the inner line range is found only for a canonical multi-line summary.</summary>
    /// <param name="comment">The documentation comment lines.</param>
    /// <param name="expected">Whether an inner line range is found.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("/// <summary>\n/// first\n/// </summary>\nclass C { }", true)]
    [Arguments("/// <summary>   \n/// first\n/// </summary>\nclass C { }", true)]
    [Arguments("/// <summary>x</summary>\nclass C { }", false)]
    [Arguments("/// <summary>\n/// </summary>\nclass C { }", false)]
    [Arguments("/// <summary>text\n/// more\n/// </summary>\nclass C { }", false)]
    [Arguments("/// <summary>\n/// more\n/// text </summary>\nclass C { }", false)]
    public async Task InnerLineRangeRequiresCanonicalLayoutAsync(string comment, bool expected)
    {
        var (text, summary) = Parse(comment);

        await Assert.That(SummaryParagraphLayout.TryGetInnerLineRange(text, summary, out var first, out var last)).IsEqualTo(expected);
        if (!expected)
        {
            return;
        }

        await Assert.That(first).IsEqualTo(1);
        await Assert.That(last).IsEqualTo(1);
    }

    /// <summary>Verifies paragraphs count only when prose, a blank line and more prose appear in that order.</summary>
    /// <param name="comment">The documentation comment lines.</param>
    /// <param name="expected">Whether blank-separated paragraphs are present.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("/// <summary>\n/// first\n///\n/// second\n/// </summary>\nclass C { }", true)]
    [Arguments("/// <summary>\n/// first\n/// second\n/// </summary>\nclass C { }", false)]
    [Arguments("/// <summary>\n/// first\n///\n/// </summary>\nclass C { }", false)]
    [Arguments("/// <summary>\n///\n/// first\n/// </summary>\nclass C { }", false)]
    [Arguments("/// <summary>\n/// first\n///\n///\n/// second\n/// </summary>\nclass C { }", true)]
    public async Task BlankSeparatedParagraphsAreDetectedAsync(string comment, bool expected)
    {
        var (text, summary) = Parse(comment);

        await Assert.That(SummaryParagraphLayout.TryGetInnerLineRange(text, summary, out var first, out var last)).IsTrue();
        await Assert.That(SummaryParagraphLayout.HasBlankSeparatedParagraphs(text, first, last)).IsEqualTo(expected);
    }

    /// <summary>Verifies a line carries prose only when something other than the exterior and whitespace is present.</summary>
    /// <param name="line">The line text.</param>
    /// <param name="expected">Whether the line carries prose.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", false)]
    [Arguments("   ", false)]
    [Arguments("///", false)]
    [Arguments("  ///   ", false)]
    [Arguments("/// text", true)]
    [Arguments("text", true)]
    public async Task ProseIsAnythingBeyondTheExteriorAsync(string line, bool expected)
    {
        var text = SourceText.From(line);

        await Assert.That(SummaryParagraphLayout.LineHasProse(text, new(0, line.Length))).IsEqualTo(expected);
    }

    /// <summary>Parses a comment with its declaration and returns the source text and the summary element.</summary>
    /// <param name="source">The source holding one documentation comment.</param>
    /// <returns>The source text and the summary element.</returns>
    /// <exception cref="InvalidOperationException">The source holds no summary element.</exception>
    private static (SourceText Text, XmlElementSyntax Summary) Parse(string source)
    {
        var tree = CSharpSyntaxTree.ParseText(source);
        foreach (var node in tree.GetRoot().DescendantNodes(descendIntoTrivia: true))
        {
            if (node is XmlElementSyntax element && element.StartTag.Name.ToString() == "summary")
            {
                return (tree.GetText(), element);
            }
        }

        throw new InvalidOperationException("No summary element was found.");
    }
}
