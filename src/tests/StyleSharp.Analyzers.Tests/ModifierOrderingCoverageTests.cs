// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the modifier list lookup and ranking.</summary>
public class ModifierOrderingCoverageTests
{
    /// <summary>The rank an access modifier has.</summary>
    private const int AccessRankValue = 0;

    /// <summary>Verifies modifiers are read from members, accessors and local functions and nothing else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ModifiersAreReadFromDeclarationNodesOnlyAsync()
    {
        var root = SyntaxFactory.ParseCompilationUnit(
            """
            class C
            {
                public int P { get; private set; }
                void M() { static void Local() { } }
            }
            """);
        PropertyDeclarationSyntax? property = null;
        AccessorDeclarationSyntax? setter = null;
        LocalFunctionStatementSyntax? local = null;
        foreach (var node in root.DescendantNodes())
        {
            switch (node)
            {
                case PropertyDeclarationSyntax found:
                {
                    property = found;
                    break;
                }

                case AccessorDeclarationSyntax accessor when accessor.Modifiers.Count > 0:
                {
                    setter = accessor;
                    break;
                }

                case LocalFunctionStatementSyntax function:
                {
                    local = function;
                    break;
                }
            }
        }

        await Assert.That(ModifierOrdering.Modifiers(property!).Count).IsEqualTo(1);
        await Assert.That(ModifierOrdering.Modifiers(setter!).Count).IsEqualTo(1);
        await Assert.That(ModifierOrdering.Modifiers(local!).Count).IsEqualTo(1);
        await Assert.That(ModifierOrdering.Modifiers(SyntaxFactory.IdentifierName("x")).Count).IsEqualTo(0);
    }

    /// <summary>Verifies the rank puts access first, known modifiers in order and unknown modifiers level with partial, last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RankOrdersAccessThenKnownThenUnknownModifiersAsync()
    {
        var access = SyntaxFactory.Token(SyntaxKind.PublicKeyword);
        var known = SyntaxFactory.Token(SyntaxKind.StaticKeyword);
        var last = SyntaxFactory.Token(SyntaxKind.PartialKeyword);
        var unknown = SyntaxFactory.Token(SyntaxKind.RefKeyword);

        await Assert.That(ModifierOrdering.Rank(access)).IsEqualTo(AccessRankValue);
        await Assert.That(ModifierOrdering.Rank(known)).IsGreaterThan(AccessRankValue);
        await Assert.That(ModifierOrdering.Rank(last)).IsGreaterThan(ModifierOrdering.Rank(known));
        await Assert.That(ModifierOrdering.Rank(unknown)).IsEqualTo(ModifierOrdering.Rank(last));
        await Assert.That(ModifierOrdering.AccessRank(unknown)).IsEqualTo(-1);
        await Assert.That(ModifierOrdering.HasAccess(SyntaxFactory.TokenList(known, access))).IsTrue();
        await Assert.That(ModifierOrdering.HasAccess(SyntaxFactory.TokenList(known))).IsFalse();
    }
}
