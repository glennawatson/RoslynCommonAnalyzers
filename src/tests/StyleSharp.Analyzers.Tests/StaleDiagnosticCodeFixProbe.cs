// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Editing;
using Microsoft.CodeAnalysis.Text;
using RoslynCommon.Analyzers.CodeFixes;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Runs a code fix against a diagnostic whose location no longer matches the shape the fix expects.</summary>
/// <remarks>The marked source wraps the diagnostic span in <c>[|</c> and <c>|]</c>; the markers are removed before parsing.</remarks>
internal static class StaleDiagnosticCodeFixProbe
{
    /// <summary>The document name used by the probe workspace.</summary>
    private const string DocumentName = "Test.cs";

    /// <summary>The marker that opens the diagnostic span.</summary>
    private const string SpanStart = "[|";

    /// <summary>The marker that closes the diagnostic span.</summary>
    private const string SpanEnd = "|]";

    /// <summary>Checks that the fix registers no action and that its batch edit leaves the source unchanged.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="markedSource">The source text with the diagnostic span wrapped in <c>[|</c> and <c>|]</c>.</param>
    /// <param name="id">The diagnostic identifier the fix handles.</param>
    /// <returns>A task representing the asynchronous check.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task AssertIgnoredAsync<TProvider>(string markedSource, string id)
        where TProvider : CodeFixProvider, new() =>
        AssertIgnoredAsync<TProvider>(markedSource, id, null);

    /// <summary>Checks that the fix registers no action and that its batch edit leaves the source unchanged.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="markedSource">The source text with the diagnostic span wrapped in <c>[|</c> and <c>|]</c>.</param>
    /// <param name="id">The diagnostic identifier the fix handles.</param>
    /// <param name="properties">The diagnostic properties, or <see langword="null"/> for none.</param>
    /// <returns>A task representing the asynchronous check.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task AssertIgnoredAsync<TProvider>(string markedSource, string id, ImmutableDictionary<string, string?>? properties)
        where TProvider : CodeFixProvider, new() =>
        AssertIgnoredAsync<TProvider>(markedSource, id, properties, null);

