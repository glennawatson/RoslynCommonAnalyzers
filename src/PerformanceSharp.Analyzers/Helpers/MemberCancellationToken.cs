// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>Finds a single token directly on an instance or exposed by one of its members.</summary>
internal static class MemberCancellationToken
{
    /// <summary>Finds a token expression rooted at the current instance.</summary>
    /// <param name="owner">The type declaring the instance members.</param>
    /// <param name="tokenType">The compilation's token type, resolved if the owner holds a candidate.</param>
    /// <param name="compilation">The compilation used to check access to a holder's getter.</param>
    /// <param name="cancellationToken">A token that cancels the search.</param>
    /// <returns>A readable token expression, or null if there is no clear choice.</returns>
    internal static string? Find(INamedTypeSymbol owner, LazyMetadataType tokenType, Compilation compilation, CancellationToken cancellationToken)
    {
        (ISymbol Root, IPropertySymbol? Property)? source = null;
        INamedTypeSymbol? token = null;
        foreach (var member in owner.GetMembers())
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (GetReadableType(member) is not { } type)
            {
                continue;
            }

            token ??= tokenType.Get();
            if (token is null || !CollectMember(member, type, owner, token, compilation, ref source, cancellationToken))
            {
                return null;
            }
        }

        if (source is not { } selected)
        {
            return null;
        }

        var receiver = $"this.{Escape(selected.Root.Name)}";
        return selected.Property is { } property ? $"{receiver}.{Escape(property.Name)}" : receiver;
    }

    /// <summary>Checks the member itself and the token properties it exposes.</summary>
    /// <param name="member">The instance member to inspect.</param>
    /// <param name="type">The readable member's type.</param>
    /// <param name="owner">The type that declares the member.</param>
    /// <param name="token">The compilation's token type.</param>
    /// <param name="compilation">The compilation used to check getter accessibility.</param>
    /// <param name="source">The token source selected so far.</param>
    /// <param name="cancellationToken">A token that cancels the search.</param>
    /// <returns>Whether at most one token is available.</returns>
    private static bool CollectMember(
        ISymbol member,
        ITypeSymbol type,
        INamedTypeSymbol owner,
        INamedTypeSymbol token,
        Compilation compilation,
        ref (ISymbol Root, IPropertySymbol? Property)? source,
        CancellationToken cancellationToken)
    {
        if (!SymbolEqualityComparer.Default.Equals(type, token))
        {
            return type is not INamedTypeSymbol { SpecialType: SpecialType.None, TypeKind: TypeKind.Class or TypeKind.Struct or TypeKind.Interface } holder
                || CollectFromHolder(holder, member, owner, token, compilation, ref source, cancellationToken);
        }

        if (source is not null)
        {
            return false;
        }

        source = (member, null);
        return true;
    }

    /// <summary>Returns the type of a readable instance field or non-indexed property.</summary>
    /// <param name="member">The potential token or holder.</param>
    /// <returns>The member type, or null if the member cannot be used as a source.</returns>
    private static ITypeSymbol? GetReadableType(ISymbol member) => member switch
    {
        IFieldSymbol { IsStatic: false, CanBeReferencedByName: true, Type.NullableAnnotation: not NullableAnnotation.Annotated } field => field.Type,
        IPropertySymbol { IsStatic: false, CanBeReferencedByName: true, IsIndexer: false, GetMethod: not null, Type.NullableAnnotation: not NullableAnnotation.Annotated }
            property => property.Type,
        _ => null,
    };

    /// <summary>Records a usable token property, stopping if another source has been found.</summary>
    /// <param name="holder">The type exposing the token property.</param>
    /// <param name="member">The instance member that holds the object.</param>
    /// <param name="owner">The type from which the property will be read.</param>
    /// <param name="token">The compilation's token type.</param>
    /// <param name="compilation">The compilation used to check access to the getter.</param>
    /// <param name="source">The instance member and optional token property selected so far.</param>
    /// <param name="cancellationToken">A token that cancels the search.</param>
    /// <returns>Whether at most one source has been found.</returns>
    private static bool CollectFromHolder(
        INamedTypeSymbol holder,
        ISymbol member,
        INamedTypeSymbol owner,
        INamedTypeSymbol token,
        Compilation compilation,
        ref (ISymbol Root, IPropertySymbol? Property)? source,
        CancellationToken cancellationToken)
    {
        foreach (var candidate in holder.GetMembers())
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (candidate is not IPropertySymbol { IsStatic: false, CanBeReferencedByName: true, IsIndexer: false, GetMethod: { } getter } tokenProperty
                || !SymbolEqualityComparer.Default.Equals(tokenProperty.Type, token)
                || !compilation.IsSymbolAccessibleWithin(getter, owner, holder))
            {
                continue;
            }

            if (source is not null)
            {
                return false;
            }

            source = (member, tokenProperty);
        }

        return true;
    }

    /// <summary>Escapes a member name that is also a reserved C# keyword.</summary>
    /// <param name="name">The bound symbol's name.</param>
    /// <returns>The identifier as it can be written in source.</returns>
    private static string Escape(string name) => SyntaxFacts.GetKeywordKind(name) == SyntaxKind.None ? name : $"@{name}";
}
