// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1008UselessSuppressFinalizeCodeFixProvider"/> statement selection.</summary>
public class Psh1008UselessSuppressFinalizeCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any invocation registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutInvocationIsIgnoredAsync()
    {
        const string Source = "class C { void M() { int x = 1; } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1008UselessSuppressFinalizeCodeFixProvider>(Source, "int x = 1;");
    }

    /// <summary>Verifies an invocation that is not a whole statement registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InvocationInsideDeclarationIsIgnoredAsync()
    {
        const string Source = "class C { int Foo() => 1; void M() { int x = Foo(); } }";
        var setup = new StaleDiagnosticSetup { Occurrence = 1 };
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1008UselessSuppressFinalizeCodeFixProvider>(Source, "Foo()", setup);
    }

    /// <summary>Verifies a statement-level invocation is removed.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StatementInvocationIsRemovedAsync()
    {
        const string Source = "class C { void M() { System.GC.SuppressFinalize(this); } }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1008UselessSuppressFinalizeCodeFixProvider>(Source, "System.GC.SuppressFinalize(this)");
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: the exact whitespace NodeRemoval leaves behind; only the removal itself is asserted.
        await Assert.That(results[0].Contains("SuppressFinalize", StringComparison.Ordinal)).IsFalse();
    }
}
