// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the chained block spacing fix for several blank lines and for keywords with no blank line before them.</summary>
public class ChainedBlockSpacingCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the diagnostic.</summary>
    private const string DiagnosticId = "SST1513";

    /// <summary>The length of the first source line including its line break.</summary>
    private const int FirstLineLength = 11;

    /// <summary>The length of the two blank lines.</summary>
    private const int BlankLinesLength = 2;

    /// <summary>Verifies no change is made when the keyword is not preceded by a blank line.</summary>
    /// <param name="markedSource">The source with the keyword marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|else|]")]
    [Arguments("if (a) { }\n[|else|] { }")]
    public async Task KeywordWithoutBlankLineBeforeIsIgnoredAsync(string markedSource)
    {
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            ChainedBlockSpacingCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }

    /// <summary>Verifies all blank lines before the keyword are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeveralBlankLinesBeforeKeywordAreRemovedAsync()
    {
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            "if (a) { }\n\n\n[|else|] { }",
            DiagnosticId,
            null,
            ChainedBlockSpacingCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0].Span.Start).IsEqualTo(FirstLineLength);
        await Assert.That(changes[0].Span.Length).IsEqualTo(BlankLinesLength);
        await Assert.That(changes[0].NewText).IsEqualTo(string.Empty);
    }
}
