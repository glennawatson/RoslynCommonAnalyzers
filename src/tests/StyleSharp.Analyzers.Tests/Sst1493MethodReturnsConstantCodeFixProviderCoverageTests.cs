// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1493 code fix when the method cannot become a get-only property.</summary>
public class Sst1493MethodReturnsConstantCodeFixProviderCoverageTests
{
    /// <summary>The declaration of the parameterless method the diagnostic points at.</summary>
    private const string LimitDeclaration = "int Limit()";

    /// <summary>Verifies the fix offers nothing when the diagnostic is not in a method.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOutsideMethodIsDeclinedAsync() => AssertNoActionAsync("class C { }", "class C");

    /// <summary>Verifies the fix offers nothing when an overload would collide with the property name.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OverloadedMethodIsDeclinedAsync() => AssertNoActionAsync("class C { int Limit() => 5; int Limit(int x) => x; }", LimitDeclaration);

    /// <summary>Verifies the fix offers nothing when a call site cannot become a property read.</summary>
    /// <param name="source">The document text.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { int Limit() => 5; void M() { System.Func<int> f = Limit; } }")]
    [Arguments("class C { int Limit() => 5; void M() { Limit(); } }")]
    [Arguments("class C { int Limit() => 5; string M() => nameof(Limit); }")]
    public Task UnrewritableCallSiteIsDeclinedAsync(string source) => AssertNoActionAsync(source, LimitDeclaration);

    /// <summary>Verifies the fix offers nothing when the method body is not a constant.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonConstantBodyIsDeclinedAsync() => AssertNoActionAsync("class C { int Limit(int x) => x; }", "int Limit(int x)");

    /// <summary>Verifies the fix offers nothing when the body names a value that is not a compile-time constant.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonConstantNamedValueIsDeclinedAsync() =>
        AssertNoActionAsync("class C { static readonly int Max = 5; int Limit() => Max; }", LimitDeclaration);

    /// <summary>Checks the provider registers no action for a diagnostic on the given text.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    private static async Task AssertNoActionAsync(string source, string target)
    {
        using var workspace = new AdhocWorkspace();
        var document = Batch05StaleDiagnosticHarness.CreateDocument(workspace, source);
        var root = (await document.GetSyntaxRootAsync())!;
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, "SST1493", target);
        var actions = new List<CodeAction>();

        var provider = Activator.CreateInstance<Sst1493MethodReturnsConstantCodeFixProvider>()!;
        await provider.RegisterCodeFixesAsync(
            new(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));

        await Assert.That(actions.Count).IsEqualTo(0);
    }
}
