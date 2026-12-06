// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Composition.Hosting;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Editing;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2271 code fix when the reported type cannot be spelled out or is not a type.</summary>
public class Sst2271VarStyleCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier handled by the code fix.</summary>
    private const string DiagnosticId = "SST2271";

    /// <summary>Verifies the fix declines a diagnostic that is not on a type, and a var whose inferred type has no name.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M() { var x = new { A = 1 }; } }", "var")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2271VarStyleCodeFixProvider>(DiagnosticId, source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2271VarStyleCodeFixProvider>(DiagnosticId, source, target);
    }

    /// <summary>Verifies a file-local type from another file is declined because its rendered name cannot re-bind in the caller's file.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnrebindableFileLocalTypeIsDeclinedAsync()
    {
        using var workspace = new AdhocWorkspace();
        var project = workspace.AddProject(nameof(UnrebindableFileLocalTypeIsDeclinedAsync), LanguageNames.CSharp)
            .WithMetadataReferences(RuntimeMetadataReferences.Platform);
        project = project.AddDocument("Other.cs", "file class Secret { } class Helper { public static Secret Make() => null!; }").Project;
        const string CallerSource = "class C { void M() { var x = Helper.Make(); } }";
        var document = project.AddDocument("Caller.cs", CallerSource);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, DiagnosticId, "var");
        using var container = new ContainerConfiguration().WithPart<Sst2271VarStyleCodeFixProvider>().CreateContainer();
        var provider = container.GetExport<CodeFixProvider>();
        var actions = new List<CodeAction>();
        await provider.RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions).IsEmpty();
        var editor = await DocumentEditor.CreateAsync(document);
        BatchEditRegistration.Register<Sst2271VarStyleCodeFixProvider>(editor, diagnostic, CancellationToken.None);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(CallerSource);
    }
}
