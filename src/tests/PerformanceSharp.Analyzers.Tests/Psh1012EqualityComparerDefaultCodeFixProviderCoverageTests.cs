// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1012EqualityComparerDefaultCodeFixProvider"/> targets and spelling.</summary>
public class Psh1012EqualityComparerDefaultCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an invocation registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1012EqualityComparerDefaultCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation that does not box a type parameter registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InvocationOverConcreteTypeIsIgnoredAsync()
    {
        const string Source = "class C { bool M(int a) => a.Equals(a); }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1012EqualityComparerDefaultCodeFixProvider>(Source, "a.Equals(a)");
    }

    /// <summary>Verifies invocations with other argument counts or names are ignored.</summary>
    /// <param name="call">The invocation the diagnostic points at.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("a.ToString()")]
    [Arguments("Equals(a)")]
    [Arguments("Other(a, b)")]
    [Arguments("a.Other(b, a)")]
    public async Task InvocationsWithOtherShapesAreIgnoredAsync(string call)
    {
        var source = $"class C {{ object M<T>(T a, T b) => {call}; object Other(T x, T y) => null; }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1012EqualityComparerDefaultCodeFixProvider>(source, call);
    }

    /// <summary>Verifies the generic collections namespace is spelled out when it is not imported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnimportedNamespaceUsesQualifiedComparerAsync()
    {
        const string Source = "class C { public bool M<T>(T a, T b) => a.Equals(b); }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1012EqualityComparerDefaultCodeFixProvider>(Source, "a.Equals(b)");
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo(
            "class C { public bool M<T>(T a, T b) => global::System.Collections.Generic.EqualityComparer<T>.Default.Equals(a, b); }");
    }
}
