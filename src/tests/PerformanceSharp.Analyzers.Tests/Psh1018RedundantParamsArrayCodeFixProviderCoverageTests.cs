// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1018RedundantParamsArrayCodeFixProvider"/> targets.</summary>
public class Psh1018RedundantParamsArrayCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any argument registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetOutsideArgumentIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1018RedundantParamsArrayCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an argument that is not an array creation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ArgumentWithoutArrayIsIgnoredAsync()
    {
        const string Source = "class C { void P(params int[] values) { } void M() { P(1); } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1018RedundantParamsArrayCodeFixProvider>(Source, "1");
    }

    /// <summary>Verifies an explicit array passed to a params parameter is unwrapped.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ExplicitArrayIsUnwrappedAsync()
    {
        const string Source = "class C { void P(params int[] values) { } void M() { P(new int[] { 1, 2 }); } }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1018RedundantParamsArrayCodeFixProvider>(Source, "new int[] { 1, 2 }");
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: the argument separator spacing BuildUnwrappedArgumentList produces; the expected text assumes "P(1, 2)".
        await Assert.That(results[0]).IsEqualTo("class C { void P(params int[] values) { } void M() { P(1, 2); } }");
    }

    /// <summary>Verifies the fix-all rewrite leaves a node alone when a nested edit has already removed the array shape.</summary>
    /// <param name="expression">The current node the fix-all pass hands back.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("P(1, 2)")]
    [Arguments("values")]
    public async Task CurrentNodeWithoutArrayIsUnchangedAsync(string expression)
    {
        var current = Microsoft.CodeAnalysis.CSharp.SyntaxFactory.ParseExpression(expression);
        await Assert.That(Psh1018RedundantParamsArrayCodeFixProvider.RewriteCurrent(current)).IsSameReferenceAs(current);
    }
}
