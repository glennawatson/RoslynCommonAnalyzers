// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers pattern, constant and default labels in the or-pattern code fix.</summary>
public class Sst1144PreferOrPatternCodeFixProviderCoverageTests
{
    /// <summary>Verifies labels of every kind are merged into one or-pattern label.</summary>
    /// <param name="labels">The labels of the section.</param>
    /// <param name="expected">The expected merged label.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("case 1: case string s:", "case 1 or string s:")]
    [Arguments("case string s: case 1:", "case string s or 1:")]
    [Arguments("case 1: default:", "case 1 or null:")]
    [Arguments("default: case 1:", "case null or 1:")]
    [Arguments("case int a: case int b: default:", "case int a or int b or null:")]
    public async Task LabelsAreMergedAsync(string labels, string expected)
    {
        var statement = (SwitchStatementSyntax)SyntaxFactory.ParseStatement($"switch (x) {{ {labels} break; }}");
        var merged = Sst1144PreferOrPatternCodeFixProvider.Merge(statement.Sections[0]);
        await Assert.That(merged.Labels[0].ToString()).IsEqualTo(expected);
    }
}
