// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1402PreferConstOverStaticReadonlyCodeFixProvider"/> targets.</summary>
public class Psh1402PreferConstOverStaticReadonlyCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any field or local declaration registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutDeclarationIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1402PreferConstOverStaticReadonlyCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a static readonly field becomes a const field.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StaticReadonlyFieldBecomesConstAsync()
    {
        const string Source = "class C { private static readonly int F = 1; }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1402PreferConstOverStaticReadonlyCodeFixProvider>(Source, "F = 1");
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { private const int F = 1; }");
    }
}
