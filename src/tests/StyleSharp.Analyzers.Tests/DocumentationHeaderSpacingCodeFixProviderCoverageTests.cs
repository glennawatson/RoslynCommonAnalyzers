// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the documentation header spacing fix against a diagnostic on a member with no documentation.</summary>
public class DocumentationHeaderSpacingCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the diagnostic.</summary>
    private const string DiagnosticId = "SST1515";

    /// <summary>Verifies the fix registers nothing and changes nothing for a member without a documentation header.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class|] C { }")]
    [Arguments("[||]class C { }")]
    public async Task MemberWithoutDocumentationIsIgnoredAsync(string markedSource)
    {
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<DocumentationHeaderSpacingCodeFixProvider>(markedSource, DiagnosticId);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            DocumentationHeaderSpacingCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }
}
