// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2438 code fix against diagnostics with missing or unusable properties.</summary>
public class Sst2438ExceptionDiscardedInCatchCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2438";

    /// <summary>The source holding one logger call.</summary>
    private const string CallSource = "class C { void M(object l) { [|l.Log(\"x\", 1)|]; } }";

    /// <summary>Checks the fix ignores diagnostics that are outside a call or lack usable properties.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <param name="name">The exception name property, or <see langword="null"/> to omit it.</param>
    /// <param name="insert">The insert index property, or <see langword="null"/> to omit it.</param>
    /// <param name="tail">The tail start property, or <see langword="null"/> to omit it.</param>
    /// <param name="degraded">The degraded argument property, or <see langword="null"/> to omit it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class C|] { }", "ex", "1", "1", "0")]
    [Arguments(CallSource, null, "1", "1", "0")]
    [Arguments(CallSource, "", "1", "1", "0")]
    [Arguments(CallSource, "ex", null, "1", "0")]
    [Arguments(CallSource, "ex", "1", null, "0")]
    [Arguments(CallSource, "ex", "1", "1", null)]
    [Arguments(CallSource, "ex", "-1", "1", "0")]
    [Arguments(CallSource, "ex", "9", "1", "0")]
    public async Task UnusableDiagnosticIsIgnoredAsync(string markedSource, string? name, string? insert, string? tail, string? degraded)
    {
        var properties = ImmutableDictionary<string, string?>.Empty;
        properties = Add(properties, LoggerCallAnalyzer.ExceptionNameKey, name);
        properties = Add(properties, LoggerCallAnalyzer.InsertIndexKey, insert);
        properties = Add(properties, LoggerCallAnalyzer.TailStartKey, tail);
        properties = Add(properties, LoggerCallAnalyzer.DegradedArgumentKey, degraded);
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2438ExceptionDiscardedInCatchCodeFixProvider>(markedSource, DiagnosticId, properties);
    }

    /// <summary>Adds a property when it has a value.</summary>
    /// <param name="properties">The properties so far.</param>
    /// <param name="key">The property key.</param>
    /// <param name="value">The property value, or <see langword="null"/> to skip it.</param>
    /// <returns>The properties including the new entry when one was given.</returns>
    private static ImmutableDictionary<string, string?> Add(ImmutableDictionary<string, string?> properties, string key, string? value) =>
        value is null ? properties : properties.Add(key, value);
}
