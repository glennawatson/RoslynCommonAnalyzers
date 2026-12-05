// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2439 code fix against diagnostics with missing or unusable properties.</summary>
public class Sst2439ExceptionAsTemplateArgumentCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2439";

    /// <summary>The source holding one logger call with the exception as an argument.</summary>
    private const string CallSource = "class C { void M(object l) { l.Log(\"x\", [|1|]); } }";

    /// <summary>Checks the fix ignores diagnostics outside a call argument or lacking usable properties.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <param name="insert">The insert index property, or <see langword="null"/> to omit it.</param>
    /// <param name="tail">The tail start property, or <see langword="null"/> to omit it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class C|] { }", "1", "1")]
    [Arguments("class C { C(int a) { } void M() { new C([|1|]); } }", "0", "0")]
    [Arguments(CallSource, null, "1")]
    [Arguments(CallSource, "1", null)]
    [Arguments(CallSource, "-1", "1")]
    [Arguments(CallSource, "9", "1")]
    public async Task UnusableDiagnosticIsIgnoredAsync(string markedSource, string? insert, string? tail)
    {
        var properties = ImmutableDictionary<string, string?>.Empty;
        properties = insert is null ? properties : properties.Add(LoggerCallAnalyzer.InsertIndexKey, insert);
        properties = tail is null ? properties : properties.Add(LoggerCallAnalyzer.TailStartKey, tail);
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2439ExceptionAsTemplateArgumentCodeFixProvider>(markedSource, DiagnosticId, properties);
    }
}
