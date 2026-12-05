// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1124UseLinkedListEndPropertyCodeFixProvider"/> targets.</summary>
public class Psh1124UseLinkedListEndPropertyCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic outside any invocation registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetWithoutInvocationIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1124UseLinkedListEndPropertyCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies an invocation that is not an end-node extension call registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonEndInvocationIsIgnoredAsync()
    {
        const string Source = "class C { object M(int[] xs) => xs.Skip(1); }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1124UseLinkedListEndPropertyCodeFixProvider>(Source, "xs.Skip(1)");
    }
}
