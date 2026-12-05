// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1420 code fix entry points that the analyzer path does not reach.</summary>
public class Sst1420TrivialAutoPropertyCodeFixProviderCoverageTests
{
    /// <summary>A property that reads and writes one backing field.</summary>
    private const string BackedSource = "class C { int _value; int Value { get { return _value; } set { _value = value; } } }";

    /// <summary>Verifies a diagnostic on a property that is already automatic registers no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AlreadyAutomaticPropertyRegistersNoFixAsync() => Batch05StaleDiagnosticHarness.VerifyNoRegistrationAsync<Sst1420TrivialAutoPropertyCodeFixProvider>(
            "SST1420",
            "class C { int Value { get; set; } }",
            "Value");

    /// <summary>Verifies the property-only overload resolves the backing field and rewrites the property.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task PropertyOnlyOverloadRewritesBackedPropertyAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = Batch05StaleDiagnosticHarness.CreateDocument(workspace, BackedSource);
        var root = (await document.GetSyntaxRootAsync())!;
        var model = (await document.GetSemanticModelAsync())!;
        var property = Batch05StaleDiagnosticHarness.FirstOf<PropertyDeclarationSyntax>(root);

        var changed = await Sst1420TrivialAutoPropertyCodeFixProvider.ApplyAsync(document, root, model, property, CancellationToken.None);

        var text = (await changed.GetSyntaxRootAsync())!.ToFullString();
        await Assert.That(text).DoesNotContain("_value");
    }

    /// <summary>Verifies the property-only overload returns the original document for an automatic property.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task PropertyOnlyOverloadLeavesAutomaticPropertyAloneAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = Batch05StaleDiagnosticHarness.CreateDocument(workspace, "class C { int Value { get; set; } }");
        var root = (await document.GetSyntaxRootAsync())!;
        var model = (await document.GetSemanticModelAsync())!;
        var property = Batch05StaleDiagnosticHarness.FirstOf<PropertyDeclarationSyntax>(root);

        var changed = await Sst1420TrivialAutoPropertyCodeFixProvider.ApplyAsync(document, root, model, property, CancellationToken.None);

        await Assert.That(changed).IsSameReferenceAs(document);
    }

    /// <summary>Verifies the field-name overload returns the original document when the named field is not the backing field.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnknownBackingFieldLeavesDocumentAloneAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = Batch05StaleDiagnosticHarness.CreateDocument(workspace, BackedSource);
        var root = (await document.GetSyntaxRootAsync())!;
        var model = (await document.GetSemanticModelAsync())!;
        var property = Batch05StaleDiagnosticHarness.FirstOf<PropertyDeclarationSyntax>(root);

        var changed = await Sst1420TrivialAutoPropertyCodeFixProvider.ApplyAsync(document, root, model, property, "_missing", CancellationToken.None);

        await Assert.That(changed).IsSameReferenceAs(document);
    }
}
