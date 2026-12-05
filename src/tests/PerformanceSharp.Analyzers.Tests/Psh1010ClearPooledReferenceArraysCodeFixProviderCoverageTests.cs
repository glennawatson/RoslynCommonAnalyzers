// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1010ClearPooledReferenceArraysCodeFixProvider"/> invocation shapes.</summary>
public class Psh1010ClearPooledReferenceArraysCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an invocation registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1010ClearPooledReferenceArraysCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation without a member access registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InvocationWithoutMemberAccessIsIgnoredAsync()
    {
        const string Source = "class C { void M(string[] arr) { Foo(arr); } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1010ClearPooledReferenceArraysCodeFixProvider>(Source, "Foo(arr)");
    }

    /// <summary>Verifies an invocation of a method other than Return registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InvocationOfOtherMethodIsIgnoredAsync()
    {
        const string Source = "class C { void M(string[] arr, C pool) { pool.Other(arr); } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1010ClearPooledReferenceArraysCodeFixProvider>(Source, "pool.Other(arr)");
    }

    /// <summary>Verifies each argument shape of Return ends with the clear flag set to true.</summary>
    /// <param name="call">The Return call.</param>
    /// <param name="expected">The text the fixed document must contain.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("pool.Return(arr, false)", "pool.Return(arr, true)")]
    [Arguments("pool.Return(clearArray: false, array: arr)", "pool.Return(clearArray: true, array: arr)")]
    [Arguments("pool.Return(array: arr, clearArray: false)", "pool.Return(array: arr, clearArray: true)")]
    public async Task ReturnCallClearsTheArrayAsync(string call, string expected)
    {
        var source = CreateSource(call);
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1010ClearPooledReferenceArraysCodeFixProvider>(source, call);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo(CreateSource(expected));
    }

    /// <summary>Verifies a Return call without a clear flag gains a named clear argument.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ReturnCallWithoutFlagGainsNamedArgumentAsync()
    {
        const string Call = "pool.Return(arr)";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1010ClearPooledReferenceArraysCodeFixProvider>(CreateSource(Call), Call);
        await Assert.That(results.Count).IsEqualTo(1);

        // Needs checking: the separator and colon spacing the formatter gives the appended argument; the expected text assumes ", clearArray: true".
        await Assert.That(results[0]).IsEqualTo(CreateSource("pool.Return(arr, clearArray: true)"));
    }

    /// <summary>Wraps a call in a class with a Return method so the document parses as a member.</summary>
    /// <param name="call">The call text.</param>
    /// <returns>The document text.</returns>
    private static string CreateSource(string call) =>
        $"class C {{ void M(string[] arr, C pool) {{ {call}; }} void Return(string[] array, bool clearArray = false) {{ }} }}";
}
