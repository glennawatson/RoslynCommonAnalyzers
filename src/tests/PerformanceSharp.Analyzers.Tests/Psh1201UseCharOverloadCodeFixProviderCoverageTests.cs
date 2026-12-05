// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1201UseCharOverloadCodeFixProvider"/> literal placement.</summary>
public class Psh1201UseCharOverloadCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not a single-character literal registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonLiteralTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1201UseCharOverloadCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a single-character literal outside an argument list registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LiteralOutsideArgumentIsIgnoredAsync()
    {
        const string Source = "class C { string F = \"a\"; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1201UseCharOverloadCodeFixProvider>(Source, "\"a\"");
    }

    /// <summary>Verifies applying the fix to a literal inside an argument list rewrites it to a char.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplyRewritesArgumentLiteralAsync()
    {
        const string Source = "class C { bool M(string s) => s.Contains(\"a\"); }";
        using var workspace = new AdhocWorkspace();
        var document = StaleDiagnosticCodeFixRunner.CreateDocument(workspace, Source, new());
        var root = (await document.GetSyntaxRootAsync(CancellationToken.None))!;
        var literal = (LiteralExpressionSyntax)root.FindNode(new(Source.IndexOf("\"a\"", StringComparison.Ordinal), "\"a\"".Length), getInnermostNodeForTie: true);
        var result = Psh1201UseCharOverloadCodeFixProvider.Apply(document, root, literal);
        var text = (await result.GetTextAsync(CancellationToken.None)).ToString();
        await Assert.That(text).IsEqualTo("class C { bool M(string s) => s.Contains('a'); }");
    }

    /// <summary>Verifies applying the fix to a literal outside an argument list returns the document unchanged.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplyToLiteralOutsideArgumentReturnsDocumentAsync()
    {
        const string Source = "class C { string F = \"a\"; }";
        using var workspace = new AdhocWorkspace();
        var document = StaleDiagnosticCodeFixRunner.CreateDocument(workspace, Source, new());
        var root = (await document.GetSyntaxRootAsync(CancellationToken.None))!;
        var literal = (LiteralExpressionSyntax)root.FindNode(new(Source.IndexOf("\"a\"", StringComparison.Ordinal), "\"a\"".Length));
        var result = Psh1201UseCharOverloadCodeFixProvider.Apply(document, root, literal);
        await Assert.That(result).IsSameReferenceAs(document);
    }
}
