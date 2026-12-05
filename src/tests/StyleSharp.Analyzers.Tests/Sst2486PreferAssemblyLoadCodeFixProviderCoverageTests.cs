// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2486 code fix against diagnostics that do not point at a LoadWithPartialName call.</summary>
public class Sst2486PreferAssemblyLoadCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2486";

    /// <summary>Checks the fix ignores diagnostics outside an invocation, plain calls and calls to other members.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { void G() { } void M() { [|G()|]; } }")]
    [Arguments("class C { void Load() { } void M(C x) { [|x.Load()|]; } }")]
    public Task OtherCallsAreIgnoredAsync(string markedSource) => StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2486PreferAssemblyLoadCodeFixProvider>(markedSource, DiagnosticId);
}
