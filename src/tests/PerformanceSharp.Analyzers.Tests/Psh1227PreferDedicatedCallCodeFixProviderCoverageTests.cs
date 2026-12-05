// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1227PreferDedicatedCallCodeFixProvider"/> targets.</summary>
public class Psh1227PreferDedicatedCallCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1227PreferDedicatedCallCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation without a member access registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InvocationWithoutMemberAccessIsIgnoredAsync()
    {
        const string Source = "class C { void M() { Foo(1); } void Foo(int x) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1227PreferDedicatedCallCodeFixProvider>(Source, "Foo(1)");
    }

    /// <summary>Verifies a member invocation that is neither a CompareOrdinal nor a Debug.Fail shape registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OtherMemberInvocationIsIgnoredAsync()
    {
        const string Source = "class C { void M(C c) { c.Foo(1); } void Foo(int x) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1227PreferDedicatedCallCodeFixProvider>(Source, "c.Foo(1)");
    }
}
