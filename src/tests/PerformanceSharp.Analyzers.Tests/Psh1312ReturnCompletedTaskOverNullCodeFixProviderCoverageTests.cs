// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1312ReturnCompletedTaskOverNullCodeFixProvider"/> diagnostic properties and targets.</summary>
public class Psh1312ReturnCompletedTaskOverNullCodeFixProviderCoverageTests
{
    /// <summary>The source shared by every test in this class.</summary>
    private const string Source = "using System.Threading.Tasks; class C { Task M() { return null; } }";

    /// <summary>The replacement text the diagnostic carries.</summary>
    private const string CompletedTaskReplacement = "Task.CompletedTask";

    /// <summary>Verifies a diagnostic without a replacement property registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MissingReplacementPropertyIsIgnoredAsync() => StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1312ReturnCompletedTaskOverNullCodeFixProvider>(Source, "null");

    /// <summary>Verifies a diagnostic whose replacement is empty or null registers nothing and edits nothing.</summary>
    /// <param name="replacement">The replacement property value.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("")]
    [Arguments(null)]
    public Task EmptyReplacementIsIgnoredAsync(string? replacement) =>
        StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1312ReturnCompletedTaskOverNullCodeFixProvider>(Source, "null", CreateSetup(replacement));

    /// <summary>Verifies a diagnostic on an expression that is not null or default registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonNullExpressionIsIgnoredAsync()
    {
        const string Text = "using System.Threading.Tasks; class C { Task M(Task value) { return value; } }";
        var setup = new StaleDiagnosticSetup { Occurrence = 1, Properties = CreateSetup(CompletedTaskReplacement).Properties, };
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1312ReturnCompletedTaskOverNullCodeFixProvider>(Text, "value", setup);
    }

    /// <summary>Verifies a diagnostic outside any expression registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonExpressionTargetIsIgnoredAsync() =>
        StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1312ReturnCompletedTaskOverNullCodeFixProvider>(Source, "return null;", CreateSetup(CompletedTaskReplacement));

    /// <summary>Verifies a null return becomes the replacement text.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NullReturnIsReplacedAsync()
    {
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1312ReturnCompletedTaskOverNullCodeFixProvider>(Source, "null", CreateSetup(CompletedTaskReplacement));
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).Contains("return Task.CompletedTask;");
    }

    /// <summary>Creates a setup whose diagnostic carries the replacement property.</summary>
    /// <param name="replacement">The replacement text.</param>
    /// <returns>The setup.</returns>
    private static StaleDiagnosticSetup CreateSetup(string? replacement) => new()
    {
        Properties = ImmutableDictionary<string, string?>.Empty.Add(Psh1312ReturnCompletedTaskOverNullAnalyzer.ReplacementKey, replacement),
    };
}
