// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2270 code fix when the array creation cannot be flipped.</summary>
public class Sst2270ArrayCreationTypeStyleCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic outside an array creation, or on an explicit creation with no initializer.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { int[] A = new int[3]; }", "new int[3]")]
    [Arguments("class C { object A = new[] { new { X = 1 } }; }", "new[]")]
    [Arguments("class C { object[] A = new object[] { 1 }; }", "new object[]")]
    public async Task StaleDiagnosticIsDeclinedAsync(string source, string target)
    {
        await Batch05StaleDiagnosticHarness.VerifyNoRegistrationSemanticAsync<Sst2270ArrayCreationTypeStyleCodeFixProvider>("SST2270", source, target);
        await Batch05StaleDiagnosticHarness.VerifyNoBatchEditAsync<Sst2270ArrayCreationTypeStyleCodeFixProvider>("SST2270", source, target);
    }
}
