// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Editing;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic and shifted-index paths of the free-standing-block code fix.</summary>
public class Sst1138FreeStandingBlockCodeFixProviderCoverageTests
{
    /// <summary>The identifier of the rule the code fix handles.</summary>
    private const string RuleId = "SST1138";

    /// <summary>Verifies shapes that are not a free-standing block offer no fix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("class C { int x; }", "int x")]
    [Arguments("class C { void M() { } }", "{ }")]
    public async Task StaleShapeOffersNoEditAsync(string source, string target)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("FreeBlockStale", LanguageNames.CSharp).AddDocument("Test.cs", source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, RuleId, target);
        var editor = await DocumentEditor.CreateAsync(document);
        Sst1138FreeStandingBlockCodeFixProvider.RegisterBatchEdits(editor, diagnostic);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(source);
    }

    /// <summary>Verifies a second block whose position moved after the first was spliced is left in place.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="first">The text of the first free-standing block.</param>
    /// <param name="second">The text of the second free-standing block.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("class C { void M() { { A(); B(); } { C(); } } }", "{ A(); B(); }", "{ C(); }")]
    [Arguments("class C { void M() { { } { C(); } } }", "{ }", "{ C(); }")]
    public async Task ShiftedSecondBlockIsLeftAloneAsync(string source, string first, string second)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("FreeBlockShift", LanguageNames.CSharp).AddDocument("Test.cs", source);
        var root = (await document.GetSyntaxRootAsync())!;
        var editor = await DocumentEditor.CreateAsync(document);
        Sst1138FreeStandingBlockCodeFixProvider.RegisterBatchEdits(editor, LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, RuleId, first));
        Sst1138FreeStandingBlockCodeFixProvider.RegisterBatchEdits(editor, LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, RuleId, second));
        var changed = editor.GetChangedRoot().ToFullString();
        await Assert.That(changed.Contains("C();", StringComparison.Ordinal)).IsTrue();
    }
}
