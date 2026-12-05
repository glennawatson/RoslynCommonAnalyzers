// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using RoslynCommon.Analyzers.CodeFixes;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the diagnostic-titled registration of <see cref="ReplaceNodeCodeFix"/>.</summary>
public class ReplaceNodeCodeFixCoverageTests
{
    /// <summary>The synthetic diagnostic id used to exercise the registration.</summary>
    private const string DiagnosticId = "SST0000";

    /// <summary>The source whose return statement is replaced.</summary>
    private const string Source = "class C { void M() { return; } }";

    /// <summary>Verifies the title and key are built from the diagnostic and the edit is applied.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DiagnosticTitledRegistrationAppliesTheEditAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("Replace", LanguageNames.CSharp).AddDocument("Test.cs", Source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, DiagnosticId, "return;");
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None);

        await ReplaceNodeCodeFix.RegisterAsync(
            context,
            static issue => $"Fix {issue.Id}",
            static issue => $"Key{issue.Id}",
            static (syntax, issue) =>
            {
                var original = syntax.FindNode(issue.Location.SourceSpan);
                return new NodeReplacement(original, SyntaxFactory.ParseStatement("throw null;").WithTriviaFrom(original));
            });

        await Assert.That(actions.Count).IsEqualTo(1);
        await Assert.That(actions[0].Title).IsEqualTo("Fix SST0000");
        await Assert.That(actions[0].EquivalenceKey).IsEqualTo("KeySST0000");

        var operations = await actions[0].GetOperationsAsync(CancellationToken.None);
        var changed = ((ApplyChangesOperation)operations[0]).ChangedSolution.GetDocument(document.Id)!;
        await Assert.That((await changed.GetSyntaxRootAsync())!.ToFullString()).IsEqualTo("class C { void M() { throw null; } }");
    }

    /// <summary>Verifies a declined edit registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DiagnosticTitledRegistrationSkipsDeclinedEditsAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("Replace", LanguageNames.CSharp).AddDocument("Test.cs", Source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, DiagnosticId, "return;");
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None);

        await ReplaceNodeCodeFix.RegisterAsync(
            context,
            static issue => issue.Id,
            static issue => issue.Id,
            static (_, _) => null);

        await Assert.That(actions.Count).IsEqualTo(0);
    }
}
