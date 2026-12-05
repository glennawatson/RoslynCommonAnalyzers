// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the mixed tab and space path of the spacing code fix.</summary>
public class SpacingCodeFixProviderCoverageTests
{
    /// <summary>Verifies a whitespace run holding both spaces and tabs has only its tabs expanded.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task MixedTabsAndSpacesKeepTheirSpacesAsync()
    {
        const string Source = "class C {\n \t int x;\n}";
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("SpacingMixed", LanguageNames.CSharp).AddDocument("Test.cs", Source);
        const string Run = " \t ";
        var span = new TextSpan(Source.IndexOf(Run, StringComparison.Ordinal), Run.Length);
        var changed = await SpacingCodeFixProvider.FixAsync(document, SpacingRules.UseSpacesNotTabs.Id, span, null, CancellationToken.None);
        var text = (await changed.GetTextAsync()).ToString();
        await Assert.That(text.Contains('\t', StringComparison.Ordinal)).IsFalse();
        await Assert.That(text.Length).IsGreaterThan(Source.Length);
        await Assert.That(text.Contains(" int x;", StringComparison.Ordinal)).IsTrue();
    }
}
