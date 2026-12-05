// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1220RedundantLengthArgumentCodeFixProvider"/> targets.</summary>
public class Psh1220RedundantLengthArgumentCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutInvocationIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1220RedundantLengthArgumentCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation that is not a two-argument slice registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonSliceInvocationIsIgnoredAsync()
    {
        const string Source = "class C { void M() { Foo(1); } void Foo(int x) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1220RedundantLengthArgumentCodeFixProvider>(Source, "Foo(1)");
    }

    /// <summary>Verifies a slice whose shortened form has no matching overload registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SliceWithoutShortenedOverloadIsIgnoredAsync()
    {
        const string Source = "class D { public int Slice(int a, int b) => 0; } class C { int M(D d) => d.Slice(1, 2); }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1220RedundantLengthArgumentCodeFixProvider>(Source, "d.Slice(1, 2)");
    }
}
