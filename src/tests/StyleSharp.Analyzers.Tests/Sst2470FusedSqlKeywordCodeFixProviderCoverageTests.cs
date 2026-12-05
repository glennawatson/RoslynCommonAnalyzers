// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2470 code fix against diagnostics it cannot rewrite.</summary>
public class Sst2470FusedSqlKeywordCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2470";

    /// <summary>Checks the fix ignores diagnostics outside a fused concatenation or whose right literal cannot take a leading space.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { int M() { return [|1 - 2|]; } }")]
    [Arguments("class C { string M() { return [|\"a\" + \"b\"|]; } }")]
    [Arguments("class C { string M() { return [|\"SELECT a FROM t\" + @\"WHERE x = 1\"|]; } }")]
    [Arguments("class C { string M() { return [|\"SELECT a FROM t\" + \"\"\"WHERE x = 1\"\"\"|]; } }")]
    public Task UnfixableConcatenationIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2470FusedSqlKeywordCodeFixProvider>(markedSource, DiagnosticId);
}
