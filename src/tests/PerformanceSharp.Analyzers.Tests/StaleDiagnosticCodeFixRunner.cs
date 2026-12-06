// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Editing;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Drives a code fix provider with a diagnostic placed on an exact span, so stale and mismatched shapes are reachable.</summary>
internal static class StaleDiagnosticCodeFixRunner
{
    /// <summary>Registers the provider's fixes for a diagnostic on the target text and applies every registered action.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic span covers.</param>
    /// <param name="setup">The document options, or null for the defaults.</param>
    /// <returns>The full document text produced by each registered action; empty when nothing was registered.</returns>
    internal static async Task<List<string>> RegisterAsync<TProvider>(string source, string target, StaleDiagnosticSetup? setup = null)
        where TProvider : CodeFixProvider, new()
    {
        setup ??= new();
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, source, setup);
        var diagnostic = await CreateDiagnosticAsync<TProvider>(document, source, target, setup);
        var actions = new List<CodeAction>();
        await new TProvider().RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        var results = new List<string>(actions.Count);
        foreach (var action in actions)
        {
            var operations = await action.GetOperationsAsync(CancellationToken.None);
            foreach (var operation in operations)
            {
                if (operation is not ApplyChangesOperation apply)
                {
                    continue;
                }

                var changed = apply.ChangedSolution.GetDocument(document.Id)!;
                results.Add((await changed.GetTextAsync(CancellationToken.None)).ToString());
            }
        }

        return results;
    }

    /// <summary>Asserts the provider registers nothing for the target and, when it has a batch edit, leaves the document unchanged.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic span covers.</param>
    /// <param name="setup">The document options, or null for the defaults.</param>
    /// <param name="includeBatch">Whether the batch edit path is exercised too.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    internal static async Task AssertIgnoredAsync<TProvider>(string source, string target, StaleDiagnosticSetup? setup = null, bool includeBatch = true)
        where TProvider : CodeFixProvider, new()
    {
        var actions = await RegisterAsync<TProvider>(source, target, setup);
        await Assert.That(actions.Count).IsEqualTo(0);
        if (!includeBatch)
        {
            return;
        }

        var batch = await BatchAsync<TProvider>(source, target, setup);
        await Assert.That(batch).IsEqualTo(source);
    }

    /// <summary>Runs the provider's fix-all batch edit for a diagnostic on the target text.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic span covers.</param>
    /// <param name="setup">The document options, or null for the defaults.</param>
    /// <returns>The document text after the batch edit.</returns>
    internal static async Task<string> BatchAsync<TProvider>(string source, string target, StaleDiagnosticSetup? setup = null)
        where TProvider : CodeFixProvider, new()
    {
        setup ??= new();
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, source, setup);
        var diagnostic = await CreateDiagnosticAsync<TProvider>(document, source, target, setup);
        var editor = await DocumentEditor.CreateAsync(document, CancellationToken.None);
        BatchEditRegistration.Register<TProvider>(editor, diagnostic, CancellationToken.None);
        return editor.GetChangedRoot().ToFullString();
    }

    /// <summary>Creates a document in a library project that references the platform assemblies.</summary>
    /// <param name="workspace">The owning workspace.</param>
    /// <param name="source">The document text.</param>
    /// <param name="setup">The document options.</param>
    /// <returns>The new document.</returns>
    internal static Document CreateDocument(AdhocWorkspace workspace, string source, StaleDiagnosticSetup setup)
    {
        var parseOptions = new CSharpParseOptions(setup.LanguageVersion);
        var compilationOptions = new CSharpCompilationOptions(
            OutputKind.DynamicallyLinkedLibrary,
            nullableContextOptions: setup.Nullable ? NullableContextOptions.Enable : NullableContextOptions.Disable,
            allowUnsafe: setup.AllowUnsafe);
        return workspace.AddProject("Batch01Project", LanguageNames.CSharp)
            .WithParseOptions(parseOptions)
            .WithCompilationOptions(compilationOptions)
            .WithMetadataReferences(setup.References ?? RuntimeMetadataReferences.Platform)
            .AddDocument("Test.cs", source);
    }

    /// <summary>Creates a diagnostic carrying the provider's first fixable id on the requested span.</summary>
    /// <typeparam name="TProvider">The code fix provider under test.</typeparam>
    /// <param name="document">The document the diagnostic belongs to.</param>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the span covers.</param>
    /// <param name="setup">The document options.</param>
    /// <returns>The diagnostic.</returns>
    /// <exception cref="InvalidOperationException">The target text is not in the source.</exception>
    private static async Task<Diagnostic> CreateDiagnosticAsync<TProvider>(Document document, string source, string target, StaleDiagnosticSetup setup)
        where TProvider : CodeFixProvider, new()
    {
        var start = -1;
        for (var i = 0; i <= setup.Occurrence; i++)
        {
            start = source.IndexOf(target, start + 1, StringComparison.Ordinal);
        }

        if (start < 0)
        {
            throw new InvalidOperationException($"Target '{target}' was not found in the source.");
        }

        var descriptor = new DiagnosticDescriptor(
            setup.DiagnosticId ?? new TProvider().FixableDiagnosticIds[0],
            "Title",
            "Message",
            "Category",
            DiagnosticSeverity.Warning,
            isEnabledByDefault: true);
        var tree = (await document.GetSyntaxTreeAsync(CancellationToken.None))!;
        return Diagnostic.Create(
            descriptor,
            Location.Create(tree, new(start, target.Length)),
            additionalLocations: null,
            properties: setup.Properties);
    }
}
