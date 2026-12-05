// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Editing;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Runs a code fix against a synthetic diagnostic whose span no longer matches the shape the fix expects.</summary>
internal static class Batch05StaleDiagnosticHarness
{
    /// <summary>The document name used by every fixture document.</summary>
    private const string DocumentName = "Test.cs";

    /// <summary>The number of array slots a key and value pair occupies.</summary>
    private const int PropertyPairWidth = 2;

    /// <summary>Adds a document that references the platform assemblies, so semantic binding resolves framework types.</summary>
    /// <param name="workspace">The workspace that owns the document.</param>
    /// <param name="source">The document text.</param>
    /// <returns>The new document.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Document CreateDocument(AdhocWorkspace workspace, string source) =>
        workspace.AddProject("Semantic", LanguageNames.CSharp)
            .AddMetadataReferences(RuntimeMetadataReferences.Platform)
            .AddDocument(DocumentName, source);

    /// <summary>Finds the first descendant of a type in document order.</summary>
    /// <typeparam name="T">The node type to find.</typeparam>
    /// <param name="root">The node to search under.</param>
    /// <returns>The first matching node.</returns>
    /// <exception cref="InvalidOperationException">No node of the requested type exists under the root.</exception>
    internal static T FirstOf<T>(SyntaxNode root)
        where T : SyntaxNode
    {
        foreach (var node in root.DescendantNodes())
        {
            if (node is T match)
            {
                return match;
            }
        }

        throw new InvalidOperationException($"No {typeof(T).Name} in the source.");
    }

    /// <summary>Checks the provider registers no action for a diagnostic placed on the given text.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="id">The diagnostic identifier.</param>
    /// <param name="source">The document text.</param>
    /// <param name="target">The source text the diagnostic span covers.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    internal static async Task VerifyNoRegistrationAsync<TProvider>(string id, string source, string target)
        where TProvider : CodeFixProvider, new()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("Stale", LanguageNames.CSharp).AddDocument(DocumentName, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, id, target);
        var actions = new List<CodeAction>();
        await new TProvider().RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions.Count).IsEqualTo(0);
    }

    /// <summary>Checks the provider registers no action for a diagnostic that carries the given properties.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="id">The diagnostic identifier.</param>
    /// <param name="source">The document text.</param>
    /// <param name="target">The source text the diagnostic span covers.</param>
    /// <param name="key">The property key.</param>
    /// <param name="value">The property value.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    internal static async Task VerifyNoRegistrationAsync<TProvider>(string id, string source, string target, string key, string value)
        where TProvider : CodeFixProvider, new()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("StaleProperties", LanguageNames.CSharp).AddDocument(DocumentName, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var descriptor = new DiagnosticDescriptor(id, "Test", "Test", "Test", DiagnosticSeverity.Info, true);
        var span = new Microsoft.CodeAnalysis.Text.TextSpan(source.IndexOf(target, StringComparison.Ordinal), target.Length);
        var properties = System.Collections.Immutable.ImmutableDictionary<string, string?>.Empty.Add(key, value);
        var diagnostic = Diagnostic.Create(descriptor, Location.Create(root.SyntaxTree, span), properties);
        var actions = new List<CodeAction>();
        await new TProvider().RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions.Count).IsEqualTo(0);
    }

    /// <summary>Checks the provider registers no action for a diagnostic in a document that references the platform assemblies.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="id">The diagnostic identifier.</param>
    /// <param name="source">The document text.</param>
    /// <param name="target">The source text the diagnostic span covers.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    internal static async Task VerifyNoRegistrationSemanticAsync<TProvider>(string id, string source, string target)
        where TProvider : CodeFixProvider, new()
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, id, target);
        var actions = new List<CodeAction>();
        await new TProvider().RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions.Count).IsEqualTo(0);
    }

    /// <summary>Checks the provider's fix-all edits nothing for a diagnostic placed on the given text.</summary>
    /// <typeparam name="TProvider">The code fix provider under test, which batches through a document editor.</typeparam>
    /// <param name="id">The diagnostic identifier.</param>
    /// <param name="source">The document text.</param>
    /// <param name="target">The source text the diagnostic span covers.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    internal static async Task VerifyNoBatchEditAsync<TProvider>(string id, string source, string target)
        where TProvider : CodeFixProvider, new()
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, id, target);
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<TProvider>(editor, diagnostic, CancellationToken.None);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(root.ToFullString());
    }

    /// <summary>Checks the provider registers no action and its fix-all edits nothing for a diagnostic that carries properties.</summary>
    /// <typeparam name="TProvider">The code fix provider under test, which batches through a document editor.</typeparam>
    /// <param name="id">The diagnostic identifier.</param>
    /// <param name="source">The document text.</param>
    /// <param name="target">The source text the diagnostic span covers.</param>
    /// <param name="properties">The diagnostic properties as key and value pairs.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    internal static async Task VerifyNoFixWithPropertiesAsync<TProvider>(
        string id,
        string source,
        string target,
        params string[] properties)
        where TProvider : CodeFixProvider, new()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("StaleMultiProperties", LanguageNames.CSharp).AddDocument(DocumentName, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var descriptor = new DiagnosticDescriptor(id, "Test", "Test", "Test", DiagnosticSeverity.Info, true);
        var span = new Microsoft.CodeAnalysis.Text.TextSpan(source.IndexOf(target, StringComparison.Ordinal), target.Length);
        var builder = System.Collections.Immutable.ImmutableDictionary.CreateBuilder<string, string?>();
        for (var i = 0; i + 1 < properties.Length; i += PropertyPairWidth)
        {
            builder.Add(properties[i], properties[i + 1]);
        }

        var diagnostic = Diagnostic.Create(descriptor, Location.Create(root.SyntaxTree, span), builder.ToImmutable());
        var actions = new List<CodeAction>();
        await new TProvider().RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions.Count).IsEqualTo(0);
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<TProvider>(editor, diagnostic, CancellationToken.None);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(root.ToFullString());
    }

    /// <summary>Checks the provider registers no action and its fix-all edits nothing for a diagnostic placed on the given text.</summary>
    /// <typeparam name="TProvider">The code fix provider under test, which batches through a document editor.</typeparam>
    /// <param name="id">The diagnostic identifier.</param>
    /// <param name="source">The document text.</param>
    /// <param name="target">The source text the diagnostic span covers.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    internal static async Task VerifyNoFixAsync<TProvider>(string id, string source, string target)
        where TProvider : CodeFixProvider, new()
    {
        await VerifyNoRegistrationAsync<TProvider>(id, source, target);
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("StaleBatch", LanguageNames.CSharp).AddDocument(DocumentName, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, id, target);
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<TProvider>(editor, diagnostic, CancellationToken.None);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(root.ToFullString());
    }
}
