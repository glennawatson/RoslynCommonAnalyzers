// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Reads, from a class's declarations alone, whether it declares a member a sealed class may not have. A new
/// <c>virtual</c> or <c>abstract</c> member in a sealed class is CS0549, and a new <c>protected</c> one is CS0628,
/// a warning a repository treating warnings as errors will not accept. An <c>override</c> is fine on both counts.
/// </summary>
/// <remarks>
/// Every such member is written with the modifier that makes it one, so the syntax answers the question without
/// building a symbol for every member of the class. A <c>protected</c> accessor counts as well: the compiler
/// reports CS0628 for it just as for a protected member.
/// </remarks>
internal static class SealRejectingMembers
{
    /// <summary>Reads every declaration of a class in one pass.</summary>
    /// <param name="symbol">The class.</param>
    /// <param name="cancellationToken">A token that cancels the syntax lookup.</param>
    /// <returns>Whether the declarations are in source, and whether one rejects sealing.</returns>
    internal static SealDeclarations Read(INamedTypeSymbol symbol, CancellationToken cancellationToken)
    {
        var result = SealDeclarations.NotDeclaredInSource;
        foreach (var reference in symbol.DeclaringSyntaxReferences)
        {
            if (reference.GetSyntax(cancellationToken) is not TypeDeclarationSyntax declaration)
            {
                continue;
            }

            if (DeclaresRejectingMember(declaration))
            {
                return SealDeclarations.DeclaresRejectingMember;
            }

            result = SealDeclarations.Sealable;
        }

        return result;
    }

    /// <summary>Returns whether one declaration holds a member, or an accessor, a sealed class may not have.</summary>
    /// <param name="declaration">The type declaration.</param>
    /// <returns><see langword="true"/> when a member or accessor is new <c>virtual</c>, <c>abstract</c> or <c>protected</c>.</returns>
    internal static bool DeclaresRejectingMember(TypeDeclarationSyntax declaration)
    {
        foreach (var member in declaration.Members)
        {
            if (IsRejecting(member.Modifiers)
                || (member is BasePropertyDeclarationSyntax { AccessorList: { } accessors } && HasProtectedAccessor(accessors)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether a member's modifiers make it new virtual, abstract or protected.</summary>
    /// <param name="modifiers">The member's modifiers.</param>
    /// <returns><see langword="true"/> when the member would be rejected in a sealed class.</returns>
    private static bool IsRejecting(in SyntaxTokenList modifiers) =>
        !modifiers.Any(SyntaxKind.OverrideKeyword)
            && (modifiers.Any(SyntaxKind.VirtualKeyword) || modifiers.Any(SyntaxKind.AbstractKeyword) || modifiers.Any(SyntaxKind.ProtectedKeyword));

    /// <summary>Returns whether an accessor list has a protected accessor.</summary>
    /// <param name="accessors">The accessor list.</param>
    /// <returns><see langword="true"/> when an accessor carries <c>protected</c>.</returns>
    private static bool HasProtectedAccessor(AccessorListSyntax accessors)
    {
        foreach (var accessor in accessors.Accessors)
        {
            if (accessor.Modifiers.Any(SyntaxKind.ProtectedKeyword))
            {
                return true;
            }
        }

        return false;
    }
}
