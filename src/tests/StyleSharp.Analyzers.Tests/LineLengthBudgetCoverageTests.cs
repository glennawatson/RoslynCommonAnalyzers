// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the line length ceiling a rewritten line has to respect.</summary>
public class LineLengthBudgetCoverageTests
{
    /// <summary>The key that switches the line length rule off.</summary>
    private const string SeverityKey = "dotnet_diagnostic.SST1521.severity";

    /// <summary>The key that sets the line length ceiling.</summary>
    private const string MaxLengthKey = "stylesharp.max_line_length";

    /// <summary>The ceiling the tests configure.</summary>
    private const int ConfiguredMaximum = 40;

    /// <summary>Verifies the ceiling is absent when the rule is off and the configured value otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CeilingIsAbsentWhenRuleIsOffAsync()
    {
        var (tree, compilation) = Create();
        var off = Options(new Dictionary<string, string> { [SeverityKey] = "none" });
        var configured = Options(new Dictionary<string, string> { [MaxLengthKey] = "40" });
        var unset = Options([]);

        await Assert.That(LineLengthBudget.Read(tree, off, compilation, CancellationToken.None)).IsNull();
        await Assert.That(LineLengthBudget.Read(tree, configured, compilation, CancellationToken.None)).IsEqualTo(ConfiguredMaximum);
        await Assert.That(LineLengthBudget.Read(tree, unset, compilation, CancellationToken.None)).IsEqualTo(SizeLimitOptions.DefaultMaxLineLength);
    }

    /// <summary>Verifies a line fits when it is within the ceiling or no ceiling is in force.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineFitsOnlyWithinTheCeilingAsync()
    {
        var (tree, compilation) = Create();
        var off = Options(new Dictionary<string, string> { [SeverityKey] = "none" });
        var configured = Options(new Dictionary<string, string> { [MaxLengthKey] = "40" });

        await Assert.That(LineLengthBudget.Fits(int.MaxValue, tree, off, compilation, CancellationToken.None)).IsTrue();
        await Assert.That(LineLengthBudget.Fits(ConfiguredMaximum, tree, configured, compilation, CancellationToken.None)).IsTrue();
        await Assert.That(LineLengthBudget.Fits(ConfiguredMaximum + 1, tree, configured, compilation, CancellationToken.None)).IsFalse();
    }

    /// <summary>Creates a tree and the compilation holding it.</summary>
    /// <returns>The tree and its compilation.</returns>
    private static (SyntaxTree Tree, Compilation Compilation) Create()
    {
        var tree = CSharpSyntaxTree.ParseText("class C { }");
        return (tree, CSharpCompilation.Create("Budget", [tree]));
    }

    /// <summary>Builds analyzer options over a dictionary of configuration values.</summary>
    /// <param name="values">The configuration values.</param>
    /// <returns>The analyzer options.</returns>
    private static AnalyzerOptions Options(Dictionary<string, string> values) =>
        new([], new Batch08DictionaryOptionsProvider(values));
}
