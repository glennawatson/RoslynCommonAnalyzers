// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the empty-parentheses removal fix when the reported shape has no parentheses to remove.</summary>
public class RedundantParenthesesCodeFixProviderCoverageTests
{
    /// <summary>Verifies the fix declines a diagnostic with no anonymous method or attribute argument list to strip.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the stale diagnostic covers.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("class C { }", "class C")]
    [Arguments("[System.Obsolete] class C { }", "Obsolete")]
    [Arguments("class C { System.Action A = delegate { }; }", "delegate")]
    public Task StaleDiagnosticIsDeclinedAsync(string source, string target) =>
        Batch05StaleDiagnosticHarness.VerifyNoFixAsync<RedundantParenthesesCodeFixProvider>("SST1417", source, target);
}
