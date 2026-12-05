// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="LinqUsageCodeFixProvider"/> shapes the analyzers never report.</summary>
public class LinqUsageCodeFixProviderCoverageTests
{
    /// <summary>Verifies the where-terminal id ignores every shape that is not a one-argument Where followed by a terminal call.</summary>
    /// <param name="expression">The expression the diagnostic points at.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("xs.First()")]
    [Arguments("xs.Where(p).First(q)")]
    [Arguments("xs.Where().First()")]
    [Arguments("xs.Where(p, q).First()")]
    [Arguments("Where(p).First()")]
    [Arguments("First()")]
    public async Task WhereTerminalIgnoresOtherShapesAsync(string expression)
    {
        var source = CreateSource(expression);
        var setup = new StaleDiagnosticSetup { DiagnosticId = CollectionRules.CollapseLinqWhereTerminal.Id };
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<LinqUsageCodeFixProvider>(source, expression, setup);
    }

    /// <summary>Verifies the type-filter id ignores every shape that is not a generic cast over a call chain.</summary>
    /// <param name="expression">The expression the diagnostic points at.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("xs.First()")]
    [Arguments("xs.Where(p).First()")]
    [Arguments("xs.Where(p).Cast<int>(q)")]
    [Arguments("Where(p).Cast<int>()")]
    [Arguments("xs.Cast<int>()")]
    public async Task TypeFilterIgnoresOtherShapesAsync(string expression)
    {
        var source = CreateSource(expression);
        var setup = new StaleDiagnosticSetup { DiagnosticId = CollectionRules.CollapseLinqTypeFilter.Id };
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<LinqUsageCodeFixProvider>(source, expression, setup);
    }

    /// <summary>Verifies a diagnostic outside any invocation is ignored for both ids.</summary>
    /// <param name="diagnosticId">The diagnostic id.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("PSH1101")]
    [Arguments("PSH1102")]
    public async Task TargetWithoutInvocationIsIgnoredAsync(string diagnosticId)
    {
        const string Source = "class C { }";
        var setup = new StaleDiagnosticSetup { DiagnosticId = diagnosticId };
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<LinqUsageCodeFixProvider>(Source, Source, setup);
    }

    /// <summary>Verifies a where-terminal chain moves the predicate to the terminal call.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task WhereTerminalMovesPredicateAsync()
    {
        const string Expression = "xs.Where(p).First()";
        var setup = new StaleDiagnosticSetup { DiagnosticId = CollectionRules.CollapseLinqWhereTerminal.Id };
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<LinqUsageCodeFixProvider>(CreateSource(Expression), Expression, setup);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).Contains("xs.First(p)");
    }

    /// <summary>Verifies a generic cast over a call chain becomes one typed filter.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TypeFilterBecomesOfTypeAsync()
    {
        const string Expression = "xs.Where(p).Cast<int>()";
        var setup = new StaleDiagnosticSetup { DiagnosticId = CollectionRules.CollapseLinqTypeFilter.Id };
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<LinqUsageCodeFixProvider>(CreateSource(Expression), Expression, setup);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).Contains("OfType<int>()");
    }

    /// <summary>Wraps an expression in a method so it parses as a member.</summary>
    /// <param name="expression">The expression text.</param>
    /// <returns>The document text.</returns>
    private static string CreateSource(string expression) =>
        $"class C {{ object M(System.Collections.Generic.List<int> xs, System.Func<int, bool> p, System.Func<int, bool> q) => {expression}; }}";
}
