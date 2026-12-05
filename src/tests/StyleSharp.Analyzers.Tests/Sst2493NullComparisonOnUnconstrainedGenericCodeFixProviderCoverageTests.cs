// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2493 code fix against diagnostics that do not point at a null comparison.</summary>
public class Sst2493NullComparisonOnUnconstrainedGenericCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2493";

    /// <summary>Checks the fix ignores diagnostics outside a binary expression and comparisons that do not involve null.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { bool M<T>(T a, T b) { return [|a == b|]; } }")]
    [Arguments("class C { int M(int a, int b) { return [|a + b|]; } }")]
    public Task NonNullComparisonIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2493NullComparisonOnUnconstrainedGenericCodeFixProvider>(markedSource, DiagnosticId);
}
