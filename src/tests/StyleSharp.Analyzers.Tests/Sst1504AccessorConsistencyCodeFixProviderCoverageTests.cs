// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1504 code fix for accessor lists it cannot expand.</summary>
public class Sst1504AccessorConsistencyCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the diagnostic.</summary>
    private const string DiagnosticId = "SST1504";

    /// <summary>Verifies no change is made for a token that is not an accessor list or whose accessor holds a comment.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class|] C { }")]
    [Arguments("class C { int P [|{|] get { return 1; /* c */ } } }")]
    public async Task UnexpandableTargetIsIgnoredAsync(string markedSource)
    {
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            null,
            Sst1504AccessorConsistencyCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }

    /// <summary>Verifies applying the fix leaves the document unchanged when no accessor can be expanded.</summary>
    /// <param name="source">The source holding one property.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("class C { int P { get { return 1; /* c */ } } }")]
    [Arguments("class C { int P { get; set; } }")]
    public async Task ApplyingWithNothingToExpandLeavesDocumentUnchangedAsync(string source)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("AccessorConsistency", LanguageNames.CSharp).AddDocument("Test.cs", source);
        var root = (await document.GetSyntaxRootAsync())!;
        var type = (ClassDeclarationSyntax)((CompilationUnitSyntax)root).Members[0];
        var list = ((PropertyDeclarationSyntax)type.Members[0]).AccessorList!;
        var changed = await Sst1504AccessorConsistencyCodeFixProvider.ExpandAsync(document, list, CancellationToken.None);
        await Assert.That((await changed.GetTextAsync()).ToString()).IsEqualTo(source);
    }
}
