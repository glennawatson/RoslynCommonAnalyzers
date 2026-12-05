// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the pragma warning code helpers.</summary>
public class PragmaWarningHelperCoverageTests
{
    /// <summary>Verifies which error-code expressions identify compiler warnings.</summary>
    /// <param name="code">The error-code expression text.</param>
    /// <param name="expected">Whether the code is a compiler warning.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("1234", true)]
    [Arguments("\"text\"", false)]
    [Arguments("CS1234", true)]
    [Arguments("cs12", true)]
    [Arguments("CS", false)]
    [Arguments("C", false)]
    [Arguments("CSx1", false)]
    [Arguments("Cx12", false)]
    [Arguments("xS12", false)]
    [Arguments("SST1309", false)]
    [Arguments("(1234)", false)]
    public async Task CompilerWarningCodesAreRecognizedAsync(string code, bool expected) =>
        await Assert.That(PragmaWarningHelper.IsCompilerWarningCode(SyntaxFactory.ParseExpression(code))).IsEqualTo(expected);

    /// <summary>Verifies the code text is the identifier text, or the source text for other expressions.</summary>
    /// <param name="code">The error-code expression text.</param>
    /// <param name="expected">The expected code text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("SST1309", "SST1309")]
    [Arguments("1234", "1234")]
    public async Task CodeTextReadsIdentifiersAndLiteralsAsync(string code, string expected) =>
        await Assert.That(PragmaWarningHelper.CodeText(SyntaxFactory.ParseExpression(code))).IsEqualTo(expected);

    /// <summary>Verifies only the non-compiler codes of a directive are joined.</summary>
    /// <param name="codes">The error codes written in the directive.</param>
    /// <param name="expected">The expected joined list, or <see langword="null"/> when none are suppressible.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("CS1234", null)]
    [Arguments("SST1309", "SST1309")]
    [Arguments("CS1234, SST1309", "SST1309")]
    [Arguments("SST1309, SST1400", "SST1309, SST1400")]
    [Arguments("SST1309, CS1234, SST1400, PSH1000", "SST1309, SST1400, PSH1000")]
    public async Task SuppressibleCodesAreJoinedAsync(string codes, string? expected)
    {
        var root = SyntaxFactory.ParseCompilationUnit($"#pragma warning disable {codes}\nclass C {{ }}");
        PragmaWarningDirectiveTriviaSyntax? directive = null;
        foreach (var node in root.DescendantNodes(descendIntoTrivia: true))
        {
            if (node is not PragmaWarningDirectiveTriviaSyntax found)
            {
                continue;
            }

            directive = found;
            break;
        }

        await Assert.That(PragmaWarningHelper.GetSuppressibleCodeList(directive!)).IsEqualTo(expected);
    }
}
