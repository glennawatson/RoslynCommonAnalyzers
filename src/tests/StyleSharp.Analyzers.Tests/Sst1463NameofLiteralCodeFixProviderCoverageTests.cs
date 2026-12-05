// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST1463 code fix when the reported literal cannot become a nameof expression.</summary>
public class Sst1463NameofLiteralCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a node that is not a usable string literal.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("class C { int x = 1; }", "1")]
    [Arguments("class C { string s = \"\"; }", "\"\"")]
    [Arguments("class C { string s = \"a b\"; }", "\"a b\"")]
    [Arguments("class C { string s = \"class\"; }", "\"class\"")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<Sst1463NameofLiteralCodeFixProvider>("SST1463", source, target);
}
