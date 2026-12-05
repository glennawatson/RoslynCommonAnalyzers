// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Editing;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1492 code fix when the guard no longer wraps a lone assignment, and when the assignment carries attributes.</summary>
public class Sst1492SelfAssignmentGuardCodeFixProviderCoverageTests
{
    /// <summary>An if statement whose condition does not test the assignment it guards.</summary>
    private const string NotAGuardSource = "class C { int a; void M() { if (a != 1) { a = 2; } } }";

    /// <summary>Verifies a diagnostic that is not inside an if statement gets no fix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOutsideIfStatementIsDeclinedAsync() =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1492SelfAssignmentGuardCodeFixProvider>("SST1492", "class C { }", "class C");

    /// <summary>Verifies the fix-all edit does nothing when the if statement is not a guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task BatchEditLeavesNonGuardAloneAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = Batch05StaleDiagnosticHarness.CreateDocument(workspace, NotAGuardSource);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, "SST1492", "a != 1");
        var editor = await DocumentEditor.CreateAsync(document);

        BatchEditRegistration.Register<Sst1492SelfAssignmentGuardCodeFixProvider>(editor, diagnostic, CancellationToken.None);

        await Assert.That(editor.GetChangedRoot().ToFullString()).IsEqualTo(root.ToFullString());
    }

    /// <summary>Verifies applying the fix to an if statement that is not a guard returns the original document.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplyLeavesNonGuardAloneAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = Batch05StaleDiagnosticHarness.CreateDocument(workspace, NotAGuardSource);
        var root = (await document.GetSyntaxRootAsync())!;
        var ifStatement = Batch05StaleDiagnosticHarness.FirstOf<IfStatementSyntax>(root);

        var changed = Sst1492SelfAssignmentGuardCodeFixProvider.Apply(document, root, ifStatement);

        await Assert.That(changed).IsSameReferenceAs(document);
    }

    /// <summary>Verifies the guard's own leading trivia moves to an attribute on the assignment.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AttributedAssignmentKeepsItsAttributeAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = Batch05StaleDiagnosticHarness.CreateDocument(
            workspace,
            "class C { int a; int b; void M() { if (a != b) { [Foo] b = a; } } }");
        var root = (await document.GetSyntaxRootAsync())!;
        var ifStatement = Batch05StaleDiagnosticHarness.FirstOf<IfStatementSyntax>(root);

        var changed = Sst1492SelfAssignmentGuardCodeFixProvider.Apply(document, root, ifStatement);

        var text = (await changed.GetSyntaxRootAsync())!.ToFullString();
        await Assert.That(text).Contains("[Foo]");
        await Assert.That(text).DoesNotContain("if");
    }
}
