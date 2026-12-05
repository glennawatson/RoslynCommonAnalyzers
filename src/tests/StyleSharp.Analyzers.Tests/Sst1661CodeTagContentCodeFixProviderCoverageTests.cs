// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1661 code fix against diagnostics with no element or no target tag.</summary>
public class Sst1661CodeTagContentCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST1661";

    /// <summary>Checks the fix registers nothing and changes nothing for a stale diagnostic.</summary>
    /// <param name="markedSource">The source with the diagnostic span marked.</param>
    /// <param name="target">The target tag property, or <see langword="null"/> to omit it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[|class C|] { }", "c")]
    [Arguments("/// <c>[|x|]</c>\nclass C { }", null)]
    [Arguments("/// <c>[|x|]</c>\nclass C { }", "")]
    public async Task StaleDiagnosticIsIgnoredAsync(string markedSource, string? target)
    {
        var properties = target is null
            ? ImmutableDictionary<string, string?>.Empty
            : ImmutableDictionary<string, string?>.Empty.Add(Sst1661CodeTagContentAnalyzer.TargetTagKey, target);
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst1661CodeTagContentCodeFixProvider>(markedSource, DiagnosticId, properties);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            properties,
            Sst1661CodeTagContentCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }
}
