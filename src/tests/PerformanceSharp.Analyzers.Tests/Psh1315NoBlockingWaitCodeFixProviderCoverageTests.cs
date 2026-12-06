// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1315NoBlockingWaitCodeFixProvider"/> direct application and ignored targets.</summary>
public class Psh1315NoBlockingWaitCodeFixProviderCoverageTests
{
    /// <summary>The async method that blocks on a task, shared by the application tests.</summary>
    private const string BlockingSource = "using System.Threading.Tasks; class C { async Task M(Task t) { t.Wait(); await Task.CompletedTask; } }";

    /// <summary>Verifies a target that is not an expression registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonExpressionTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1315NoBlockingWaitCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a blocking call outside an async function registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task BlockingCallOutsideAsyncFunctionIsIgnoredAsync()
    {
        const string Source = "using System.Threading.Tasks; class C { void M(Task t) { t.Wait(); } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1315NoBlockingWaitCodeFixProvider>(Source, "t.Wait()");
    }

    /// <summary>Verifies a <c>WaitAll</c> is not rewritten when the framework's task type has no matching <c>WhenAll</c>.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    /// <remarks>The source declares its own task type, which the compilation prefers over the referenced one, with <c>WaitAll</c> but no <c>WhenAll</c>.</remarks>
    [Test]
    public async Task WaitAllWithoutWhenAllIsIgnoredAsync()
    {
        const string Source = """
            namespace System.Threading.Tasks { public class Task { public static void WaitAll(params Task[] tasks) { } } }
            class C { async void M(System.Threading.Tasks.Task t) { System.Threading.Tasks.Task.WaitAll(t); } }
            """;
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1315NoBlockingWaitCodeFixProvider>(Source, "System.Threading.Tasks.Task.WaitAll(t)");
    }

    /// <summary>Verifies applying the fix to an expression that is not a blocking wait returns the document unchanged.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplyToNonBlockingExpressionReturnsDocumentAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = StaleDiagnosticCodeFixRunner.CreateDocument(workspace, BlockingSource, new());
        var root = (await document.GetSyntaxRootAsync(CancellationToken.None))!;
        var model = (await document.GetSemanticModelAsync(CancellationToken.None))!;
        var expression = (ExpressionSyntax)root.FindNode(Span("Task.CompletedTask"));
        var result = Psh1315NoBlockingWaitCodeFixProvider.Apply(document, root, model, expression);
        await Assert.That(result).IsSameReferenceAs(document);
    }

    /// <summary>Verifies applying the fix to a blocking wait replaces it with an await.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplyToBlockingWaitAwaitsTheTaskAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = StaleDiagnosticCodeFixRunner.CreateDocument(workspace, BlockingSource, new());
        var root = (await document.GetSyntaxRootAsync(CancellationToken.None))!;
        var model = (await document.GetSemanticModelAsync(CancellationToken.None))!;
        var expression = (ExpressionSyntax)root.FindNode(Span("t.Wait()"));
        var result = Psh1315NoBlockingWaitCodeFixProvider.Apply(document, root, model, expression);
        var text = (await result.GetTextAsync(CancellationToken.None)).ToString();
        await Assert.That(text).Contains("await t;");
    }

    /// <summary>Finds the span of a text fragment in the shared source.</summary>
    /// <param name="fragment">The fragment to find.</param>
    /// <returns>The fragment's span.</returns>
    private static Microsoft.CodeAnalysis.Text.TextSpan Span(string fragment) =>
        new(BlockingSource.IndexOf(fragment, StringComparison.Ordinal), fragment.Length);
}
