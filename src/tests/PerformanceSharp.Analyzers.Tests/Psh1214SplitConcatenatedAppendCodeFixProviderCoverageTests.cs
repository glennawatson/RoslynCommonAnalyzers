// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1214SplitConcatenatedAppendCodeFixProvider"/> targets and direct application.</summary>
public class Psh1214SplitConcatenatedAppendCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not a binary expression registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonBinaryTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1214SplitConcatenatedAppendCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies concatenations that are not the single argument of an Append call register nothing and edit nothing.</summary>
    /// <param name="expression">The expression containing the binary target.</param>
    /// <param name="target">The binary expression the diagnostic points at.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("sb.Foo(a + b)", "a + b")]
    [Arguments("sb.Append(a - b)", "a - b")]
    [Arguments("sb.Append(a + b, 1)", "a + b")]
    [Arguments("Append(a + b)", "a + b")]
    [Arguments("Foo(a + b)", "a + b")]
    public async Task OtherShapesAreIgnoredAsync(string expression, string target)
    {
        var source = $"class C {{ void Append(string s) {{ }} void M(System.Text.StringBuilder sb, string a, string b) {{ {expression}; }} }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1214SplitConcatenatedAppendCodeFixProvider>(source, target);
    }

    /// <summary>Verifies applying the fix splits the concatenation into separate Append calls.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplySplitsConcatenationAsync()
    {
        const string Call = "sb.Append(a + b + c)";
        const string Source = $"class C {{ void M(System.Text.StringBuilder sb, string a, string b, string c) {{ {Call}; }} }}";
        using var workspace = new AdhocWorkspace();
        var document = StaleDiagnosticCodeFixRunner.CreateDocument(workspace, Source, new());
        var root = (await document.GetSyntaxRootAsync(CancellationToken.None))!;
        var invocation = (InvocationExpressionSyntax)root.FindNode(new(Source.IndexOf(Call, StringComparison.Ordinal), Call.Length));
        var result = Psh1214SplitConcatenatedAppendCodeFixProvider.Apply(document, root, invocation);
        var text = (await result.GetTextAsync(CancellationToken.None)).ToString();
        await Assert.That(text).IsEqualTo(
            "class C { void M(System.Text.StringBuilder sb, string a, string b, string c) { sb.Append(a).Append(b).Append(c); } }");
    }

    /// <summary>Verifies the fix-all rewrite leaves a node alone when a nested edit has already removed the single concatenated argument.</summary>
    /// <param name="expression">The current node the fix-all pass hands back.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("sb")]
    [Arguments("Append(a + b)")]
    [Arguments("sb.Append(a, b)")]
    [Arguments("sb.Append(a)")]
    [Arguments("sb.Append(a - b)")]
    public async Task CurrentNodeWithoutConcatenatedArgumentIsUnchangedAsync(string expression)
    {
        var current = Microsoft.CodeAnalysis.CSharp.SyntaxFactory.ParseExpression(expression);
        await Assert.That(Psh1214SplitConcatenatedAppendCodeFixProvider.RewriteCurrent(current, depth: 1)).IsSameReferenceAs(current);
    }
}
