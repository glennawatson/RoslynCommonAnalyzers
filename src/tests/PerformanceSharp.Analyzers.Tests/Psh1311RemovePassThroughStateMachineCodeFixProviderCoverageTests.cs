// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1311RemovePassThroughStateMachineCodeFixProvider"/> modifier handling.</summary>
public class Psh1311RemovePassThroughStateMachineCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any pass-through method registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutPassThroughIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1311RemovePassThroughStateMachineCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies the leading trivia of a leading async modifier moves to the next modifier.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LeadingAsyncTriviaMovesToNextModifierAsync()
    {
        const string Method = "async public System.Threading.Tasks.Task M(System.Threading.Tasks.Task t) => await t;";
        const string Source = $"class C {{\n    {Method}\n}}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1311RemovePassThroughStateMachineCodeFixProvider>(Source, Method);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).Contains("    public System.Threading.Tasks.Task M(System.Threading.Tasks.Task t) => t;");
    }
}
