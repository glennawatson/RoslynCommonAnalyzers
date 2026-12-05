// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2274 code fix when the declaration is not followed by a test of its value.</summary>
public class Sst2274AsAssignmentToIsPatternCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside a local declaration, or on an as local that no if statement tests.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { void M(object o) { var x = o as string; } }", "var x = o as string;")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2274AsAssignmentToIsPatternCodeFixProvider>("SST2274", source, target);
}
