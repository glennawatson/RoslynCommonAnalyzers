// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for how <see cref="CollectionExpressionBuilderCodeFixProvider"/> rewrites the statements around a builder sequence.</summary>
public class CollectionExpressionBuilderCodeFixProviderCoverageTests
{
    /// <summary>Verifies statements before the builder local are kept.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StatementsBeforeTheBuilderAreKeptAsync()
    {
        var text = await ApplyAsync("class C { int[] M() { Before(); var b = F.GetInstance(); b.Add(1); return b.ToArray(); } }");

        await Assert.That(text).Contains("Before();");
        await Assert.That(text).Contains("return [1];");
        await Assert.That(text).DoesNotContain("b.Add");
    }

    /// <summary>Verifies statements after the builder return are kept.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StatementsAfterTheBuilderAreKeptAsync()
    {
        var text = await ApplyAsync("class C { int[] M() { var b = F.GetInstance(); b.Add(1); return b.ToArray(); After(); } }");

        await Assert.That(text).Contains("After();");
        await Assert.That(text).Contains("return [1];");
        await Assert.That(text).DoesNotContain("b.Add");
    }

    /// <summary>Verifies a builder local that is not directly in a block leaves the document unchanged.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task BuilderLocalOutsideABlockLeavesTheDocumentUnchangedAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("Builder", LanguageNames.CSharp).AddDocument(
            "Test.cs",
            "class C { int[] M(int x) { switch (x) { case 1: var b = F.GetInstance(); b.Add(1); return b.ToArray(); } return null; } }");
        var root = (await document.GetSyntaxRootAsync())!;
        var local = FindLocal(root);

        var updated = CollectionExpressionBuilderCodeFixProvider.Apply(document, root, local);

        await Assert.That(updated).IsSameReferenceAs(document);
    }

    /// <summary>Applies the fix to the first local declaration in the source and returns the new text.</summary>
    /// <param name="source">The source text.</param>
    /// <returns>The rewritten document text.</returns>
    private static async Task<string> ApplyAsync(string source)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("Builder", LanguageNames.CSharp).AddDocument("Test.cs", source);
        var root = (await document.GetSyntaxRootAsync())!;

        var updated = CollectionExpressionBuilderCodeFixProvider.Apply(document, root, FindLocal(root));

        return (await updated.GetSyntaxRootAsync())!.ToFullString();
    }

    /// <summary>Finds the first local declaration statement in a tree.</summary>
    /// <param name="root">The syntax root.</param>
    /// <returns>The first local declaration statement.</returns>
    /// <exception cref="InvalidOperationException">The tree has no local declaration statement.</exception>
    private static LocalDeclarationStatementSyntax FindLocal(SyntaxNode root)
    {
        foreach (var node in root.DescendantNodes())
        {
            if (node is LocalDeclarationStatementSyntax local)
            {
                return local;
            }
        }

        throw new InvalidOperationException("The source has no local declaration.");
    }
}
