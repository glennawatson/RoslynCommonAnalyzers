// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1470 unwrap paths that depend on where the try statement sits and what its block holds.</summary>
public class Sst1470RemoveRethrowOnlyCatchCodeFixProviderCoverageTests
{
    /// <summary>Verifies unwrapping a global try statement hoists the statements of its block.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task GlobalTryStatementIsUnwrappedAsync()
    {
        var text = await ApplyAsync("try { M(); } catch { throw; }");

        await Assert.That(text).Contains("M();");
        await Assert.That(text).DoesNotContain("try");
    }

    /// <summary>Verifies unwrapping a global try statement with an empty block removes the statement.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task GlobalTryStatementWithEmptyBlockIsRemovedAsync()
    {
        var text = await ApplyAsync("try { } catch { throw; }");

        await Assert.That(text).DoesNotContain("try");
    }

    /// <summary>Verifies unwrapping a try statement with an empty block inside a method removes the statement.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task EmptyTryBlockInsideMethodIsRemovedAsync()
    {
        var text = await ApplyAsync("class C { void M() { try { } catch { throw; } } }");

        await Assert.That(text).DoesNotContain("try");
    }

    /// <summary>Verifies the fix declines a diagnostic that is not on a catch clause.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOffCatchClauseIsDeclinedAsync() =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1470RemoveRethrowOnlyCatchCodeFixProvider>("SST1470", "class C { }", "class C");

    /// <summary>Applies the fix to the first catch clause in a source text.</summary>
    /// <param name="source">The document text.</param>
    /// <returns>The text after the fix.</returns>
    private static async Task<string> ApplyAsync(string source)
    {
        using var workspace = new AdhocWorkspace();
        var document = Batch05StaleDiagnosticHarness.CreateDocument(workspace, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var catchClause = Batch05StaleDiagnosticHarness.FirstOf<CatchClauseSyntax>(root);

        var changed = Sst1470RemoveRethrowOnlyCatchCodeFixProvider.Apply(document, root, catchClause);

        return (await changed.GetSyntaxRootAsync())!.ToFullString();
    }
}
