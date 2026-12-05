// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2447 code fix against diagnostics that do not point at a comparison of a difference.</summary>
public class Sst2447DifferenceComparedToZeroCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2447";

    /// <summary>Checks the fix ignores diagnostics outside a binary expression and comparisons with no subtraction.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { bool M(int a, int b) { return [|a == b|]; } }")]
    [Arguments("class C { bool M(int a, int b) { return [|(a) == (b)|]; } }")]
    public Task ComparisonWithoutSubtractionIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2447DifferenceComparedToZeroCodeFixProvider>(markedSource, DiagnosticId);
}
