// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the asynchronous batch Fix All provider when a document has no diagnostics.</summary>
public class AsyncBatchEditFixAllProviderCoverageTests
{
    /// <summary>The document name used by the workspace fixture.</summary>
    private const string DocumentName = "Test.cs";

    /// <summary>The source of the fixture document.</summary>
    private const string Source = "class C { }";

    /// <summary>Verifies Fix All leaves a document unchanged when it has no diagnostics to fix.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DocumentWithoutDiagnosticsIsUnchangedAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("EmptyFixAll", LanguageNames.CSharp).AddDocument(DocumentName, Source);
        var fix = new NoOpFix();
        var provider = new AsyncBatchEditFixAllProvider(static (_, _, _) => Task.CompletedTask);
        var context = new FixAllContext(
            document,
            fix,
            FixAllScope.Document,
            nameof(AsyncBatchEditFixAllProviderCoverageTests),
            fix.FixableDiagnosticIds,
            new NoDiagnostics(),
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

    /// <summary>Supplies no diagnostics to Fix All.</summary>
    private sealed class NoDiagnostics : FixAllContext.DiagnosticProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(Document document, CancellationToken cancellationToken) =>
            Task.FromResult<IEnumerable<Diagnostic>>([]);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(Project project, CancellationToken cancellationToken) =>
            Task.FromResult<IEnumerable<Diagnostic>>([]);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(Project project, CancellationToken cancellationToken) =>
            GetProjectDiagnosticsAsync(project, cancellationToken);
    }
}