    /// <summary>Checks that the fix registers no action and that its batch edit leaves the source unchanged.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="markedSource">The source text with the diagnostic span wrapped in <c>[|</c> and <c>|]</c>.</param>
    /// <param name="id">The diagnostic identifier the fix handles.</param>
    /// <param name="properties">The diagnostic properties, or <see langword="null"/> for none.</param>
    /// <param name="languageVersion">The language version to parse with, or <see langword="null"/> for the default.</param>
    /// <returns>A task representing the asynchronous check.</returns>
    internal static async Task AssertIgnoredAsync<TProvider>(
        string markedSource,
        string id,
        ImmutableDictionary<string, string?>? properties,
        LanguageVersion? languageVersion)
        where TProvider : CodeFixProvider, new()
    {
        using var workspace = new AdhocWorkspace();
        var (document, diagnostic, source) = await CreateAsync(workspace, markedSource, id, properties, languageVersion);
        var provider = new TProvider();
        var actions = new List<CodeAction>();
        await provider.RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions).IsEmpty();
        await AssertBatchUnchangedAsync(provider, document, diagnostic, source);
    }

    /// <summary>Checks that the fix's batch edit leaves the source unchanged, whether or not it registers an action.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="markedSource">The source text with the diagnostic span wrapped in <c>[|</c> and <c>|]</c>.</param>
    /// <param name="id">The diagnostic identifier the fix handles.</param>
    /// <param name="properties">The diagnostic properties, or <see langword="null"/> for none.</param>
    /// <returns>A task representing the asynchronous check.</returns>
    internal static async Task AssertBatchEditIgnoredAsync<TProvider>(string markedSource, string id, ImmutableDictionary<string, string?>? properties)
        where TProvider : CodeFixProvider, new()
    {
        using var workspace = new AdhocWorkspace();
        var (document, diagnostic, source) = await CreateAsync(workspace, markedSource, id, properties, null);
        await AssertBatchUnchangedAsync(new TProvider(), document, diagnostic, source);
    }

    /// <summary>Collects the text changes a fix would make for the marked diagnostic.</summary>
    /// <param name="markedSource">The source text with the diagnostic span wrapped in <c>[|</c> and <c>|]</c>.</param>
    /// <param name="id">The diagnostic identifier.</param>
    /// <param name="properties">The diagnostic properties, or <see langword="null"/> for none.</param>
    /// <param name="register">The fix's text change registration.</param>
    /// <returns>The collected changes.</returns>
    internal static async Task<List<TextChange>> CollectTextChangesAsync(
        string markedSource,
        string id,
        ImmutableDictionary<string, string?>? properties,
        Action<SourceText, SyntaxNode, Diagnostic, List<TextChange>> register)
    {
        using var workspace = new AdhocWorkspace();
        var (document, diagnostic, _) = await CreateAsync(workspace, markedSource, id, properties, null);
        var root = (await document.GetSyntaxRootAsync())!;
        var text = await document.GetTextAsync();
        var changes = new List<TextChange>();
        register(text, root, diagnostic, changes);
        return changes;
    }

    /// <summary>Checks that the fix registers one action and that applying it leaves the source unchanged.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="markedSource">The source text with the diagnostic span wrapped in <c>[|</c> and <c>|]</c>.</param>
    /// <param name="id">The diagnostic identifier the fix handles.</param>
    /// <returns>A task representing the asynchronous check.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task AssertAppliedUnchangedAsync<TProvider>(string markedSource, string id)
        where TProvider : CodeFixProvider, new() =>
        AssertAppliedAsync<TProvider>(markedSource, id, null);

    /// <summary>Checks that the fix registers one action and that applying it produces the expected source.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="markedSource">The source text with the diagnostic span wrapped in <c>[|</c> and <c>|]</c>.</param>
    /// <param name="id">The diagnostic identifier the fix handles.</param>
    /// <param name="expected">The expected source after the fix, or <see langword="null"/> for the original source.</param>
    /// <returns>A task representing the asynchronous check.</returns>
    internal static async Task AssertAppliedAsync<TProvider>(string markedSource, string id, string? expected)
        where TProvider : CodeFixProvider, new()
    {
        using var workspace = new AdhocWorkspace();
        var (document, diagnostic, source) = await CreateAsync(workspace, markedSource, id, null, null);
        var actions = new List<CodeAction>();
        await new TProvider().RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions.Count).IsEqualTo(1);
        var operations = await actions[0].GetOperationsAsync(CancellationToken.None);
        var applied = false;
        foreach (var operation in operations)
        {
            if (operation is not ApplyChangesOperation apply)
            {
                continue;
            }

            applied = true;
            var changed = apply.ChangedSolution.GetDocument(document.Id)!;
            await Assert.That((await changed.GetTextAsync()).ToString()).IsEqualTo(expected ?? source);
        }

        await Assert.That(applied).IsTrue();
    }

    /// <summary>Builds the document and the stale diagnostic from marked source.</summary>
    /// <param name="workspace">The workspace that owns the document.</param>
    /// <param name="markedSource">The source text with the diagnostic span marked.</param>
    /// <param name="id">The diagnostic identifier.</param>
    /// <param name="properties">The diagnostic properties, or <see langword="null"/> for none.</param>
    /// <param name="languageVersion">The language version to parse with, or <see langword="null"/> for the default.</param>
    /// <returns>The document, the diagnostic and the unmarked source.</returns>
    private static async Task<(Document Document, Diagnostic Diagnostic, string Source)> CreateAsync(
        AdhocWorkspace workspace,
        string markedSource,
        string id,
        ImmutableDictionary<string, string?>? properties,
        LanguageVersion? languageVersion)
    {
        var start = markedSource.IndexOf(SpanStart, StringComparison.Ordinal);
        var end = markedSource.IndexOf(SpanEnd, StringComparison.Ordinal) - SpanStart.Length;
        var source = markedSource.Replace(SpanStart, string.Empty).Replace(SpanEnd, string.Empty);
        var project = workspace.AddProject("StaleDiagnostic", LanguageNames.CSharp);
        if (languageVersion is { } version)
        {
            project = project.WithParseOptions(new CSharpParseOptions(version));
        }

        var document = project.AddDocument(DocumentName, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var descriptor = new DiagnosticDescriptor(id, "Test", "Test", "Test", DiagnosticSeverity.Info, true);
        var diagnostic = Diagnostic.Create(descriptor, Location.Create(root.SyntaxTree, TextSpan.FromBounds(start, end)), null, properties);
        return (document, diagnostic, source);
    }

    /// <summary>Checks that a provider backed by a batch fix-all leaves the source unchanged for a diagnostic.</summary>
    /// <param name="provider">The provider under test.</param>
    /// <param name="document">The document holding the source.</param>
    /// <param name="diagnostic">The stale diagnostic.</param>
    /// <param name="source">The expected unchanged source.</param>
    /// <returns>A task representing the asynchronous check.</returns>
    private static async Task AssertBatchUnchangedAsync(CodeFixProvider provider, Document document, Diagnostic diagnostic, string source)
    {
        if (provider.GetFixAllProvider() is not BatchEditFixAllProvider batch)
        {
            return;
        }

        var editor = await DocumentEditor.CreateAsync(document);
        batch.RegisterBatchEdit(editor, diagnostic, CancellationToken.None);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(source);
    }
}
