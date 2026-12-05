// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2255 code fix when the diagnostic is not on a null-or-empty test.</summary>
public class Sst2255UseIsNullOrEmptyCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a logical expression, or on one that is not a null-or-empty test.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { bool M(string s) => s == null || s.Length == 1; }", "s == null || s.Length == 1")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2255UseIsNullOrEmptyCodeFixProvider>("SST2255", source, target);
}
