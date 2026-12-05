// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers the span-mismatch and token-tightening paths of the parameter-on-single-line code fix.</summary>
public class Sst1118ParameterOnSingleLineCodeFixProviderCoverageTests
{
    /// <summary>A parameter whose attribute and type are broken across lines.</summary>
    private const string Parameter = "[\nA(1\n,\n2)\n] int\n a";

    /// <summary>Verifies a diagnostic whose span matches no node produces no edit.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task SpanThatMatchesNoNodeProducesNoEditAsync()
    {
        const string Source = "class C { void M(int\n a) { } }";
        var changes = Collect(Source, "int\n");
        await Assert.That(changes.Count).IsEqualTo(0);
    }

    /// <summary>Verifies line breaks are closed up, tightening brackets and commas and spacing the rest.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task LineBreaksAreClosedUpAsync()
    {
        const string? source = $"class C {{ void M({Parameter}) {{ }} }}";
        var changes = Collect(source, Parameter);
        var text = SourceText.From(source).WithChanges(changes).ToString();
        await Assert.That(text.Contains("[A(1, 2)] int a", StringComparison.Ordinal)).IsTrue();
    }

    /// <summary>Runs the fix's text-change collection for a diagnostic on the given text.</summary>
    /// <param name="source">The document text.</param>
    /// <param name="target">The text the diagnostic is reported on.</param>
    /// <returns>The collected text changes.</returns>
    private static List<TextChange> Collect(string source, string target)
    {
        var tree = CSharpSyntaxTree.ParseText(source);
        var root = tree.GetRoot();
        var diagnostic = LanguageStyleCodeFixProviderTests.CreateDiagnostic(root, "SST1118", target);
        var changes = new List<TextChange>();
        Sst1118ParameterOnSingleLineCodeFixProvider.RegisterTextChanges(tree.GetText(), root, diagnostic, changes);
        return changes;
    }
}
