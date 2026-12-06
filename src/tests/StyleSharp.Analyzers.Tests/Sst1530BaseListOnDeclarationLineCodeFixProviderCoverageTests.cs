// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1530 code fix for tokens outside a base list and for colons with a comment before them.</summary>
public class Sst1530BaseListOnDeclarationLineCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the diagnostic.</summary>
    private const string DiagnosticId = "SST1530";

    /// <summary>Verifies no change is made for a token outside a base list or a colon that has a comment before it.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class|] C { }")]
    [Arguments("class C /* c */ [|:|] B { }")]
    public async Task UnjoinableBaseListIsIgnoredAsync(string markedSource)
    {
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            Sst1530BaseListOnDeclarationLineCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }

    /// <summary>Verifies no action is offered for a diagnostic that does not point into a base list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TokenOutsideBaseListOffersNoActionAsync() =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst1530BaseListOnDeclarationLineCodeFixProvider>("[|class|] C { }", DiagnosticId);
}
