// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1516 code fix against a diagnostic that is not inside a member.</summary>
public class Sst1516ElementSpacingCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the diagnostic.</summary>
    private const string DiagnosticId = "SST1516";

    /// <summary>Verifies the fix registers nothing and changes nothing for a token outside any member.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TokenOutsideMemberIsIgnoredAsync()
    {
        const string Source = "[|using|] System;\nclass C { }";
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst1516ElementSpacingCodeFixProvider>(Source, DiagnosticId);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            Source,
            DiagnosticId,
            null,
            Sst1516ElementSpacingCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }
}
