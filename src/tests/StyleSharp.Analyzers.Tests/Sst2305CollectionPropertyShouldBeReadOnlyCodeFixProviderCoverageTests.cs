// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.Editing;
using Microsoft.CodeAnalysis.Text;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2305 code fix against diagnostics that do not point at a property with a removable setter.</summary>
public class Sst2305CollectionPropertyShouldBeReadOnlyCodeFixProviderCoverageTests
{
    /// <summary>The source whose property has no setter to remove.</summary>
    private const string SetterlessSource = "class C { public System.Collections.Generic.List<int> P { get; } }";

    /// <summary>The source with a diagnostic on a keyword that is not a property.</summary>
    private const string NonPropertySource = "class C { }";

    /// <summary>Checks the fix registers nothing, edits nothing and rewrites nothing for a stale diagnostic.</summary>
    /// <param name="source">The source text.</param>
    /// <param name="target">The text the diagnostic points at.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(NonPropertySource, "class")]
    [Arguments(SetterlessSource, "P")]
    public async Task StaleDiagnosticIsIgnoredAsync(string source, string target)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("StaleSetter", LanguageNames.CSharp).AddDocument("Test.cs", source);
        var root = (await document.GetSyntaxRootAsync())!;
        var descriptor = new DiagnosticDescriptor("SST2305", "Test", "Test", "Test", DiagnosticSeverity.Info, true);
        var span = new TextSpan(source.IndexOf(target, StringComparison.Ordinal), target.Length);
        var diagnostic = Diagnostic.Create(descriptor, Location.Create(root.SyntaxTree, span));
        var provider = Activator.CreateInstance<Sst2305CollectionPropertyShouldBeReadOnlyCodeFixProvider>()!;
        var actions = new List<CodeAction>();
        await provider.RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions).IsEmpty();
        var editor = await DocumentEditor.CreateAsync(document);
        await Sst2305CollectionPropertyShouldBeReadOnlyCodeFixProvider.RegisterEditsAsync(editor, diagnostic, CancellationToken.None);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(source);
        await Assert.That(Sst2305CollectionPropertyShouldBeReadOnlyCodeFixProvider.TryRewrite(root, diagnostic)).IsNull();
    }
}
