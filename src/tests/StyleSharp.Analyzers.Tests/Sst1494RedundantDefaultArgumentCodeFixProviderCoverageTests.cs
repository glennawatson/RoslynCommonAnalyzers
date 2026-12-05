// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.Editing;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1494 code fix when omitting the argument would change which method the call binds to.</summary>
public class Sst1494RedundantDefaultArgumentCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on an argument, or whose omission would rebind the call.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M(int a, int b = 1) { } void M(int a) { } void N() { M(1, 7); } }", "7")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        using var workspace = new AdhocWorkspace();
        var document = Batch05StaleDiagnosticHarness.CreateDocument(workspace, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, "SST1494", target);
        var actions = new List<CodeAction>();

        var provider = Activator.CreateInstance<Sst1494RedundantDefaultArgumentCodeFixProvider>()!;
        await provider.RegisterCodeFixesAsync(
            new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<Sst1494RedundantDefaultArgumentCodeFixProvider>(editor, diagnostic, CancellationToken.None);

        await Assert.That(actions.Count).IsEqualTo(0);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(root.ToFullString());
    }
}
