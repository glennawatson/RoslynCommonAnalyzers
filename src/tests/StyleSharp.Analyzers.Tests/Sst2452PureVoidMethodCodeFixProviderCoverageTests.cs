// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2452 code fix against diagnostics that do not point at a removable Pure attribute.</summary>
public class Sst2452PureVoidMethodCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2452";

    /// <summary>Checks the fix ignores diagnostics outside a Pure attribute or on a member that is not a method.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { [[|Obsolete|]] void M() { } }")]
    [Arguments("class C { [[|Pure|]] int P => 0; }")]
    public Task DiagnosticWithoutRemovablePureAttributeIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2452PureVoidMethodCodeFixProvider>(markedSource, DiagnosticId);
}
