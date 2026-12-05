// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1490 code fix when the reported entry cannot be trimmed from its base list.</summary>
public class Sst1490RedundantBaseListEntryCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on a base-list entry, or on a list with a single entry.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C : System.IDisposable { public void Dispose() { } }", "System.IDisposable")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1490RedundantBaseListEntryCodeFixProvider>("SST1490", source, target);
}
