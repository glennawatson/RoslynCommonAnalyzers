// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1712 code fix against diagnostics that are not a receiver of a static-only extension block.</summary>
public class Sst1712UnusableReceiverNameCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST1712";

    /// <summary>Checks the fix ignores parameters that are not the receiver of an extension block that holds only static members.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { void M(int [|x|]) { } }")]
    [Arguments("class C(int [|x|]) { }")]
    [Arguments("class C { void M() { System.Action<int> f = [|a|] => { }; } }")]
    [Arguments("static class E { extension(int [|x|]) { public int P => x; } }")]
    public Task NonReceiverParameterIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst1712UnusableReceiverNameCodeFixProvider>(markedSource, DiagnosticId);
}
