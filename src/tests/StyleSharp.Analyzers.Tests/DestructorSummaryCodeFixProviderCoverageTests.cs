// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the destructor summary code fix against diagnostics that are not on a destructor summary.</summary>
public class DestructorSummaryCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the stale diagnostic.</summary>
    private const string DiagnosticId = "SST1643";

    /// <summary>Checks the fix registers nothing and changes nothing for a summary that is not on a destructor.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("/// <summary>[|text|]</summary>\nclass C { }")]
    public async Task SummaryOutsideDestructorIsIgnoredAsync(string markedSource)
    {
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<DestructorSummaryCodeFixProvider>(markedSource, DiagnosticId);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            DestructorSummaryCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }
}
