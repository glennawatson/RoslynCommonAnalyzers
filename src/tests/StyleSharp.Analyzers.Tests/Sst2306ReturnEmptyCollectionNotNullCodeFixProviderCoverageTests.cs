// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST2306 code fix against diagnostics whose replacement cannot be used.</summary>
public class Sst2306ReturnEmptyCollectionNotNullCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST2306";

    /// <summary>The source with a null return marked.</summary>
    private const string NullReturnSource = "class C { object M() { return [|null|]; } }";

    /// <summary>Checks the fix ignores a diagnostic with no replacement property or a target that is not null.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments(NullReturnSource)]
    [Arguments("class C { object M() { return [|1|]; } }")]
    public Task DiagnosticWithoutUsableReplacementIsIgnoredAsync(string markedSource) =>
        StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2306ReturnEmptyCollectionNotNullCodeFixProvider>(markedSource, DiagnosticId);

    /// <summary>Checks the fix ignores a replacement expression that does not bind to a type.</summary>
    /// <param name="replacement">The replacement text stored on the diagnostic.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("default")]
    [Arguments("new Missing.Type()")]
    public async Task ReplacementThatDoesNotBindIsIgnoredAsync(string replacement)
    {
        var properties = ImmutableDictionary<string, string?>.Empty.Add(Sst2306ReturnEmptyCollectionNotNullAnalyzer.ReplacementKey, replacement);
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2306ReturnEmptyCollectionNotNullCodeFixProvider>(NullReturnSource, DiagnosticId, properties);
    }

    /// <summary>Checks the fix ignores a collection expression replacement when the language version cannot parse one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CollectionExpressionIsIgnoredBeforeCSharp12Async()
    {
        var properties = ImmutableDictionary<string, string?>.Empty.Add(Sst2306ReturnEmptyCollectionNotNullAnalyzer.ReplacementKey, "[]");
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst2306ReturnEmptyCollectionNotNullCodeFixProvider>(
            NullReturnSource,
            DiagnosticId,
            properties,
            LanguageVersion.CSharp11);
    }
}
