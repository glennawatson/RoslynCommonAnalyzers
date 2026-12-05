// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1202StringBuilderAppendCharCodeFixProvider"/> targets.</summary>
public class Psh1202StringBuilderAppendCharCodeFixProviderCoverageTests
{
    /// <summary>Verifies a target that is not a single-character literal registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task NonLiteralTargetIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1202StringBuilderAppendCharCodeFixProvider>(Source, Source);
    }
}
