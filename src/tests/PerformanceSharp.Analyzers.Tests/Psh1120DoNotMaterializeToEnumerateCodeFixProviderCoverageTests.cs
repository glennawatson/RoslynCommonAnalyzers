// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1120DoNotMaterializeToEnumerateCodeFixProvider"/> targets.</summary>
public class Psh1120DoNotMaterializeToEnumerateCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutInvocationIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1120DoNotMaterializeToEnumerateCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation that is not a materializing call registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonMaterializingInvocationIsIgnoredAsync()
    {
        const string Source = "class C { object M(int[] xs) => xs.First(); }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1120DoNotMaterializeToEnumerateCodeFixProvider>(Source, "xs.First()");
    }
}
