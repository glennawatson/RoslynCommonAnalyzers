// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1222UseSpanBasedConcatCodeFixProvider"/> targets.</summary>
public class Psh1222UseSpanBasedConcatCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1222UseSpanBasedConcatCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation that is not a string concatenation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonConcatInvocationIsIgnoredAsync()
    {
        const string Source = "class C { void M() { Foo(1); } void Foo(int x) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1222UseSpanBasedConcatCodeFixProvider>(Source, "Foo(1)");
    }

    /// <summary>Verifies no fix is offered when the span rewrite does not bind to a static <c>string.Concat</c> returning a string.</summary>
    /// <param name="concat">The <c>Concat</c> member the receiver type declares.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("public string Concat(System.ReadOnlySpan<char> a, System.ReadOnlySpan<char> b) => \"\";")]
    [Arguments("public static int Concat(System.ReadOnlySpan<char> a, System.ReadOnlySpan<char> b) => 0;")]
    [Arguments("public static string Concat(System.ReadOnlySpan<char> a, System.ReadOnlySpan<char> b) => \"\";")]
    public async Task RewriteBindingToOtherConcatIsIgnoredAsync(string concat)
    {
        const string Call = "S.Concat(a.Substring(1), b)";
        var source = $"class S {{ {concat} }} class C {{ S S = new S(); object M(string a, string b) => {Call}; }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1222UseSpanBasedConcatCodeFixProvider>(source, Call);
    }

    /// <summary>Verifies no fix is offered when the project has no references, so the span rewrite cannot bind at all.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ProjectWithoutReferencesIsIgnoredAsync()
    {
        const string Call = "string.Concat(a.Substring(1), b)";
        const string Source = $"class C {{ string M(string a, string b) => {Call}; }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1222UseSpanBasedConcatCodeFixProvider>(Source, Call, new() { References = [] });
    }
}
