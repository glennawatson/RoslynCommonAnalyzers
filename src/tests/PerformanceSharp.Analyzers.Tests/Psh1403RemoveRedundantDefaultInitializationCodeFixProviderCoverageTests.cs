// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1403RemoveRedundantDefaultInitializationCodeFixProvider"/> targets and declarator shapes.</summary>
public class Psh1403RemoveRedundantDefaultInitializationCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any declarator registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutDeclaratorIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1403RemoveRedundantDefaultInitializationCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a declarator that carries an argument list keeps it when the initializer is removed.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DeclaratorWithArgumentListKeepsItAsync()
    {
        const string Source = "unsafe struct S { fixed int X[4]; }";
        var setup = new StaleDiagnosticSetup { AllowUnsafe = true };
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1403RemoveRedundantDefaultInitializationCodeFixProvider>(Source, "X[4]", setup);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo(Source);
    }

    /// <summary>Verifies a plain initialized field loses its initializer.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FieldInitializerIsRemovedAsync()
    {
        const string Source = "class C { private int _f = 0; }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1403RemoveRedundantDefaultInitializationCodeFixProvider>(Source, "_f = 0");
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { private int _f; }");
    }
}
