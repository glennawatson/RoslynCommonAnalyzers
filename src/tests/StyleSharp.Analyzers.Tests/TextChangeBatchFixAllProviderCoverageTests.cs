// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the text change Fix All provider when there are no diagnostics or no resulting changes.</summary>
public class TextChangeBatchFixAllProviderCoverageTests
{
    /// <summary>The source of the fixture document.</summary>
    private const string Source = "class C { }";

    /// <summary>Registers no text changes.</summary>
    private static readonly Action<SourceText, SyntaxNode, Diagnostic, List<TextChange>> NoChanges = static (_, _, _, _) => { };

    /// <summary>Verifies Fix All leaves the document unchanged when there are no diagnostics.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NoDiagnosticsLeavesDocumentUnchangedAsync() => AssertUnchangedAsync(ImmutableArray<Diagnostic>.Empty);

    /// <summary>Verifies Fix All leaves the document unchanged when the fix produces no text changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DiagnosticWithoutChangesLeavesDocumentUnchangedAsync()
    {
        var descriptor = new DiagnosticDescriptor("TEST001", "Test", "Test", "Test", DiagnosticSeverity.Info, true);
        await AssertUnchangedAsync([Diagnostic.Create(descriptor, Location.None)]);
    }

    /// <summary>Runs Fix All over the document and checks the text is unchanged.</summary>
    /// <param name="diagnostics">The diagnostics supplied to Fix All.</param>
    /// <returns>A task representing the asynchronous check.</returns>
    private static async Task AssertUnchangedAsync(ImmutableArray<Diagnostic> diagnostics)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("TextChangeFixAll", LanguageNames.CSharp).AddDocument("Test.cs", Source);
        var fix = new NoOpFix();
        var provider = new TextChangeBatchFixAllProvider(NoChanges);
        var context = new FixAllContext(
            document,
            fix,
            FixAllScope.Document,
            nameof(TextChangeBatchFixAllProviderCoverageTests),
            fix.FixableDiagnosticIds,
            new SelectedDiagnostics(diagnostics),
            CancellationToken.None);
        var action = await provider.GetFixAsync(context);
        if (action is null)
        {
            return;
        }

        var operations = await action.GetOperationsAsync(CancellationToken.None);
        foreach (var operation in operations)
        {
            if (operation is not ApplyChangesOperation apply)
            {
                continue;
            }

            var changed = apply.ChangedSolution.GetDocument(document.Id)!;
            await Assert.That((await changed.GetTextAsync()).ToString()).IsEqualTo(Source);
        }
    }

    /// <summary>A code fix provider that offers nothing, used only to identify the fix.</summary>
    private sealed class NoOpFix : CodeFixProvider
    {
        /// <inheritdoc/>
        public override ImmutableArray<string> FixableDiagnosticIds => ["TEST001"];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override Task RegisterCodeFixesAsync(CodeFixContext context) => Task.CompletedTask;
    }

    /// <summary>Supplies the selected diagnostics to Fix All.</summary>
    /// <param name="diagnostics">The diagnostics for the test document.</param>
    private sealed class SelectedDiagnostics(ImmutableArray<Diagnostic> diagnostics) : FixAllContext.DiagnosticProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(Document document, CancellationToken cancellationToken) =>
            Task.FromResult<IEnumerable<Diagnostic>>(diagnostics);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(Project project, CancellationToken cancellationToken) =>
            Task.FromResult<IEnumerable<Diagnostic>>([]);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(Project project, CancellationToken cancellationToken) =>
            Task.FromResult<IEnumerable<Diagnostic>>(diagnostics);
    }
}
