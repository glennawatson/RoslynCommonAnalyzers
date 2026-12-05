// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1497 code fix when the diagnostic is not on a removable local.</summary>
public class Sst1497UnusedLocalCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix offers nothing for a diagnostic on a token that is not a local declaration.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M() { } }", "void")]
    public Task StaleDiagnosticRegistersNoFixAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoRegistrationAsync<Sst1497UnusedLocalCodeFixProvider>("SST1497", source, target);
}
