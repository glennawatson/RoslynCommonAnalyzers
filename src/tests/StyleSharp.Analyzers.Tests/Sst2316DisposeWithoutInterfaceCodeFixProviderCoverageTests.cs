// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2316 code fix against diagnostics that do not carry an interface to add.</summary>
public class Sst2316DisposeWithoutInterfaceCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2316";

    /// <summary>Checks the fix ignores diagnostics outside a type and types whose diagnostic has no interface.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|using System;|] class C { }")]
    [Arguments("class [|C|] { }")]
    public Task DiagnosticWithoutInterfaceIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2316DisposeWithoutInterfaceCodeFixProvider>(markedSource, DiagnosticId);

    /// <summary>Checks the fix ignores a diagnostic whose interface property has no value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DiagnosticWithNullInterfaceIsIgnoredAsync()
    {
        var properties = ImmutableDictionary<string, string?>.Empty.Add(Sst2316DisposeWithoutInterfaceAnalyzer.InterfaceKey, null);
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2316DisposeWithoutInterfaceCodeFixProvider>("class [|C|] { }", DiagnosticId, properties);
    }
}
