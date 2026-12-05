// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1215UseConcatOverEmptyJoinCodeFixProvider"/> targets and direct application.</summary>
public class Psh1215UseConcatOverEmptyJoinCodeFixProviderCoverageTests
{
    /// <summary>The non-Join call text the diagnostic span covers.</summary>
    private const string CallTarget = "Foo(1)";

    /// <summary>Verifies a target that is not an invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1215UseConcatOverEmptyJoinCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation that is not an empty-separator Join registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonJoinInvocationIsIgnoredAsync()
    {
        const string Source = "class C { void M() { Foo(1); } void Foo(int x) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1215UseConcatOverEmptyJoinCodeFixProvider>(Source, CallTarget);
    }

    /// <summary>Verifies applying the fix to an invocation that is not a candidate returns the document unchanged.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplyToNonCandidateReturnsDocumentAsync()
    {
        const string Source = "class C { void M() { Foo(1); } void Foo(int x) { } }";
        using var workspace = new AdhocWorkspace();
        var document = StaleDiagnosticCodeFixRunner.CreateDocument(workspace, Source, new());
        var root = (await document.GetSyntaxRootAsync(CancellationToken.None))!;
        var invocation = (InvocationExpressionSyntax)root.FindNode(new(Source.IndexOf(CallTarget, StringComparison.Ordinal), CallTarget.Length));
        var result = Psh1215UseConcatOverEmptyJoinCodeFixProvider.Apply(document, root, invocation);
        await Assert.That(result).IsSameReferenceAs(document);
    }

    /// <summary>Verifies applying the fix to an empty-separator Join renames it to Concat and drops the separator.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplyRewritesJoinToConcatAsync()
    {
        const string Call = "string.Join(\"\", xs)";
        const string Source = $"class C {{ string M(string[] xs) => {Call}; }}";
        using var workspace = new AdhocWorkspace();
        var document = StaleDiagnosticCodeFixRunner.CreateDocument(workspace, Source, new());
        var root = (await document.GetSyntaxRootAsync(CancellationToken.None))!;
        var invocation = (InvocationExpressionSyntax)root.FindNode(new(Source.IndexOf(Call, StringComparison.Ordinal), Call.Length));
        var result = Psh1215UseConcatOverEmptyJoinCodeFixProvider.Apply(document, root, invocation);
        var text = (await result.GetTextAsync(CancellationToken.None)).ToString();
        await Assert.That(text).IsEqualTo("class C { string M(string[] xs) => string.Concat(xs); }");
    }
}
