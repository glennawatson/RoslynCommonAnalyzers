// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1448 code fix when the reported argument cannot be removed safely.</summary>
public class Sst1448CallerInfoArgumentCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on an argument, or on a positional argument that is not last.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M(int a, int b) { M(1, 2); } }", "1")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1448CallerInfoArgumentCodeFixProvider>("SST1448", source, target);
}
