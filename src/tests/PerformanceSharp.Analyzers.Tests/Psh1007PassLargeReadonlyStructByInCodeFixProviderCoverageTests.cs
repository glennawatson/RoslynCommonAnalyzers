// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1007PassLargeReadonlyStructByInCodeFixProvider"/> parameter selection.</summary>
public class Psh1007PassLargeReadonlyStructByInCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not on a parameter registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetThatIsNotAParameterIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1007PassLargeReadonlyStructByInCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a parameter that already has a modifier registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ParameterWithModifierIsIgnoredAsync()
    {
        const string Source = "struct Big { } class C { void M(ref Big b) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1007PassLargeReadonlyStructByInCodeFixProvider>(Source, "ref Big b");
    }

    /// <summary>Verifies a lambda parameter without a type registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ParameterWithoutTypeIsIgnoredAsync()
    {
        const string Source = "class C { System.Func<int, int> F = x => x; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1007PassLargeReadonlyStructByInCodeFixProvider>(Source, "x");
    }

    /// <summary>Verifies a plain typed parameter gains the in modifier.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TypedParameterGainsInModifierAsync()
    {
        const string Source = "struct Big { } class C { void M(Big b) { } }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1007PassLargeReadonlyStructByInCodeFixProvider>(Source, "Big b");
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("struct Big { } class C { void M(in Big b) { } }");
    }
}
