// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the constructor summary code fix against diagnostics that are not on a constructor summary.</summary>
public class ConstructorSummaryCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the stale diagnostic.</summary>
    private const string DiagnosticId = "SST1642";

    /// <summary>Checks the fix registers nothing and changes nothing for a summary that is not on a constructor.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("/// <summary>[|text|]</summary>\nclass C { }")]
    public async Task SummaryOutsideConstructorIsIgnoredAsync(string markedSource)
    {
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<ConstructorSummaryCodeFixProvider>(markedSource, DiagnosticId);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            ConstructorSummaryCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }
}
