// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1317PassCancellationTokenCodeFixProvider"/> rewrite binding.</summary>
public class Psh1317PassCancellationTokenCodeFixProviderCoverageTests
{
    /// <summary>Verifies a token overload that is the only candidate gets the token appended.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnambiguousOverloadReceivesTokenAsync()
    {
        const string Source =
            "class C { void F(int a) { } void F(int a, System.Threading.CancellationToken t) { } void M(System.Threading.CancellationToken ct) { F(1); } }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1317PassCancellationTokenCodeFixProvider>(Source, "F(1)");
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo(
            "class C { void F(int a) { } void F(int a, System.Threading.CancellationToken t) { } void M(System.Threading.CancellationToken ct) { F(1, ct); } }");
    }

    /// <summary>Verifies a call whose token overload no longer binds after the token is inserted registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AmbiguousRewriteRegistersNothingAsync()
    {
        // Needs checking: whether TryFind selects the first token overload so the inserted call then binds to the other one.
        const string Source =
            "class C { void F(object a) { } void F(object a, System.Threading.CancellationToken t) { } void F(string a, System.Threading.CancellationToken t) { } "
            + "void M(System.Threading.CancellationToken ct) { F(null); } }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1317PassCancellationTokenCodeFixProvider>(Source, "F(null)");
        await Assert.That(results.Count).IsEqualTo(0);
    }

    /// <summary>Verifies a call with no token overload registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CallWithoutTokenOverloadIsIgnoredAsync()
    {
        const string Source = "class C { void F(int a) { } void M(System.Threading.CancellationToken ct) { F(1); } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1317PassCancellationTokenCodeFixProvider>(Source, "F(1)");
    }
}
