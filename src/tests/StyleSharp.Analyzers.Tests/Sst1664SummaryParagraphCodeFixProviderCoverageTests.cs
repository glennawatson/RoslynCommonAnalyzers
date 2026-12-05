// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1664 code fix against diagnostics that are not on a multi-line summary.</summary>
public class Sst1664SummaryParagraphCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST1664";

    /// <summary>Checks the fix registers nothing and changes nothing when there is no multi-line summary to wrap.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("/// <remarks>[|x|]</remarks>\nclass C { }")]
    [Arguments("/// <summary>[|x|]</summary>\nclass C { }")]
    public async Task DiagnosticWithoutMultiLineSummaryIsIgnoredAsync(string markedSource)
    {
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst1664SummaryParagraphCodeFixProvider>(markedSource, DiagnosticId);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            Sst1664SummaryParagraphCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }
}
