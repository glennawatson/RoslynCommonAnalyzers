// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1529 code fix against chain links it cannot move.</summary>
public class Sst1529NullConditionalNewLineCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier used for the diagnostic.</summary>
    private const string DiagnosticId = "SST1529";

    /// <summary>Verifies the fix registers nothing when the link is not a chain link or the line breaks do not need moving.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <param name="breakBefore">The break_before property, or <see langword="null"/> to omit it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class|] C { }", null)]
    [Arguments("class C { int M(C a) => a[|.|]Name; }", null)]
    [Arguments("class C { int M(C a) => a[|.|]\nName; }", null)]
    [Arguments("class C { int M(C a) => a\n[|.|]Name; }", "true")]
    public async Task UnmovableLinkIsIgnoredAsync(string markedSource, string? breakBefore)
    {
        var properties = breakBefore is null
            ? ImmutableDictionary<string, string?>.Empty
            : ImmutableDictionary<string, string?>.Empty.Add(LayoutHelpers.BreakBeforeProperty, breakBefore);
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst1529NullConditionalNewLineCodeFixProvider>(markedSource, DiagnosticId, properties);
    }
}
