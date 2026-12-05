// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Editing;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic paths of the tuple-element-name code fix.</summary>
public class Sst1142TupleElementNameCodeFixProviderCoverageTests
{
    /// <summary>Verifies shapes that are not a member access on an identifier produce no edit.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("class C { int M() => qq; }", "qq")]
    [Arguments("class C { int xx; }", "xx")]
    [Arguments("class C { int M(C c) => c.xx; int xx; }", "c.xx")]
    public async Task StaleShapeProducesNoEditAsync(string source, string target)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("TupleNameStale", LanguageNames.CSharp).AddDocument("Test.cs", source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, "SST1142", target);
        var editor = await DocumentEditor.CreateAsync(document);
        await Sst1142TupleElementNameCodeFixProvider.RegisterEditsAsync(editor, diagnostic, CancellationToken.None);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(source);
    }
}
