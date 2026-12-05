// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the embedded statement brace fix when the statement is already braced or cannot be wrapped.</summary>
public class EmbeddedStatementBraceCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the diagnostic.</summary>
    private const string DiagnosticId = "SST1503";

    /// <summary>Verifies the fix registers nothing and changes nothing when there is no unbraced embedded statement.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class|] C { }")]
    [Arguments("class C { void M(bool a) { [|if|] (a) { } } }")]
    public async Task NoUnbracedChildIsIgnoredAsync(string markedSource)
    {
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<EmbeddedStatementBraceCodeFixProvider>(markedSource, DiagnosticId);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            EmbeddedStatementBraceCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }

    /// <summary>Verifies wrapping leaves the document alone when a comment sits between the header and the statement.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StatementAfterCommentIsLeftUnwrappedAsync()
    {
        const string Source = "class C { void M(bool a) { if (a) /* c */ b(); } }";
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("EmbeddedBrace", LanguageNames.CSharp).AddDocument("Test.cs", Source);
        var root = (await document.GetSyntaxRootAsync())!;
        var type = (ClassDeclarationSyntax)((CompilationUnitSyntax)root).Members[0];
        var method = (MethodDeclarationSyntax)type.Members[0];
        var statement = ((IfStatementSyntax)method.Body!.Statements[0]).Statement;
        var changed = await EmbeddedStatementBraceCodeFixProvider.WrapAsync(document, statement, CancellationToken.None);
        await Assert.That((await changed.GetTextAsync()).ToString()).IsEqualTo(Source);
    }
}
