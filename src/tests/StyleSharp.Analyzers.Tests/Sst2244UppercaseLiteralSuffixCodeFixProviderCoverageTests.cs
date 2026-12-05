// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2244 code fix when the reported literal has no lowercase suffix to change.</summary>
public class Sst2244UppercaseLiteralSuffixCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic that is not on a numeric literal with a lowercase suffix.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { int x = 1; }", "1")]
    [Arguments("class C { long x = 1L; }", "1L")]
    [Arguments("class C { string s = \"a\"; }", "\"a\"")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst2244UppercaseLiteralSuffixCodeFixProvider>("SST2244", source, target);
}
