// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Editing;
using Microsoft.CodeAnalysis.Formatting;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Drives a batch-edit code fix with a hand-made diagnostic so stale and edge-case shapes can be tested directly.</summary>
internal static class StaleDiagnosticCodeFixHarness
{
    /// <summary>The document name used by every fixture document.</summary>
    private const string DocumentName = "Test.cs";

    /// <summary>Checks the provider offers no action and makes no edit for a diagnostic that does not match its shape.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="source">The document text.</param>
    /// <param name="id">The diagnostic id.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    internal static async Task AssertNoFixAsync<TProvider>(string source, string id, string target)
        where TProvider : CodeFixProvider, new()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("StaleHarness", LanguageNames.CSharp).AddDocument(DocumentName, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, id, target);
        var actions = new List<CodeAction>();
        await new TProvider().RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions.Count).IsEqualTo(0);
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<TProvider>(editor, diagnostic, CancellationToken.None);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(root.ToFullString());
    }

    /// <summary>Checks the provider registers no action for a diagnostic that does not match its shape.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="source">The document text.</param>
    /// <param name="id">The diagnostic id.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    internal static async Task AssertNoActionAsync<TProvider>(string source, string id, string target)
        where TProvider : CodeFixProvider, new()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("NoActionHarness", LanguageNames.CSharp).AddDocument(DocumentName, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, id, target);
        var actions = new List<CodeAction>();
        await new TProvider().RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions.Count).IsEqualTo(0);
    }

    /// <summary>Applies the provider's batch edit for a hand-made diagnostic and returns the resulting text.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="source">The document text.</param>
    /// <param name="id">The diagnostic id.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The document text after the edit.</returns>
    internal static async Task<string> ApplyAsync<TProvider>(string source, string id, string target)
        where TProvider : CodeFixProvider, new()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("ApplyHarness", LanguageNames.CSharp).AddDocument(DocumentName, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, id, target);
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<TProvider>(editor, diagnostic, CancellationToken.None);
        return editor.GetChangedRoot().ToFullString();
    }

    /// <summary>Applies the provider's batch edit for a hand-made diagnostic and returns the text after the formatter has run, as it does when an action is applied in an editor.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="source">The document text.</param>
    /// <param name="id">The diagnostic id.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The formatted document text after the edit.</returns>
    internal static async Task<string> ApplyFormattedAsync<TProvider>(string source, string id, string target)
        where TProvider : CodeFixProvider, new()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("ApplyHarness", LanguageNames.CSharp).AddDocument(DocumentName, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, id, target);
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<TProvider>(editor, diagnostic, CancellationToken.None);
        return Formatter.Format(editor.GetChangedRoot(), workspace).ToFullString();
    }
}
