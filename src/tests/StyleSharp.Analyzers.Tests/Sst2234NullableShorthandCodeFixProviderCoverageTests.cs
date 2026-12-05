// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2234 code fix when the diagnostic is not on a one-argument generic name.</summary>
public class Sst2234NullableShorthandCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on a generic name with exactly one type argument.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { System.Collections.Generic.Dictionary<int, int> D; }", "Dictionary<int, int>")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2234NullableShorthandCodeFixProvider>("SST2234", source, target);
}
