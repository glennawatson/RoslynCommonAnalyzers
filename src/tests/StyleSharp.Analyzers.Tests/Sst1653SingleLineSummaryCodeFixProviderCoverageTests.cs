// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1653 code fix against a diagnostic that is not on a documentation element.</summary>
public class Sst1653SingleLineSummaryCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the stale diagnostic.</summary>
    private const string DiagnosticId = "SST1653";

    /// <summary>Checks the fix registers nothing and changes nothing when the diagnostic is not inside an element.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DiagnosticOutsideSummaryIsIgnoredAsync()
    {
        const string Source = "[|class C|] { }";
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst1653SingleLineSummaryCodeFixProvider>(Source, DiagnosticId);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            Source,
            DiagnosticId,
            null,
            Sst1653SingleLineSummaryCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }
}
