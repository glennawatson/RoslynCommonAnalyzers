// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the documentation period code fix against diagnostics that need no period.</summary>
public class DocumentationPeriodCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the stale diagnostic.</summary>
    private const string DiagnosticId = "SST1629";

    /// <summary>Checks the fix registers nothing and changes nothing when there is no element or the text already ends in a period.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("/// <summary>[|Ends with a period.|]</summary>\nclass C { }")]
    public async Task ElementWithoutMissingPeriodIsIgnoredAsync(string markedSource)
    {
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<DocumentationPeriodCodeFixProvider>(markedSource, DiagnosticId);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            DocumentationPeriodCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }
}
