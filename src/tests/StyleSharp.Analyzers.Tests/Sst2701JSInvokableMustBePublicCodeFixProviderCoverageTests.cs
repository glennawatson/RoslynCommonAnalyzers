// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2701 code fix against diagnostics that are not on a method it can make public.</summary>
public class Sst2701JSInvokableMustBePublicCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2701";

    /// <summary>Checks the fix ignores diagnostics outside a method and explicit interface implementations.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("interface I { void M(); } class C : I { void I.[|M|]() { } }")]
    public Task NonPublicisableTargetIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2701JSInvokableMustBePublicCodeFixProvider>(markedSource, DiagnosticId);
}
