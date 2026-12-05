// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the scope lookup in <see cref="Psh1402PreferConstOverStaticReadonlyAnalyzer"/>.</summary>
public class Psh1402PreferConstOverStaticReadonlyAnalyzerCoverageTests
{
    /// <summary>Verifies a detached local declaration has no enclosing scope.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task DetachedLocalDeclarationHasNoEnclosingScopeAsync()
    {
        var statement = SyntaxFactory.ParseStatement("int value = 1;");

        var scope = Psh1402PreferConstOverStaticReadonlyAnalyzer.GetEnclosingScope(statement);

        await Assert.That(scope).IsNull();
    }

    /// <summary>Verifies a local declared in a block is scoped to that block.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LocalDeclarationInBlockIsScopedToTheBlockAsync()
    {
        var block = (Microsoft.CodeAnalysis.CSharp.Syntax.BlockSyntax)SyntaxFactory.ParseStatement("{ int value = 1; }");

        var scope = Psh1402PreferConstOverStaticReadonlyAnalyzer.GetEnclosingScope(block.Statements[0]);

        await Assert.That(scope).IsEqualTo(block);
    }
}
