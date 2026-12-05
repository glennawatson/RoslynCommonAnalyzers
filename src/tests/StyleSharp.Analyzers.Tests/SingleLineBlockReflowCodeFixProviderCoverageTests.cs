// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the single-line block reflow fix for blocks it cannot expand.</summary>
public class SingleLineBlockReflowCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the diagnostic.</summary>
    private const string DiagnosticId = "SST1502";

    /// <summary>Verifies the fix registers nothing and changes nothing for a token that is not an open brace of a non-empty block.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class|] C { }")]
    [Arguments("class C { void M() [|{|] } }")]
    public async Task NonExpandableTargetIsIgnoredAsync(string markedSource)
    {
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<SingleLineBlockReflowCodeFixProvider>(markedSource, DiagnosticId);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            SingleLineBlockReflowCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }

    /// <summary>Verifies a block that holds a comment after its last statement is left as it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BlockWithTrailingCommentIsLeftUnchangedAsync()
    {
        const string Source = "class C { void M() { A(); /* c */ } }";
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("BlockReflow", LanguageNames.CSharp).AddDocument("Test.cs", Source);
        var root = (await document.GetSyntaxRootAsync())!;
        var type = (ClassDeclarationSyntax)((CompilationUnitSyntax)root).Members[0];
        var block = ((MethodDeclarationSyntax)type.Members[0]).Body!;
        var changed = await SingleLineBlockReflowCodeFixProvider.ReflowAsync(document, block, CancellationToken.None);
        await Assert.That((await changed.GetTextAsync()).ToString()).IsEqualTo(Source);
    }
}
