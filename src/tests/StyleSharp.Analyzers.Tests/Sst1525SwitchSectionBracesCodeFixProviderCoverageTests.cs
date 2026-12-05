// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1525 code fix for sections it cannot wrap.</summary>
public class Sst1525SwitchSectionBracesCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the diagnostic.</summary>
    private const string DiagnosticId = "SST1525";

    /// <summary>Verifies the fix registers nothing and changes nothing outside a section or in a section with one statement.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class|] C { }")]
    [Arguments("class C { void M(int x) { switch (x) { [|case|] 1: break; } } }")]
    public async Task NonWrappableSectionIsIgnoredAsync(string markedSource)
    {
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst1525SwitchSectionBracesCodeFixProvider>(markedSource, DiagnosticId);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            Sst1525SwitchSectionBracesCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }

    /// <summary>Verifies wrapping leaves the document alone when a comment sits between the label and the first statement.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SectionWithCommentAfterLabelIsLeftUnwrappedAsync()
    {
        const string Source = "class C { void M(int x) { switch (x) { case 1: /* c */ A(); B(); break; } } }";
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("SwitchBraces", LanguageNames.CSharp).AddDocument("Test.cs", Source);
        var root = (await document.GetSyntaxRootAsync())!;
        var type = (ClassDeclarationSyntax)((CompilationUnitSyntax)root).Members[0];
        var method = (MethodDeclarationSyntax)type.Members[0];
        var section = ((SwitchStatementSyntax)method.Body!.Statements[0]).Sections[0];
        var changed = await Sst1525SwitchSectionBracesCodeFixProvider.WrapAsync(document, section, CancellationToken.None);
        await Assert.That((await changed.GetTextAsync()).ToString()).IsEqualTo(Source);
    }
}
