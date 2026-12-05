// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2259 code fix when the reported token is not a stray type semicolon.</summary>
public class Sst2259RemoveStrayEmptyStatementCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a token that is not a semicolon, a semicolon of a member, or the semicolon of a bodiless record.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { int x; }", ";")]
    [Arguments("record R(int A);", ";")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2259RemoveStrayEmptyStatementCodeFixProvider>("SST2259", source, target);
}
