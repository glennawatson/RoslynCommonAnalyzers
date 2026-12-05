// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the document-level Fix All provider when no document has diagnostics.</summary>
public class DocumentDiagnosticFixAllProviderCoverageTests
{
    /// <summary>Verifies Fix All offers no action when the document has no diagnostics.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DocumentWithoutDiagnosticsOffersNoActionAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("EmptyFixAll", LanguageNames.CSharp).AddDocument("Test.cs", "class C { }");
        var fix = new NoOpFix();
        var provider = new DocumentDiagnosticFixAllProvider("Fix documents", static (solution, _, _, _) => Task.FromResult(solution));
        var context = new FixAllContext(
            document,
            fix,
            FixAllScope.Document,
            nameof(DocumentDiagnosticFixAllProviderCoverageTests),
            fix.FixableDiagnosticIds,
            new NoDiagnostics(),
            CancellationToken.None);
        await Assert.That(await provider.GetFixAsync(context)).IsNull();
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
