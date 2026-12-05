// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1419PreferBuiltInTimeZoneCodeFixProvider"/> targets.</summary>
public class Psh1419PreferBuiltInTimeZoneCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not an invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonInvocationTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1419PreferBuiltInTimeZoneCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation of an unrelated method registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnrelatedInvocationIsIgnoredAsync()
    {
        const string Source = "class C { void M() { Foo(\"x\"); } void Foo(string s) { } }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1419PreferBuiltInTimeZoneCodeFixProvider>(Source, "Foo(\"x\")");
    }
}
