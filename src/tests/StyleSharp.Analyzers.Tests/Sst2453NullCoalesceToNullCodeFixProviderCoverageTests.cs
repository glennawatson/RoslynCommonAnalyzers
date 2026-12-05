// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2453 code fix against diagnostics that do not point at a null-coalescing expression.</summary>
public class Sst2453NullCoalesceToNullCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2453";

    /// <summary>Checks the fix ignores diagnostics outside a binary expression and binary expressions that are not coalesces.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { int M(int a, int b) { return [|a + b|]; } }")]
    public Task NonCoalesceTargetIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2453NullCoalesceToNullCodeFixProvider>(markedSource, DiagnosticId);
}
