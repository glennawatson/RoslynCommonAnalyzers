// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Editing;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for stale diagnostics in <see cref="CollectionExpressionCodeFixProvider"/>.</summary>
public class CollectionExpressionCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that no longer points at an expression registers no batch edit.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StaleDiagnosticRegistersNoBatchEditAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("Stale", LanguageNames.CSharp).AddDocument("Test.cs", "class C { }");
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, "SST2100", "class");
        var editor = await DocumentEditor.CreateAsync(document);

        CollectionExpressionCodeFixProvider.RegisterBatchEdits(editor, diagnostic);

        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(root.ToFullString());
    }
}
