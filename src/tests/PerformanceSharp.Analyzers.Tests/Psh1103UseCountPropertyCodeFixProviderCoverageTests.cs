// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1103UseCountPropertyCodeFixProvider"/> targets and property names.</summary>
public class Psh1103UseCountPropertyCodeFixProviderCoverageTests
{
    /// <summary>The Any call text the diagnostic span covers.</summary>
    private const string AnyCallTarget = "xs.Any()";

    /// <summary>The property name the diagnostic asks the fix to use.</summary>
    private const string LengthProperty = "Length";

    /// <summary>Verifies a diagnostic outside any invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutInvocationIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1103UseCountPropertyCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation without a member access registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InvocationWithoutMemberAccessIsIgnoredAsync()
    {
        const string Source = "class C { int M() => Count(); int Count() => 1; }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1103UseCountPropertyCodeFixProvider>(Source, "Count()");
    }

    /// <summary>Verifies a Count call without a property name falls back to the Count property.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CountCallWithoutPropertyUsesCountAsync()
    {
        const string Source = "class C { int M(System.Collections.Generic.List<int> xs) => xs.Count(); }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1103UseCountPropertyCodeFixProvider>(Source, "xs.Count()");
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { int M(System.Collections.Generic.List<int> xs) => xs.Count; }");
    }

    /// <summary>Verifies a property whose value is null falls back to the Count property.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NullPropertyValueUsesCountAsync()
    {
        const string Source = "class C { int M(System.Collections.Generic.List<int> xs) => xs.Count(); }";
        var setup = new StaleDiagnosticSetup { Properties = ImmutableDictionary<string, string?>.Empty.Add(Psh1103UseCountPropertyAnalyzer.PropertyNameKey, null), };
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1103UseCountPropertyCodeFixProvider>(Source, "xs.Count()", setup);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { int M(System.Collections.Generic.List<int> xs) => xs.Count; }");
    }

    /// <summary>Verifies an Any call becomes a comparison against zero using the named property.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AnyCallBecomesGreaterThanZeroAsync()
    {
        const string Source = "class C { bool M(int[] xs) => xs.Any(); }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1103UseCountPropertyCodeFixProvider>(Source, AnyCallTarget, CreateSetup(LengthProperty));
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { bool M(int[] xs) => xs.Length > 0; }");
    }

    /// <summary>Verifies a negated Any call becomes an equality test against zero.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NegatedAnyCallBecomesEqualsZeroAsync()
    {
        const string Source = "class C { bool M(int[] xs) => !xs.Any(); }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1103UseCountPropertyCodeFixProvider>(Source, AnyCallTarget, CreateSetup(LengthProperty));
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { bool M(int[] xs) => xs.Length == 0; }");
    }

    /// <summary>Verifies an Any call nested in a larger expression is parenthesized.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AnyCallInsideExpressionIsParenthesizedAsync()
    {
        const string Source = "class C { bool M(int[] xs, bool b) => b && xs.Any(); }";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1103UseCountPropertyCodeFixProvider>(Source, AnyCallTarget, CreateSetup(LengthProperty));
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("class C { bool M(int[] xs, bool b) => b && (xs.Length > 0); }");
    }

    /// <summary>Creates a setup whose diagnostic names the property to use.</summary>
    /// <param name="propertyName">The property name.</param>
    /// <returns>The setup.</returns>
    private static StaleDiagnosticSetup CreateSetup(string propertyName) => new()
    {
        Properties = ImmutableDictionary<string, string?>.Empty.Add(Psh1103UseCountPropertyAnalyzer.PropertyNameKey, propertyName),
    };
}
