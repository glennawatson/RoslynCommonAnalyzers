// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the unique-line rewrites for nodes that have no list to split.</summary>
public class UniqueLineRewritesCoverageTests
{
    /// <summary>Verifies an attribute with no argument list is returned unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AttributeWithoutArgumentListIsUnchangedAsync()
    {
        var root = SyntaxFactory.ParseCompilationUnit("[Obsolete] class C { }");
        var type = (ClassDeclarationSyntax)root.Members[0];
        var attribute = type.AttributeLists[0].Attributes[0];
        await Assert.That(UniqueLineRewrites.AttributeArguments(attribute)).IsSameReferenceAs(attribute);
    }

    /// <summary>Verifies single-entry bracketed parameter and argument lists are returned unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SingleEntryBracketedListsAreUnchangedAsync()
    {
        var root = SyntaxFactory.ParseCompilationUnit("class C { int this[int i] => this[i]; }");
        var type = (ClassDeclarationSyntax)root.Members[0];
        var indexer = (IndexerDeclarationSyntax)type.Members[0];
        var access = (ElementAccessExpressionSyntax)indexer.ExpressionBody!.Expression;
        await Assert.That(UniqueLineRewrites.IndexerParameters(indexer)).IsSameReferenceAs(indexer);
        await Assert.That(UniqueLineRewrites.ElementAccessArguments(access)).IsSameReferenceAs(access);
    }
}
