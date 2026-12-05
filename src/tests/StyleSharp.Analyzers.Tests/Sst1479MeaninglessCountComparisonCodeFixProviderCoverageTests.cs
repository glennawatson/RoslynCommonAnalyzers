// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1479 code fix when the reported comparison no longer folds to a constant.</summary>
public class Sst1479MeaninglessCountComparisonCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on a binary expression, or on one that does not fold.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { bool M(int x) => x == 1; }", "x == 1")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1479MeaninglessCountComparisonCodeFixProvider>("SST1479", source, target);
}
