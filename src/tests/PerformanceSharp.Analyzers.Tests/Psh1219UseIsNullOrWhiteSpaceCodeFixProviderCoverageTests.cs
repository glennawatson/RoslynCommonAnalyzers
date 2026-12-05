// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1219UseIsNullOrWhiteSpaceCodeFixProvider"/> targets and direct application.</summary>
public class Psh1219UseIsNullOrWhiteSpaceCodeFixProviderCoverageTests
{
    /// <summary>The equality comparison text the diagnostic span covers.</summary>
    private const string ComparisonTarget = "a == b";

    /// <summary>Verifies a target that is not an expression registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonExpressionTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1219UseIsNullOrWhiteSpaceCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an expression that is not a blank test registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonBlankTestIsIgnoredAsync()
    {
        const string Source = "class C { bool M(string a, string b) => a == b; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1219UseIsNullOrWhiteSpaceCodeFixProvider>(Source, ComparisonTarget);
    }

    /// <summary>Verifies applying the fix to an expression that is not a blank test returns the document unchanged.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplyToNonBlankTestReturnsDocumentAsync()
    {
        const string Source = "class C { bool M(string a, string b) => a == b; }";
        using var workspace = new AdhocWorkspace();
        var document = StaleDiagnosticCodeFixRunner.CreateDocument(workspace, Source, new());
        var root = (await document.GetSyntaxRootAsync(CancellationToken.None))!;
        var test = (ExpressionSyntax)root.FindNode(new(Source.IndexOf(ComparisonTarget, StringComparison.Ordinal), ComparisonTarget.Length));
        var result = Psh1219UseIsNullOrWhiteSpaceCodeFixProvider.Apply(document, root, test);
        await Assert.That(result).IsSameReferenceAs(document);
    }

    /// <summary>Verifies applying the fix to a blank test rewrites it to IsNullOrWhiteSpace.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplyRewritesBlankTestAsync()
    {
        const string Test = "string.IsNullOrEmpty(s.Trim())";
        const string Source = $"class C {{ bool M(string s) => {Test}; }}";
        using var workspace = new AdhocWorkspace();
        var document = StaleDiagnosticCodeFixRunner.CreateDocument(workspace, Source, new());
        var root = (await document.GetSyntaxRootAsync(CancellationToken.None))!;
        var test = (ExpressionSyntax)root.FindNode(new(Source.IndexOf(Test, StringComparison.Ordinal), Test.Length));
        var result = Psh1219UseIsNullOrWhiteSpaceCodeFixProvider.Apply(document, root, test);
        var text = (await result.GetTextAsync(CancellationToken.None)).ToString();
        await Assert.That(text).IsEqualTo("class C { bool M(string s) => string.IsNullOrWhiteSpace(s); }");
    }
}
