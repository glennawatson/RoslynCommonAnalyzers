// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1115SingleProbeInsertCodeFixProvider"/> targets and guard shapes.</summary>
public class Psh1115SingleProbeInsertCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an if statement registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonIfTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1115SingleProbeInsertCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an if statement without a negated ContainsKey guard registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task IfWithoutNegatedGuardIsIgnoredAsync()
    {
        const string Statement = "if (d.ContainsKey(k)) { d[k] = 1; }";
        const string Source = $"class C {{ void M(System.Collections.Generic.Dictionary<string, int> d, string k) {{ {Statement} }} }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1115SingleProbeInsertCodeFixProvider>(Source, Statement);
    }

    /// <summary>Verifies a negated guard whose body is not an indexer store registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task GuardWithoutIndexerStoreIsIgnoredAsync()
    {
        const string Statement = "if (!d.ContainsKey(k)) { Other(); }";
        const string Source = $"class C {{ void Other() {{ }} void M(System.Collections.Generic.Dictionary<string, int> d, string k) {{ {Statement} }} }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1115SingleProbeInsertCodeFixProvider>(Source, Statement);
    }
}
