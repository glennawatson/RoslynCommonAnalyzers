// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the stale-diagnostic path of the conditional-on-new-line code fix.</summary>
public class Sst1146ConditionalOnNewLineCodeFixProviderCoverageTests
{
    /// <summary>Verifies a diagnostic that is not on an if keyword produces no edit.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task DiagnosticOnAnotherTokenProducesNoEditAsync()
    {
        const string Source = "class C { int x; }";
        var tree = CSharpSyntaxTree.ParseText(Source);
        var root = await tree.GetRootAsync();
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, "SST1146", "int x");
        var changes = new List<TextChange>();
        Sst1146ConditionalOnNewLineCodeFixProvider.RegisterTextChanges(await tree.GetTextAsync(), root, diagnostic, changes);
        await Assert.That(changes.Count).IsEqualTo(0);
        await StaleDiagnosticCodeFixProbe.AssertIgnoredAsync<Sst1146ConditionalOnNewLineCodeFixProvider>("class [|C|] { }", "SST1146");
    }
}
