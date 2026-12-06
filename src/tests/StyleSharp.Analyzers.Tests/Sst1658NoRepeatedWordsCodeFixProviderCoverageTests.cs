// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1658 code fix against words that cannot or should not be removed.</summary>
public class Sst1658NoRepeatedWordsCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST1658";

    /// <summary>The length of a removed word with no trailing space.</summary>
    private const int WordLength = 4;

    /// <summary>The length of a removed word with its trailing space.</summary>
    private const int WordWithSpaceLength = 5;

    /// <summary>Checks the fix registers nothing and changes nothing for an empty span or a word not at the start of a line.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("class C { int a; [||]}")]
    [Arguments("class C { [|int|] a; }")]
    [Arguments("[|word|] rest")]
    public async Task UnremovableWordIsIgnoredAsync(string markedSource)
    {
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst1658NoRepeatedWordsCodeFixProvider>(markedSource, DiagnosticId);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            Sst1658NoRepeatedWordsCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }

    /// <summary>Checks a repeated word that opens a line is removed with an optional trailing space, and one after a word loses its tab run.</summary>
    /// <param name="markedSource">The source with the repeated word marked.</param>
    /// <param name="expectedLength">The length of the removed span.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("/[|word|] rest", WordWithSpaceLength)]
    [Arguments("*[|word|] rest", WordWithSpaceLength)]
    [Arguments("\r[|word|] rest", WordWithSpaceLength)]
    [Arguments("\n[|word|] rest", WordWithSpaceLength)]
    [Arguments("\n[|word|]", WordLength)]
    [Arguments("\n[|word|]x", WordLength)]
    [Arguments("a\t[|word|]", WordWithSpaceLength)]
    public async Task RepeatedWordAtLineStartIsRemovedAsync(string markedSource, int expectedLength)
    {
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            Sst1658NoRepeatedWordsCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0].Span.Length).IsEqualTo(expectedLength);
        await Assert.That(changes[0].NewText).IsEqualTo(string.Empty);
    }
}
