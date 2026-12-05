// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1104UseTryGetValueCodeFixProvider"/> guard selection and read collection.</summary>
public class Psh1104UseTryGetValueCodeFixProviderCoverageTests
{
    /// <summary>The ContainsKey call text the diagnostic span covers.</summary>
    private const string ContainsKeyTarget = "d.ContainsKey(k)";

    /// <summary>Verifies a diagnostic outside any invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutInvocationIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1104UseTryGetValueCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a ContainsKey call that does not guard anything registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnguardedContainsKeyIsIgnoredAsync()
    {
        const string Source = "class C { bool M(System.Collections.Generic.Dictionary<string, int> d, string k) => d.ContainsKey(k); }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1104UseTryGetValueCodeFixProvider>(Source, ContainsKeyTarget);
    }

    /// <summary>Verifies applying the fix to an invocation that is not a guard returns the document unchanged.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ApplyToNonGuardInvocationReturnsDocumentAsync()
    {
        const string Source = "class C { bool M(System.Collections.Generic.Dictionary<string, int> d, string k) => d.ContainsKey(k); }";
        using var workspace = new AdhocWorkspace();
        var document = StaleDiagnosticCodeFixRunner.CreateDocument(workspace, Source, new());
        var root = (await document.GetSyntaxRootAsync(CancellationToken.None))!;
        var invocation = (InvocationExpressionSyntax)root.FindNode(new(Source.IndexOf(ContainsKeyTarget, StringComparison.Ordinal), ContainsKeyTarget.Length));
        var result = Psh1104UseTryGetValueCodeFixProvider.Apply(document, root, invocation);
        await Assert.That(result).IsSameReferenceAs(document);
    }

    /// <summary>Verifies reads of other keys inside the guarded region are left untouched.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ReadsOfOtherKeysAreKeptAsync()
    {
        const string Source =
            "class C { int M(System.Collections.Generic.Dictionary<string, int> d, string k, string j) { if (d.ContainsKey(k)) { return d[k] + d[j]; } return 0; } }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1104UseTryGetValueCodeFixProvider>(Source, ContainsKeyTarget);
        await Assert.That(results.Count).IsEqualTo(1);
        const string Expected =
            "class C { int M(System.Collections.Generic.Dictionary<string, int> d, string k, string j) { if (d.TryGetValue(k, out var value)) { return value + d[j]; } return 0; } }";
        await Assert.That(results[0]).IsEqualTo(Expected);
        var batch = await StaleDiagnosticCodeFixRunner.BatchAsync<Psh1104UseTryGetValueCodeFixProvider>(Source, ContainsKeyTarget);
        await Assert.That(batch).IsEqualTo(Expected);
    }
}
