// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2426 code fix against diagnostics that do not point at a typed parameter.</summary>
public class Sst2426OverrideChangesParamsCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2426";

    /// <summary>Checks the fix ignores diagnostics outside a parameter and parameters that have no type.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { void M() { System.Action<int> f = [|a|] => { }; } }")]
    public Task DiagnosticWithoutTypedParameterIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2426OverrideChangesParamsCodeFixProvider>(markedSource, DiagnosticId);
}
