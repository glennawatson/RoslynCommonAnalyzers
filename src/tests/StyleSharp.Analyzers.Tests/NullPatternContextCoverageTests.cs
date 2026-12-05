// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for expression tree detection around a null pattern.</summary>
public class NullPatternContextCoverageTests
{
    /// <summary>The source holding a delegate lambda and an expression tree lambda.</summary>
    private const string Source = """
        using System;
        using System.Linq.Expressions;

        class C
        {
            void M()
            {
                Func<object, bool> del = x => x == null;
                Expression<Func<object, bool>> tree = x => x == null;
            }
        }
        """;

    /// <summary>Verifies a literal inside a delegate lambda is not in an expression tree and one inside an expression is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExpressionTreeLambdaIsDistinguishedFromDelegateLambdaAsync()
    {
        var (root, model) = SemanticModelFactory.Create(Source);
        var literals = NullLiterals(root);

        await Assert.That(NullPatternContext.IsInExpressionTree(literals[0], model, CancellationToken.None)).IsFalse();
        await Assert.That(NullPatternContext.IsInExpressionTree(literals[1], model, CancellationToken.None)).IsTrue();
    }

    /// <summary>Verifies nothing is in an expression tree when the framework has no expression tree type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingExpressionTreeTypeIsNeverAnExpressionTreeAsync()
    {
        var tree = CSharpSyntaxTree.ParseText("class C { void M() { System.Func<object, bool> f = x => x == null; } }");
        var compilation = CSharpCompilation.Create("CoreOnly", [tree], [RuntimeMetadataReferences.CoreLibrary]);
        var model = compilation.GetSemanticModel(tree);
        var literals = NullLiterals(tree.GetCompilationUnitRoot());

        await Assert.That(NullPatternContext.IsInExpressionTree(literals[0], model, CancellationToken.None)).IsFalse();
    }

    /// <summary>Collects the null literals under a root in source order.</summary>
    /// <param name="root">The root to search.</param>
    /// <returns>The null literal expressions.</returns>
    private static List<LiteralExpressionSyntax> NullLiterals(SyntaxNode root)
    {
        var literals = new List<LiteralExpressionSyntax>();
        foreach (var node in root.DescendantNodes())
        {
            if (node is LiteralExpressionSyntax literal && literal.IsKind(SyntaxKind.NullLiteralExpression))
            {
                literals.Add(literal);
            }
        }

        return literals;
    }
}
