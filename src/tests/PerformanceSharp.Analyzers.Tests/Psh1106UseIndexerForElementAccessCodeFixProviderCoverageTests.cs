// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1106UseIndexerForElementAccessCodeFixProvider"/> receiver shapes.</summary>
public class Psh1106UseIndexerForElementAccessCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1106UseIndexerForElementAccessCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies Last over receivers that are not simple names registers nothing and edits nothing.</summary>
    /// <param name="receiver">The receiver text.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("Make()")]
    [Arguments("a.B<int>")]
    [Arguments("a.Make()")]
    [Arguments("a!")]
    public async Task LastOverComplexReceiverIsIgnoredAsync(string receiver)
    {
        var call = $"{receiver}.Last()";
        var source = $"class C {{ object M(C a) => {call}; }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1106UseIndexerForElementAccessCodeFixProvider>(source, call);
    }

    /// <summary>Verifies Last over a dotted name of simple identifiers becomes an indexer from the end.</summary>
    /// <param name="receiver">The receiver text.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("a.B")]
    [Arguments("a.B.C")]
    [Arguments("this.B")]
    public async Task LastOverDottedReceiverUsesCountAsync(string receiver)
    {
        var call = $"{receiver}.Last()";
        var source = $"class C {{ object M(C a) => {call}; }}";
        var setup = new StaleDiagnosticSetup { Properties = ImmutableDictionary<string, string?>.Empty.Add(Psh1106UseIndexerForElementAccessAnalyzer.CountSourceKey, "Length"), };
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1106UseIndexerForElementAccessCodeFixProvider>(source, call, setup);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo($"class C {{ object M(C a) => {receiver}[{receiver}.Length - 1]; }}");
    }

    /// <summary>Verifies the count property defaults to Count when the diagnostic names none.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LastWithoutCountSourceUsesCountAsync()
    {
        const string Source = "class C { object M(C a) => a.Last(); }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1106UseIndexerForElementAccessCodeFixProvider>(Source, "a.Last()");
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { object M(C a) => a[a.Count - 1]; }");
    }

    /// <summary>Verifies First and ElementAt become indexer reads.</summary>
    /// <param name="call">The call text.</param>
    /// <param name="expected">The indexer text the fixed document contains.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("a.First()", "a[0]")]
    [Arguments("a.ElementAt(2)", "a[2]")]
    public async Task FirstAndElementAtBecomeIndexersAsync(string call, string expected)
    {
        var source = $"class C {{ object M(C a) => {call}; }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1106UseIndexerForElementAccessCodeFixProvider>(source, call);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo($"class C {{ object M(C a) => {expected}; }}");
    }
}
