// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1000StaticAnonymousFunctionCodeFixProvider"/> targets.</summary>
public class Psh1000StaticAnonymousFunctionCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any anonymous function registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutAnonymousFunctionIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1000StaticAnonymousFunctionCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a diagnostic on a lambda registers an action that adds the static modifier.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LambdaTargetGainsStaticModifierAsync()
    {
        const string Source = "class C { System.Func<int> F = () => 1; }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1000StaticAnonymousFunctionCodeFixProvider>(Source, "() => 1");
        await Assert.That(results.Count).IsEqualTo(1);
        const string Expected = "class C { System.Func<int> F = static () => 1; }";
        await Assert.That(results[0]).IsEqualTo(Expected);
        var batch = await StaleDiagnosticCodeFixRunner.BatchAsync<Psh1000StaticAnonymousFunctionCodeFixProvider>(Source, "() => 1");
        await Assert.That(batch).IsEqualTo(Expected);
    }
}
