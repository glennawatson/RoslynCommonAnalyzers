// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the nullable cleanup fix when the reported null-forgiving operator is gone.</summary>
public class NullableSyntaxCleanupCodeFixProviderCoverageTests
{
    /// <summary>Verifies applying the null-forgiving fix to a node that is not inside such an operator leaves the document alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StaleNullForgivingDiagnosticLeavesDocumentAloneAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = Batch05StaleDiagnosticHarness.CreateDocument(workspace, "class C { }");
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, "SST2209", "class C");

        var changed = await NullableSyntaxCleanupCodeFixProvider.ApplyAsync(document, root, diagnostic, CancellationToken.None);

        await Assert.That(changed).IsSameReferenceAs(document);
    }
}
