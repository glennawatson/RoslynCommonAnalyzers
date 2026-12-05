// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.Editing;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for stale diagnostics in <see cref="Sst2414DuplicateBranchImplementationCodeFixProvider"/>.</summary>
public class Sst2414DuplicateBranchImplementationCodeFixProviderCoverageTests
{
    /// <summary>The synthetic diagnostic id used to exercise the provider.</summary>
    private const string DiagnosticId = "SST2414";

    /// <summary>Verifies diagnostics that point at nothing mergeable register no fix and change nothing in a batch.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic points at.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class")]
    [Arguments("class C { void M(int x) { switch (x) { case 1: A(); break; case 2: B(); break; } } }", "case 2")]
    [Arguments("class C { int M(int x) => x switch { 1 => 10, 2 => 20, _ => 30 }; }", "2 => 20")]
    public async Task StaleDiagnosticIsNotFixedAsync(string source, string target)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("Duplicate", LanguageNames.CSharp).AddDocument("Test.cs", source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, DiagnosticId, target);
        var actions = new List<CodeAction>();
        var provider = Activator.CreateInstance<Sst2414DuplicateBranchImplementationCodeFixProvider>()!;

        await provider.RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        var editor = await DocumentEditor.CreateAsync(document);
        Sst2414DuplicateBranchImplementationCodeFixProvider.RegisterBatchEdits(editor, diagnostic);

        await Assert.That(actions.Count).IsEqualTo(0);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(root.ToFullString());
    }
}
