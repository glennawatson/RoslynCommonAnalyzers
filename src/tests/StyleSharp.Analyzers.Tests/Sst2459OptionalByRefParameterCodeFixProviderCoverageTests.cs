// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2459 code fix against diagnostics that do not point at an Optional attribute on a parameter.</summary>
public class Sst2459OptionalByRefParameterCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2459";

    /// <summary>Checks the fix ignores diagnostics outside an attribute and attributes on members other than parameters.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("[|class C|] { }")]
    [Arguments("class C { [[|Optional|]] void M() { } }")]
    public Task DiagnosticWithoutParameterAttributeIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2459OptionalByRefParameterCodeFixProvider>(markedSource, DiagnosticId);
}
