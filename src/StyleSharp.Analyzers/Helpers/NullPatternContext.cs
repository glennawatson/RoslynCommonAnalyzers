// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Identifies contexts that cannot express a null check as a pattern.</summary>
internal static class NullPatternContext
{
    /// <summary>Returns whether the check appears inside a lambda converted to an expression tree.</summary>
    /// <param name="node">The candidate null check.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels binding.</param>
    /// <returns>True when the containing lambda is an expression tree.</returns>
    internal static bool IsInExpressionTree(SyntaxNode node, SemanticModel model, CancellationToken cancellationToken)
    {
        for (var current = node.Parent; current is not null; current = current.Parent)
        {
            if (current is AnonymousFunctionExpressionSyntax anonymous)
            {
                var expressionType = model.Compilation.GetTypeByMetadataName("System.Linq.Expressions.Expression`1");
                if (expressionType is null)
                {
                    return false;
                }

                if (model.GetTypeInfo(anonymous, cancellationToken).ConvertedType is INamedTypeSymbol converted
                    && SymbolEqualityComparer.Default.Equals(converted.OriginalDefinition, expressionType))
                {
                    return true;
                }

                continue;
            }

            // Crossing a statement or member boundary leaves every expression-bodied lambda.
            if (current is StatementSyntax or MemberDeclarationSyntax)
            {
                break;
            }
        }

        return false;
    }
}
