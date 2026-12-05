// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1208Utf8LiteralCodeFixProvider"/> targets and argument shapes.</summary>
public class Psh1208Utf8LiteralCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1208Utf8LiteralCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation that is not an encoding GetBytes call registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonEncodingInvocationIsIgnoredAsync()
    {
        const string Source = "class C { void M() { Foo(\"a\"); } void Foo(string s) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1208Utf8LiteralCodeFixProvider>(Source, "Foo(\"a\")");
    }

    /// <summary>Verifies arguments that are not convertible constants register nothing and edit nothing.</summary>
    /// <param name="call">The GetBytes call.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("Encoding.UTF8.GetBytes(s)")]
    [Arguments("Encoding.ASCII.GetBytes(\"é\")")]
    public async Task UnconvertibleArgumentIsIgnoredAsync(string call)
    {
        var source = $"using System.Text; class C {{ byte[] M(string s) => {call}; }}";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1208Utf8LiteralCodeFixProvider>(source, call);
    }

    /// <summary>Verifies a named constant is rewritten to a formatted u8 literal over a byte array.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConstantArgumentBecomesLiteralToArrayAsync()
    {
        const string Call = "Encoding.UTF8.GetBytes(K)";
        const string Source = $"using System.Text; class C {{ const string K = \"ab\"; byte[] M() => {Call}; }}";
        var results = await StaleDiagnosticCodeFixRunner.RegisterAsync<Psh1208Utf8LiteralCodeFixProvider>(Source, Call);
        await Assert.That(results.Count).IsEqualTo(1);
        await Assert.That(results[0]).IsEqualTo("using System.Text; class C { const string K = \"ab\"; byte[] M() => \"ab\"u8.ToArray(); }");
    }
}
