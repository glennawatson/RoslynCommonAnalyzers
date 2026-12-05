// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="DevelopmentGuard"/>.</summary>
public class DevelopmentGuardCoverageTests
{
    /// <summary>Verifies which enclosing conditions count as a development guard.</summary>
    /// <param name="statement">A statement containing a call named Sink.</param>
    /// <param name="expected">Whether the Sink call is guarded.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("if (env.IsDevelopment()) { Sink(); }", true)]
    [Arguments("if (Check(x) && env.IsDevelopment()) { Sink(); }", true)]
    [Arguments("if (Check(x) && flag) { Sink(); }", false)]
    [Arguments("if (flag) { Sink(); }", false)]
    [Arguments("var v = Check(x) && env.IsDevelopment() ? Sink() : 0;", true)]
    [Arguments("var v = Check(x) ? Sink() : 0;", false)]
    [Arguments("Sink();", false)]
    public async Task EnclosingConditionIsClassifiedAsync(string statement, bool expected)
    {
        var tree = CSharpSyntaxTree.ParseText($"class C {{ void M() {{ {statement} }} }}");

        SyntaxNode? sink = null;
        foreach (var node in (await tree.GetRootAsync()).DescendantNodes())
        {
            if (node is not InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "Sink" } })
            {
                continue;
            }

            sink = node;
            break;
        }

        await Assert.That(DevelopmentGuard.Encloses(sink!)).IsEqualTo(expected);
    }
}
