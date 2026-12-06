// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1118TakeExtremeWithoutSortingCodeFixProvider"/> targets.</summary>
public class Psh1118TakeExtremeWithoutSortingCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutInvocationIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1118TakeExtremeWithoutSortingCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation that is not a sort followed by an extreme terminal registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InvocationWithoutSortChainIsIgnoredAsync()
    {
        const string Source = "class C { object M(int[] xs) => xs.First(); }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1118TakeExtremeWithoutSortingCodeFixProvider>(Source, "xs.First()");
    }

    /// <summary>Verifies the fix-all rewrite leaves a node alone when a nested edit has already removed the sort chain.</summary>
    /// <param name="expression">The current node the fix-all pass hands back.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("xs.First()")]
    [Arguments("xs")]
    public async Task CurrentNodeWithoutSortChainIsUnchangedAsync(string expression)
    {
        var current = Microsoft.CodeAnalysis.CSharp.SyntaxFactory.ParseExpression(expression);
        await Assert.That(Psh1118TakeExtremeWithoutSortingCodeFixProvider.RewriteCurrent(current)).IsSameReferenceAs(current);
    }
}
