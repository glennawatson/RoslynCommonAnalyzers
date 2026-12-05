// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Editing;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the value-syntax fix when a diagnostic no longer sits on the shape its rule reports.</summary>
public class ModernSyntaxValueCodeFixProviderCoverageTests
{
    /// <summary>Verifies each rule's fix declines a diagnostic placed on a declaration instead of the reported shape.</summary>
    /// <param name="id">The diagnostic identifier.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("SST2220")]
    [Arguments("SST2221")]
    [Arguments("SST2222")]
    [Arguments("SST2223")]
    [Arguments("SST2224")]
    [Arguments("SST2225")]
    [Arguments("SST2226")]
    [Arguments("SST2227")]
    [Arguments("SST2228")]
    [Arguments("SST2231")]
    [Arguments("SST2232")]
    public async Task DiagnosticOffTheReportedShapeIsDeclinedAsync(string id)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationAsync<ModernSyntaxValueCodeFixProvider>(id, "class C { }", "class C");

        using var workspace = new AdhocWorkspace();
        var document = Batch05StaleDiagnosticHarness.CreateDocument(workspace, "class C { }");
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, id, "class C");

        var changed = ModernSyntaxValueCodeFixProvider.Apply(document, root, diagnostic);

        await Assert.That(changed).IsSameReferenceAs(document);

        var editor = await DocumentEditor.CreateAsync(document);
        ModernSyntaxValueCodeFixProvider.RegisterBatchEdits(editor, diagnostic);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(root.ToFullString());
    }
}
