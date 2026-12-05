// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1316ConsumeValueTaskOnceCodeFixProvider"/> target resolution.</summary>
public class Psh1316ConsumeValueTaskOnceCodeFixProviderCoverageTests
{
    /// <summary>The prefix shared by every test document.</summary>
    private const string Prefix = "using System.Threading.Tasks; struct D : System.IDisposable { public void Dispose() { } } class C { ";

    /// <summary>The zero-based index of the third occurrence of the local name.</summary>
    private const int ThirdOccurrenceIndex = 2;

    /// <summary>The number of pieces splitting on a declaration that appears exactly once produces.</summary>
    private const int PartsAroundOneDeclaration = 2;

    /// <summary>The setup that points the diagnostic at the second occurrence of the local name.</summary>
    private static readonly StaleDiagnosticSetup SecondOccurrence = new() { Occurrence = 1 };

    /// <summary>Verifies a target that is not an identifier registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonIdentifierTargetIsIgnoredAsync()
    {
        const string Source = $"{Prefix}int M() => 1; }}";
        await AssertIgnoredAsync(Source, "1");
    }

    /// <summary>Verifies an identifier that is not a local registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ParameterTargetIsIgnoredAsync()
    {
        const string Source = $"{Prefix}async Task M(ValueTask<int> vt) {{ while (true) {{ await vt; }} }} }}";
        await AssertIgnoredAsync(Source, "vt", SecondOccurrence);
    }

    /// <summary>Verifies a local declared without an initializer registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LocalWithoutInitializerIsIgnoredAsync()
    {
        const string Source = $"{Prefix}async Task M(ValueTask<int> p) {{ ValueTask<int> vt; vt = p; while (true) {{ await vt; }} }} }}";
        await AssertIgnoredAsync(Source, "vt", new() { Occurrence = ThirdOccurrenceIndex });
    }

    /// <summary>Verifies a declaration with several variables registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MultiVariableDeclarationIsIgnoredAsync()
    {
        const string Source = $"{Prefix}async Task M(ValueTask<int> p) {{ ValueTask<int> vt = p, other = p; while (true) {{ await vt; }} }} }}";
        await AssertIgnoredAsync(Source, "vt", SecondOccurrence);
    }

    /// <summary>Verifies a using declaration registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UsingDeclarationIsIgnoredAsync()
    {
        const string Source = $"{Prefix}void M() {{ using var vt = new D(); while (true) {{ vt.Dispose(); }} }} }}";
        await AssertIgnoredAsync(Source, "vt", SecondOccurrence);
    }

    /// <summary>Verifies a use outside any loop registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UseOutsideLoopIsIgnoredAsync()
    {
        const string Source = $"{Prefix}async Task M(ValueTask<int> p) {{ var vt = p; await vt; }} }}";
        await AssertIgnoredAsync(Source, "vt", SecondOccurrence);
    }

    /// <summary>Verifies a lambda between the use and the loop registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LambdaBetweenUseAndLoopIsIgnoredAsync()
    {
        const string Source = $"{Prefix}void M(ValueTask<int> p) {{ var vt = p; while (true) {{ System.Func<ValueTask<int>> f = () => vt; }} }} }}";
        await AssertIgnoredAsync(Source, "vt", SecondOccurrence);
    }

    /// <summary>Verifies a local function between the use and the loop registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LocalFunctionBetweenUseAndLoopIsIgnoredAsync()
    {
        const string Source = $"{Prefix}void M(ValueTask<int> p) {{ var vt = p; while (true) {{ ValueTask<int> F() => vt; }} }} }}";
        await AssertIgnoredAsync(Source, "vt", SecondOccurrence);
    }

    /// <summary>Verifies a loop whose body is not a block registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LoopWithoutBlockBodyIsIgnoredAsync()
    {
        const string Source = $"{Prefix}async Task M(ValueTask<int> p) {{ var vt = p; while (true) await vt; }} }}";
        await AssertIgnoredAsync(Source, "vt", SecondOccurrence);
    }

    /// <summary>Verifies a local that is also used after the loop registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LocalUsedAfterLoopIsIgnoredAsync()
    {
        const string Source = $"{Prefix}async Task M(ValueTask<int> p, int n) {{ var vt = p; for (var i = 0; i < n; i++) {{ await vt; }} await vt; }} }}";
        await AssertIgnoredAsync(Source, "vt", SecondOccurrence);
    }

    /// <summary>Verifies a directive between the declaration and the loop registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DirectiveBetweenDeclarationAndLoopIsIgnoredAsync()
    {
        const string Source =
            $"{Prefix}async Task M(ValueTask<int> p)\n{{\nvar vt = p;\n#if true\n#endif\nwhile (true)\n{{\nawait vt;\n}}\n}} }}";
        await AssertIgnoredAsync(Source, "vt", SecondOccurrence);
    }

    /// <summary>Verifies a local consumed only inside a loop body gets one fix that moves the declaration.</summary>
    /// <param name="loop">The loop statement wrapping the use.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("for (var i = 0; i < 2; i++) { await vt; }")]
    [Arguments("foreach (var i in new[] { 1 }) { await vt; }")]
    [Arguments("while (true) { await vt; }")]
    [Arguments("do { await vt; } while (true);")]
    public async Task LoopLocalIsMovedIntoTheBodyAsync(string loop)
    {
        var source = $"{Prefix}async Task M(ValueTask<int> p) {{ var vt = p; {loop} }} }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1316ConsumeValueTaskOnceCodeFixProvider>(source, "vt", SecondOccurrence);
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: the exact whitespace Move leaves around the relocated declaration; only the order and removal are asserted.
        var keyword = loop[..loop.IndexOf(' ', StringComparison.Ordinal)];
        await Assert.That(results[0].Split("var vt = p;").Length).IsEqualTo(PartsAroundOneDeclaration);
        await Assert.That(results[0].IndexOf("var vt = p;", StringComparison.Ordinal)).IsGreaterThan(results[0].IndexOf(keyword, StringComparison.Ordinal));
    }

    /// <summary>Asserts the fix registers nothing for the target; its fix-all is the framework's batch fixer, so there is no batch edit to check.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic span covers.</param>
    /// <param name="setup">The document options, or null for the defaults.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task AssertIgnoredAsync(string source, string target, StaleDiagnosticSetup? setup = null) =>
        StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1316ConsumeValueTaskOnceCodeFixProvider>(source, target, setup, includeBatch: false);
}
