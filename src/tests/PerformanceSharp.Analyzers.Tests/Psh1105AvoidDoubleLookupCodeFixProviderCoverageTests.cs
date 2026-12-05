// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1105AvoidDoubleLookupCodeFixProvider"/> targets and statement shapes.</summary>
public class Psh1105AvoidDoubleLookupCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any if statement registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutIfStatementIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1105AvoidDoubleLookupCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an if statement that is not a double lookup registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnrelatedIfStatementIsIgnoredAsync()
    {
        const string Statement = "if (b) { }";
        const string Source = $"class C {{ void M(bool b) {{ {Statement} }} }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1105AvoidDoubleLookupCodeFixProvider>(Source, Statement);
    }

    /// <summary>Verifies a guarded Add becomes TryAdd and an attribute on the body takes the leading trivia.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AttributedBodyKeepsAttributeFirstAsync()
    {
        const string Statement = "if (!d.ContainsKey(k)) { [Foo] d.Add(k, 1); }";
        const string Source = $"class C {{ void M(System.Collections.Generic.Dictionary<string, int> d, string k) {{ {Statement} }} }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1105AvoidDoubleLookupCodeFixProvider>(Source, Statement);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).Contains("d.TryAdd(k, 1);");
    }
}
