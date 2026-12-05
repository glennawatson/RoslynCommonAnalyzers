// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2332 code fix against properties that have no getter to keep.</summary>
public class Sst2332PrivateSetterOnlyWrittenDuringConstructionCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2332";

    /// <summary>Checks the fix ignores diagnostics outside a property, expression-bodied properties and setter-only properties.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { int [|P|] => 1; }")]
    [Arguments("class C { int P { [|set|] { } } }")]
    public Task PropertyWithoutGetterIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2332PrivateSetterOnlyWrittenDuringConstructionCodeFixProvider>(markedSource, DiagnosticId);
}
