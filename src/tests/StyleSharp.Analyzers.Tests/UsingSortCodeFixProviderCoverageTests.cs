// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.CodeActions;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths and comparer edge cases of the using-sort code fix.</summary>
public class UsingSortCodeFixProviderCoverageTests
{
    /// <summary>Verifies diagnostics outside a using directive, or among directives, offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("class C { int x; }", "int x")]
    [Arguments("#define A\nusing System.Text;\n#if A\nusing System;\n#endif\nclass C { }", "using System.Text;")]
    public async Task UnsortableContainerOffersNoFixAsync(string source, string target)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("UsingSortStale", LanguageNames.CSharp).AddDocument("Test.cs", source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, "SST1208", target);
        var actions = new List<CodeAction>();
        var provider = Activator.CreateInstance<UsingSortCodeFixProvider>()!;
        await provider.RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions.Count).IsEqualTo(0);
    }

    /// <summary>Verifies the private comparer orders identical, missing and ordinary directives.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ComparerHandlesIdenticalAndMissingDirectivesAsync()
    {
        var comparerType = typeof(UsingSortCodeFixProvider).GetNestedType("UsingDirectiveComparer", BindingFlags.NonPublic)!;
        var comparer = (IComparer<UsingDirectiveSyntax>)Activator.CreateInstance(comparerType, nonPublic: true)!;
        var unit = SyntaxFactory.ParseCompilationUnit("using A;\nusing B;\n");
        var first = unit.Usings[0];
        var second = unit.Usings[1];

        await Assert.That(comparer.Compare(first, first)).IsEqualTo(0);
        await Assert.That(comparer.Compare(null!, first)).IsLessThan(0);
        await Assert.That(comparer.Compare(first, null!)).IsGreaterThan(0);
        await Assert.That(comparer.Compare(first, second)).IsLessThan(0);
    }
}
