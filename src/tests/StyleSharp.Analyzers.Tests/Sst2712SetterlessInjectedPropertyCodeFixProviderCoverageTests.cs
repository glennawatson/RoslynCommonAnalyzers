// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2712 code fix against properties that need no setter.</summary>
public class Sst2712SetterlessInjectedPropertyCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2712";

    /// <summary>Checks the fix ignores diagnostics outside a property and properties that already have a setter or a body.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { int [|P|] => 1; }")]
    [Arguments("class C { int [|P|] { get; set; } }")]
    [Arguments("class C { int [|P|] { get; init; } }")]
    [Arguments("class C { int [|P|] { get { return 1; } } }")]
    public Task PropertyThatNeedsNoSetterIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2712SetterlessInjectedPropertyCodeFixProvider>(markedSource, DiagnosticId);
}
