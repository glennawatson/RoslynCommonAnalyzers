// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1204EmptyStringComparisonCodeFixProvider"/> targets and parenthesization.</summary>
public class Psh1204EmptyStringComparisonCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not a binary expression registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonBinaryTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1204EmptyStringComparisonCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a comparison that does not involve the empty string registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ComparisonWithoutEmptyStringIsIgnoredAsync()
    {
        const string Source = "class C { bool M(string a, string b) => a == b; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1204EmptyStringComparisonCodeFixProvider>(Source, "a == b");
    }

    /// <summary>Verifies applying the fix to an empty-string comparison rewrites it to the pattern style.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplyRewritesEmptyComparisonAsync()
    {
        const string Source = "class C { bool M(string s) => s == \"\"; }";
        const string Target = "s == \"\"";
        using var workspace = new AdhocWorkspace();
        var document = StaleDiagnosticCodeFixRunner.CreateDocument(workspace, Source, new());
        var root = (await document.GetSyntaxRootAsync(CancellationToken.None))!;
        var binary = (BinaryExpressionSyntax)root.FindNode(new(Source.IndexOf(Target, StringComparison.Ordinal), Target.Length));
        var result = Psh1204EmptyStringComparisonCodeFixProvider.Apply(document, root, binary);
        var text = (await result.GetTextAsync(CancellationToken.None)).ToString();
        await Assert.That(text).IsEqualTo("class C { bool M(string s) => s is { Length: 0 }; }");
    }

    /// <summary>Verifies applying the fix to a comparison that is not against the empty string returns the document unchanged.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplyToOtherComparisonReturnsDocumentAsync()
    {
        const string Source = "class C { bool M(string a, string b) => a == b; }";
        const string Target = "a == b";
        using var workspace = new AdhocWorkspace();
        var document = StaleDiagnosticCodeFixRunner.CreateDocument(workspace, Source, new());
        var root = (await document.GetSyntaxRootAsync(CancellationToken.None))!;
        var binary = (BinaryExpressionSyntax)root.FindNode(new(Source.IndexOf(Target, StringComparison.Ordinal), Target.Length));
        var result = Psh1204EmptyStringComparisonCodeFixProvider.Apply(document, root, binary);
        await Assert.That(result).IsSameReferenceAs(document);
    }

    /// <summary>Verifies comparisons nested in other expressions are fixed whatever their parent.</summary>
    /// <param name="expression">The expression containing the comparison.</param>
    /// <param name="expected">The expression the fix is expected to produce.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("b && s == \"\"", "b && (s is { Length: 0 })")]
    [Arguments("(s == \"\")", "(s is { Length: 0 })")]
    public async Task NestedComparisonIsFixedAsync(string expression, string expected)
    {
        var source = $"class C {{ bool M(string s, bool b) => {expression}; }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1204EmptyStringComparisonCodeFixProvider>(source, "s == \"\"");
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: the default empty-string style is assumed to be the pattern style when the diagnostic carries no properties.
        await Assert.That(results[0]).IsEqualTo($"class C {{ bool M(string s, bool b) => {expected}; }}");
    }

    /// <summary>Verifies a comparison on the right of an assignment is fixed without parentheses.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AssignedComparisonIsFixedAsync()
    {
        const string Source = "class C { bool F; void M(string s) { F = s == \"\"; } }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1204EmptyStringComparisonCodeFixProvider>(Source, "s == \"\"");
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: the default empty-string style is assumed to be the pattern style when the diagnostic carries no properties.
        await Assert.That(results[0]).IsEqualTo("class C { bool F; void M(string s) { F = s is { Length: 0 }; } }");
    }
}
