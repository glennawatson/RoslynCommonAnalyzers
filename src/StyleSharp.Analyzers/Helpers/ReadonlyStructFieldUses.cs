// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Decides which readonly struct-typed fields are only ever used without a defensive copy, for SST1456.</summary>
/// <remarks>
/// A field can only be proven copy-free from the one syntax tree being analyzed: the field is private, its
/// containing type is declared entirely in that tree, and that type has no nested types that could reach the
/// field from elsewhere. Anything else is treated as copied, so the rule keeps reporting.
/// </remarks>
internal static class ReadonlyStructFieldUses
{
    /// <summary>Returns whether a type's fields can be proven copy-free from the tree being analyzed.</summary>
    /// <param name="containingType">The type declaring the fields.</param>
    /// <param name="tree">The syntax tree being analyzed.</param>
    /// <returns><see langword="true"/> when every declaration of the type is in the tree and it has no nested types.</returns>
    internal static bool CanProveCopyFree(INamedTypeSymbol containingType, SyntaxTree tree)
    {
        if (!containingType.GetTypeMembers().IsEmpty)
        {
            return false;
        }

        var declarations = containingType.DeclaringSyntaxReferences;
        for (var i = 0; i < declarations.Length; i++)
        {
            if (declarations[i].SyntaxTree != tree)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Removes from a set of private fields every field that some use copies before calling a member.</summary>
    /// <param name="containingType">The type declaring the fields; <see cref="CanProveCopyFree"/> must hold for it.</param>
    /// <param name="copyFree">The candidate fields. On return it holds only the fields with no copying use.</param>
    /// <param name="model">The semantic model for the tree declaring the type.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <remarks>One walk over the type serves every candidate, and only identifiers named like a candidate are bound.</remarks>
    internal static void RemoveCopiedFields(INamedTypeSymbol containingType, HashSet<ISymbol> copyFree, SemanticModel model, CancellationToken cancellationToken)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var field in copyFree)
        {
            _ = names.Add(field.Name);
        }

        var walk = new UseWalk(copyFree, names, model, cancellationToken);
        var declarations = containingType.DeclaringSyntaxReferences;
        for (var i = 0; i < declarations.Length && copyFree.Count > 0; i++)
        {
            RemoveCopiedFields(declarations[i].GetSyntax(cancellationToken), walk);
        }
    }

    /// <summary>Returns whether a member access result reached through the field is read without a copy.</summary>
    /// <param name="member">The symbol the access binds to.</param>
    /// <returns><see langword="true"/> for a field read, a readonly getter, and a readonly method.</returns>
    internal static bool IsCopyFreeMember(ISymbol? member) =>
        member switch
        {
            IFieldSymbol => true,
            IPropertySymbol property => property.GetMethod is { IsReadOnly: true },
            IMethodSymbol method => method.IsReadOnly,
            _ => false,
        };

    /// <summary>Walks a node and removes every candidate field it uses with a copy.</summary>
    /// <param name="node">The node to inspect.</param>
    /// <param name="walk">The state shared by the whole walk.</param>
    private static void RemoveCopiedFields(SyntaxNode node, in UseWalk walk)
    {
        if (node is IdentifierNameSyntax identifier)
        {
            if (walk.Names.Contains(identifier.Identifier.ValueText)
                && walk.Model.GetSymbolInfo(identifier, walk.CancellationToken).Symbol is IFieldSymbol field
                && walk.CopyFree.Contains(field)
                && !IsCopyFreeUse(identifier, field, walk.Model, walk.CancellationToken))
            {
                _ = walk.CopyFree.Remove(field);
            }

            return;
        }

        var children = node.ChildNodesAndTokens();
        for (var i = 0; i < children.Count && walk.CopyFree.Count > 0; i++)
        {
            if (children[i].AsNode() is { } child)
            {
                RemoveCopiedFields(child, walk);
            }
        }
    }

    /// <summary>Returns whether one reference to the field avoids a defensive copy.</summary>
    /// <param name="identifier">The identifier bound to the field.</param>
    /// <param name="field">The readonly field.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <returns><see langword="true"/> when the reference reads the value, or calls only readonly members on it.</returns>
    private static bool IsCopyFreeUse(IdentifierNameSyntax identifier, IFieldSymbol field, SemanticModel model, CancellationToken cancellationToken)
    {
        if (IsInsideOwnConstructor(identifier, field))
        {
            return true;
        }

        // `this._field` and `other._field` reach the field through a member access; what matters is the
        // node that uses the whole field reference.
        ExpressionSyntax access = identifier.Parent is MemberAccessExpressionSyntax qualified && qualified.Name == identifier
            ? qualified
            : identifier;
        return access.Parent switch
        {
            MemberAccessExpressionSyntax memberAccess when memberAccess.Expression == access
                => IsCopyFreeMember(model.GetSymbolInfo(memberAccess, cancellationToken).Symbol),
            ElementAccessExpressionSyntax elementAccess when elementAccess.Expression == access
                => IsCopyFreeMember(model.GetSymbolInfo(elementAccess, cancellationToken).Symbol),

            // Anything else uses the whole value: passing it, returning it, or assigning it copies by intent,
            // and writing through a readonly field outside a constructor does not compile.
            _ => true,
        };
    }

    /// <summary>Returns whether a reference sits directly in a constructor of the field's type, where the field is writable.</summary>
    /// <param name="node">The reference.</param>
    /// <param name="field">The readonly field.</param>
    /// <returns><see langword="true"/> inside an instance constructor for an instance field, or the static constructor for a static one.</returns>
    /// <remarks>A lambda or local function body is not the constructor, so the field is readonly there.</remarks>
    private static bool IsInsideOwnConstructor(SyntaxNode node, IFieldSymbol field) =>
        node.FirstAncestorOrSelf<SyntaxNode>(static current => current is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or MemberDeclarationSyntax)
            is ConstructorDeclarationSyntax constructor
        && ModifierListHelper.Contains(constructor.Modifiers, SyntaxKind.StaticKeyword) == field.IsStatic;

    /// <summary>The state one walk over a type carries.</summary>
    /// <param name="CopyFree">The candidate fields not yet seen copied.</param>
    /// <param name="Names">The candidates' names, so only matching identifiers are bound.</param>
    /// <param name="Model">The semantic model.</param>
    /// <param name="CancellationToken">A token that cancels analysis.</param>
    private readonly record struct UseWalk(HashSet<ISymbol> CopyFree, HashSet<string> Names, SemanticModel Model, CancellationToken CancellationToken);
}
