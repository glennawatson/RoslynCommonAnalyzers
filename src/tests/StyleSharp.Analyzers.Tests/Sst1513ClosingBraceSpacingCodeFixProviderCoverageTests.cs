// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1513 code fix for a closing brace that ends the file and for tokens that are not braces.</summary>
public class Sst1513ClosingBraceSpacingCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the diagnostic.</summary>
    private const string DiagnosticId = "SST1513";

    /// <summary>Verifies no change is made for a token that is not a closing brace or a brace with nothing after it.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class|] C { }")]
    [Arguments("class C { [|}|]")]
    public async Task UnusableBraceIsIgnoredAsync(string markedSource)
    {
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            Sst1513ClosingBraceSpacingCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }

    /// <summary>Verifies applying the fix leaves the document unchanged when the brace is the last token.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyingToLastBraceLeavesDocumentUnchangedAsync()
    {
        const string Source = "class C { }";
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("ClosingBrace", LanguageNames.CSharp).AddDocument("Test.cs", Source);
        var root = (await document.GetSyntaxRootAsync())!;
        var changed = await Sst1513ClosingBraceSpacingCodeFixProvider.InsertBlankLineAsync(document, root.GetLastToken(), CancellationToken.None);
        await Assert.That((await changed.GetTextAsync()).ToString()).IsEqualTo(Source);
    }
}
