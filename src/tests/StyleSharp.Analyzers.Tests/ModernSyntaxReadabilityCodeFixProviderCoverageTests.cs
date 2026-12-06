// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Composition.Hosting;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Editing;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the readability fix when a diagnostic no longer sits on the shape its rule reports.</summary>
public class ModernSyntaxReadabilityCodeFixProviderCoverageTests
{
    /// <summary>Verifies each rule's fix declines a diagnostic placed on a declaration instead of the reported shape.</summary>
    /// <param name="id">The diagnostic identifier.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("SST2212")]
    [Arguments("SST2213")]
    [Arguments("SST2214")]
    [Arguments("SST2215")]
    [Arguments("SST2216")]
    [Arguments("SST2217")]
    public Task DiagnosticOffTheReportedShapeIsDeclinedAsync(string id) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<ModernSyntaxReadabilityCodeFixProvider>(id, "class C { }", "class C");

    /// <summary>Verifies the declaration shapes the deconstruction and swap fixes need are checked before they are offered.</summary>
    /// <param name="id">The diagnostic identifier.</param>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("SST2214", "class C { void M(int a, int b) { var t = (a, b); } }", "var t = (a, b);")]
    [Arguments("SST2214", "class C { void M(int a, int b) { var t = (a, b); var x = t.Item1; } }", "var t = (a, b);")]
    [Arguments("SST2215", "class C { void M(int a, int b) { var t = a; a = b; } }", "var t = a;")]
    [Arguments("SST2215", "class C { void M(int a, int b) { var t = M2(); a = b; b = t; } int M2() => 1; }", "var t = M2();")]
    public Task IncompleteLocalPatternIsDeclinedAsync(string id, string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<ModernSyntaxReadabilityCodeFixProvider>(id, source, target);

    /// <summary>Verifies tuple swap is declined when System.ValueTuple is missing or not a struct.</summary>
    /// <param name="valueTupleDeclaration">The optional System.ValueTuple stub declaration.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("")]
    [Arguments("public class ValueTuple<T1, T2> { }")]
    public async Task NonStructValueTupleDeclinesSwapFixAsync(string valueTupleDeclaration)
    {
        var source = $$"""
            namespace System { public class Object { } public struct Int32 { } public struct Void { } {{valueTupleDeclaration}} }
            class C { void M(int a, int b) { var t = a; a = b; b = t; } }
            """;
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject(nameof(NonStructValueTupleDeclinesSwapFixAsync), LanguageNames.CSharp)
            .WithMetadataReferences([])
            .AddDocument("Swap.cs", source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, "SST2215", "var t = a;");
        using var container = new ContainerConfiguration().WithPart<ModernSyntaxReadabilityCodeFixProvider>().CreateContainer();
        var provider = container.GetExport<CodeFixProvider>();
        var actions = new List<CodeAction>();
        await provider.RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));
        await Assert.That(actions).IsEmpty();
        var editor = await DocumentEditor.CreateAsync(document);
        ModernSyntaxReadabilityCodeFixProvider.RegisterBatchEdits(editor, diagnostic);
        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(source);
    }
}
