// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.Editing;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for stale diagnostics in <see cref="Sst2416SignedRemainderTestCodeFixProvider"/>.</summary>
public class Sst2416SignedRemainderTestCodeFixProviderCoverageTests
{
    /// <summary>The synthetic diagnostic id used to exercise the provider.</summary>
    private const string DiagnosticId = "SST2416";

    /// <summary>Verifies a diagnostic that sits outside any binary expression registers no fix and changes nothing in a batch.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DiagnosticOutsideABinaryExpressionIsNotFixedAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("Remainder", LanguageNames.CSharp)
            .WithMetadataReferences(RuntimeMetadataReferences.Platform)
            .AddDocument("Test.cs", "class C { }");
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, DiagnosticId, "class");
        var actions = new List<CodeAction>();
        var provider = Activator.CreateInstance<Sst2416SignedRemainderTestCodeFixProvider>()!;

        await provider.RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<Sst2416SignedRemainderTestCodeFixProvider>(editor, diagnostic, CancellationToken.None);

        await Assert.That(actions.Count).IsEqualTo(0);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(root.ToFullString());
    }
}
