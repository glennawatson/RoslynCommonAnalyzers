// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1223UseCompositeFormatCodeFixProvider"/> targets.</summary>
public class Psh1223UseCompositeFormatCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any invocation registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutInvocationIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1223UseCompositeFormatCodeFixProvider>(Source, Source, includeBatch: false);
    }

    /// <summary>Verifies an invocation that is not a format call registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonFormatInvocationIsIgnoredAsync()
    {
        const string Source = "class C { void M() { Foo(1); } void Foo(int x) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1223UseCompositeFormatCodeFixProvider>(Source, "Foo(1)", includeBatch: false);
    }

    /// <summary>Verifies a format call outside any type body registers nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FormatCallWithoutOwningTypeIsIgnoredAsync()
    {
        const string Source = "System.Console.WriteLine(string.Format(\"{0}\", 1));";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1223UseCompositeFormatCodeFixProvider>(Source, "string.Format(\"{0}\", 1)", includeBatch: false);
    }
}
