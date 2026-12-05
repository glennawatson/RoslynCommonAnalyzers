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
}
