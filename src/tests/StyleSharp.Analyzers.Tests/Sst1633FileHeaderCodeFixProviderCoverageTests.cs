// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the SST1633 code fix against missing headers, Windows line endings and unusual leading trivia.</summary>
public class Sst1633FileHeaderCodeFixProviderCoverageTests
{
    /// <summary>The diagnostic identifier the fix handles.</summary>
    private const string DiagnosticId = "SST1633";

    /// <summary>Checks the fix registers nothing and changes nothing when the diagnostic carries no header text.</summary>
    /// <param name="includeProperty">Whether the header property is present on the diagnostic.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task DiagnosticWithoutHeaderIsIgnoredAsync(bool includeProperty)
    {
        var properties = includeProperty
            ? ImmutableDictionary<string, string?>.Empty.Add(FileHeaderHelper.HeaderProperty, string.Empty)
            : ImmutableDictionary<string, string?>.Empty;
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst1633FileHeaderCodeFixProvider>("[||]class C { }", DiagnosticId, properties);
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            "[||]class C { }",
            DiagnosticId,
            properties,
            Sst1633FileHeaderCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes).IsEmpty();
    }

    /// <summary>Checks the header is written with the document's line ending and replaces only an existing header comment.</summary>
    /// <param name="markedSource">The source with an empty diagnostic span marked.</param>
    /// <param name="expectedLength">The length of the span the change replaces.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[||]// old\r\nclass C { }\r\n", 8)]
    [Arguments("[||]#region R\r\nclass C { }\r\n#endregion\r\n", 0)]
    [Arguments("[||]\r\nclass C { }\r\n", 0)]
    public async Task HeaderUsesDocumentLineEndingAsync(string markedSource, int expectedLength)
    {
        var properties = ImmutableDictionary<string, string?>.Empty.Add(FileHeaderHelper.HeaderProperty, "// Line1\n// Line2");
        var changes = await StaleDiagnosticCodeFixProbe.CollectTextChangesAsync(
            markedSource,
            DiagnosticId,
            properties,
            Sst1633FileHeaderCodeFixProvider.RegisterTextChanges);
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0].NewText).IsEqualTo("// Line1\r\n// Line2\r\n");
        await Assert.That(changes[0].Span.Start).IsEqualTo(0);
        await Assert.That(changes[0].Span.Length).IsEqualTo(expectedLength);
    }
}
