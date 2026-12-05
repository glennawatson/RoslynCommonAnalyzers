// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1310UseAwaitUsingCodeFixProvider"/> statement kinds.</summary>
public class Psh1310UseAwaitUsingCodeFixProviderCoverageTests
{
    /// <summary>Verifies rewriting a statement that is neither a using statement nor a using declaration returns it unchanged.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task RewriteLeavesOtherStatementsAloneAsync()
    {
        var statement = SyntaxFactory.ParseStatement("return;");
        var result = Psh1310UseAwaitUsingCodeFixProvider.Rewrite(statement);
        await Assert.That(result).IsSameReferenceAs(statement);
    }

    /// <summary>Verifies a diagnostic outside any using shape registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutUsingIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1310UseAwaitUsingCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies statements that are not plain synchronous usings register nothing and edit nothing.</summary>
    /// <param name="statement">The statement text.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("var x = 1;")]
    [Arguments("await using (d) { }")]
    [Arguments("await using var x = d;")]
    public async Task NonSynchronousUsingStatementsAreIgnoredAsync(string statement)
    {
        var source = $"class C {{ async void M(System.IAsyncDisposable d) {{ {statement} }} }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1310UseAwaitUsingCodeFixProvider>(source, statement);
    }

    /// <summary>Verifies using statements and using declarations gain the await keyword.</summary>
    /// <param name="statement">The statement text.</param>
    /// <param name="expected">The text the fixed document contains.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("using (d) { }", "await using (d)")]
    [Arguments("using var x = d;", "await using var x")]
    public async Task UsingStatementsGainAwaitAsync(string statement, string expected)
    {
        var source = $"class C {{ async void M(System.IAsyncDisposable d) {{ {statement} }} }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1310UseAwaitUsingCodeFixProvider>(source, statement);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).Contains(expected);
    }
}
