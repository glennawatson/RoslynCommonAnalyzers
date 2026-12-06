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
    /// <summary>The source of the single test document.</summary>
    private const string Source = "class C { }";

    /// <summary>The test document's file name.</summary>
    private const string FileName = "Test.cs";

    /// <summary>The diagnostic id the test fix claims.</summary>
    private const string RuleId = "TEST001";

    /// <summary>The Fix All action title.</summary>
    private const string Title = "Fix documents";

    /// <summary>Verifies Fix All offers no action when the document has no diagnostics.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DocumentWithoutDiagnosticsOffersNoActionAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("EmptyFixAll", LanguageNames.CSharp).AddDocument(FileName, Source);
        var context = CreateContext(document, FixAllScope.Document, nameof(DocumentDiagnosticFixAllProviderCoverageTests), new NoDiagnostics());

        await Assert.That(await CreateProvider().GetFixAsync(context)).IsNull();
    }

    /// <summary>Verifies a custom scope, which the provider does not handle, offers no action.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CustomScopeOffersNoActionAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("CustomFixAll", LanguageNames.CSharp).AddDocument(FileName, Source);
        var context = CreateContext(document, FixAllScope.Custom, null, new OneDiagnostic(await CreateDiagnosticAsync(document)));

        await Assert.That(await CreateProvider().GetFixAsync(context)).IsNull();
    }

    /// <summary>Verifies the action falls back to the title as its equivalence key when Fix All supplies none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingEquivalenceKeyFallsBackToTitleAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("KeyFixAll", LanguageNames.CSharp).AddDocument(FileName, Source);
        var context = CreateContext(document, FixAllScope.Document, null, new OneDiagnostic(await CreateDiagnosticAsync(document)));

        var action = await CreateProvider().GetFixAsync(context);

        await Assert.That(action!.EquivalenceKey).IsEqualTo(Title);
    }

    /// <summary>Creates the provider under test with a fix that changes nothing.</summary>
    /// <returns>The provider.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DocumentDiagnosticFixAllProvider CreateProvider() =>
        new(Title, static (solution, _, _, _) => Task.FromResult(solution));

    /// <summary>Creates a Fix All context for the test fix.</summary>
    /// <param name="document">The document Fix All starts from.</param>
    /// <param name="scope">The Fix All scope.</param>
    /// <param name="equivalenceKey">The equivalence key, or <see langword="null"/> for none.</param>
    /// <param name="diagnostics">The diagnostics Fix All sees.</param>
    /// <returns>The context.</returns>
    private static FixAllContext CreateContext(Document document, FixAllScope scope, string? equivalenceKey, FixAllContext.DiagnosticProvider diagnostics)
    {
        var fix = new NoOpFix();
        return new(document, fix, scope, equivalenceKey, fix.FixableDiagnosticIds, diagnostics, CancellationToken.None);
    }

    /// <summary>Creates one diagnostic on the document's first keyword.</summary>
    /// <param name="document">The document to report on.</param>
    /// <returns>The diagnostic.</returns>
    private static async Task<Diagnostic> CreateDiagnosticAsync(Document document)
    {
        var tree = (await document.GetSyntaxTreeAsync())!;
        var descriptor = new DiagnosticDescriptor(RuleId, "Test", "Test", "Test", DiagnosticSeverity.Warning, isEnabledByDefault: true);
        return Diagnostic.Create(descriptor, Location.Create(tree, new(0, "class".Length)));
    }

    /// <summary>A code fix provider that offers nothing, used only to identify the fix.</summary>
    private sealed class NoOpFix : CodeFixProvider
    {
        /// <inheritdoc/>
        public override ImmutableArray<string> FixableDiagnosticIds => [RuleId];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override Task RegisterCodeFixesAsync(CodeFixContext context) => Task.CompletedTask;
    }

    /// <summary>Supplies one diagnostic for every document to Fix All.</summary>
    /// <param name="diagnostic">The diagnostic to supply.</param>
    private sealed class OneDiagnostic(Diagnostic diagnostic) : FixAllContext.DiagnosticProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(Document document, CancellationToken cancellationToken) =>
            Task.FromResult<IEnumerable<Diagnostic>>([diagnostic]);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(Project project, CancellationToken cancellationToken) =>
            Task.FromResult<IEnumerable<Diagnostic>>([]);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(Project project, CancellationToken cancellationToken) =>
            Task.FromResult<IEnumerable<Diagnostic>>([diagnostic]);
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
