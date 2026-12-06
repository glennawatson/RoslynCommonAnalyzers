// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Composition.Hosting;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Formatting;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers operand grouping in the is-null-pattern code fix.</summary>
public class Sst1149PreferIsNullPatternCodeFixProviderCoverageTests
{
    /// <summary>Verifies an operand that is not safe beside <c>is</c> is parenthesised.</summary>
    /// <param name="comparison">The comparison text.</param>
    /// <param name="expected">The expected rewritten text.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("x as string == null", "(x as string) is null")]
    [Arguments("x as string != null", "(x as string) is not null")]
    [Arguments("x == null", "x is null")]
    public async Task OperandIsParenthesisedWhenNeededAsync(string comparison, string expected)
    {
        using var workspace = new AdhocWorkspace();
        var source = $"class C {{ bool M(object x) => {comparison}; }}";
        var document = workspace.AddProject("IsNullApply", LanguageNames.CSharp).AddDocument("Test.cs", source);
        var root = (await document.GetSyntaxRootAsync())!;
        var binary = FindComparison(root);
        var changed = Sst1149PreferIsNullPatternCodeFixProvider.Apply(document, root, binary);

        // The fix leaves token spacing to the formatter that runs when the action is applied.
        var formatted = await Formatter.FormatAsync(changed);
        var text = (await formatted.GetSyntaxRootAsync())!.ToFullString();
        await Assert.That(text.Contains($"=> {expected};", StringComparison.Ordinal)).IsTrue();
    }

    /// <summary>Verifies fix-all preserves the document when a stale diagnostic no longer points at a binary expression.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FixAllWithStaleDiagnosticPreservesDocumentAsync()
    {
        using var workspace = new AdhocWorkspace();
        const string Source = "class C { }";
        var document = workspace.AddProject(nameof(FixAllWithStaleDiagnosticPreservesDocumentAsync), LanguageNames.CSharp).AddDocument("Stale.cs", Source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, "SST1149", "class C");
        using var container = new ContainerConfiguration().WithPart<Sst1149PreferIsNullPatternCodeFixProvider>().CreateContainer();
        var provider = container.GetExport<CodeFixProvider>();
        var context = new FixAllContext(
            document,
            provider,
            FixAllScope.Document,
            nameof(Sst1149PreferIsNullPatternCodeFixProvider),
            provider.FixableDiagnosticIds,
            new SingleDocumentDiagnostics([diagnostic]),
            CancellationToken.None);
        var action = await provider.GetFixAllProvider()!.GetFixAsync(context);
        var operations = await action!.GetOperationsAsync(CancellationToken.None);
        var changed = operations.OfType<ApplyChangesOperation>().Single().ChangedSolution.GetDocument(document.Id)!;
        await Assert.That((await changed.GetTextAsync()).ToString()).IsEqualTo(Source);
    }

    /// <summary>Finds the outermost equality comparison in the tree.</summary>
    /// <param name="root">The syntax root.</param>
    /// <returns>The first equality or inequality expression.</returns>
    /// <exception cref="InvalidOperationException">The tree has no equality or inequality expression.</exception>
    private static BinaryExpressionSyntax FindComparison(SyntaxNode root)
    {
        foreach (var node in root.DescendantNodes())
        {
            if (node is BinaryExpressionSyntax binary && (binary.IsKind(SyntaxKind.EqualsExpression) || binary.IsKind(SyntaxKind.NotEqualsExpression)))
            {
                return binary;
            }
        }

        throw new InvalidOperationException("No comparison found.");
    }

    /// <summary>Supplies a fixed set of document diagnostics to a Fix All run.</summary>
    /// <param name="diagnostics">The diagnostics for the document.</param>
    private sealed class SingleDocumentDiagnostics(ImmutableArray<Diagnostic> diagnostics) : FixAllContext.DiagnosticProvider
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
