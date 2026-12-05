// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the rename code fix when the node does not declare a symbol.</summary>
public class NamingRenameCodeFixProviderCoverageTests
{
    /// <summary>Verifies renaming a node that declares nothing returns the solution unchanged.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task NodeWithoutDeclaredSymbolLeavesSolutionUnchangedAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("NamingRename", LanguageNames.CSharp).AddDocument("Test.cs", "class C { int M() => 1; }");
        var root = (await document.GetSyntaxRootAsync())!;
        var literal = root.FindNode(new(root.ToFullString().IndexOf('1'), 1));
        var solution = await NamingRenameCodeFixProvider.RenameAsync(document, literal, "Renamed", CancellationToken.None);
        await Assert.That(solution).IsSameReferenceAs(document.Project.Solution);
    }

    /// <summary>Verifies no rename is offered when the diagnostic carries no new name, or an empty one.</summary>
    /// <param name="hasEmptyName">Whether the diagnostic carries the new-name property with an empty value.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DiagnosticWithoutNewNameIsNotFixedAsync(bool hasEmptyName)
    {
        const string Source = "class C { void M(int Value) { } }";
        const string Target = "int Value";
        var id = NamingRules.ParameterCamelCase.Id;
        return hasEmptyName
            ? Batch05StaleDiagnosticHarness.VerifyNoRegistrationAsync<NamingRenameCodeFixProvider>(id, Source, Target, NamingDiagnostic.NewNameKey, string.Empty)
            : Batch05StaleDiagnosticHarness.VerifyNoRegistrationAsync<NamingRenameCodeFixProvider>(id, Source, Target);
    }

    /// <summary>Verifies a parameter is not offered a rename to a name its method already uses, and is when the name is free.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="expectedActions">How many rename actions are expected.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("class C { void M(int Value) { var value = Value; } }", 0)]
    [Arguments("class C { void M(int Value) { System.Action<int> a = value => { }; } }", 0)]
    [Arguments("class C { void M(int Value) { }  int value; }", 1)]
    [Arguments("class C { void M(int Value) { var other = Value; } }", 1)]
    public async Task ParameterRenameIsNotOfferedWhenTheNameIsTakenAsync(string source, int expectedActions)
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("NamingRenameTaken", LanguageNames.CSharp).AddDocument("Taken.cs", source);
        var root = (await document.GetSyntaxRootAsync())!;
        var parameter = root.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.ParameterSyntax>().First();
        var properties = System.Collections.Immutable.ImmutableDictionary<string, string?>.Empty.Add(NamingDiagnostic.NewNameKey, "value");
        var diagnostic = Diagnostic.Create(NamingRules.ParameterCamelCase, parameter.Identifier.GetLocation(), properties, "Value");
        var actions = new List<Microsoft.CodeAnalysis.CodeActions.CodeAction>();

        using var container = new System.Composition.Hosting.ContainerConfiguration().WithPart<NamingRenameCodeFixProvider>().CreateContainer();
        await container.GetExport<Microsoft.CodeAnalysis.CodeFixes.CodeFixProvider>().RegisterCodeFixesAsync(new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));

        await Assert.That(actions.Count).IsEqualTo(expectedActions);
    }
}
