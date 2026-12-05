// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>
/// Recognises the single instance field of an <c>[InlineArray]</c> struct. The compiler requires that field as the
/// array's storage and writes it through the indexer and the <c>Span&lt;T&gt;</c> conversion, so it can be neither
/// removed nor made <c>readonly</c>.
/// </summary>
internal static class InlineArrayElementField
{
    /// <summary>Returns whether a struct declaration carries any attribute, the cheap gate before a symbol check.</summary>
    /// <param name="type">The containing type declaration.</param>
    /// <returns><see langword="true"/> when the declaration could be an inline array.</returns>
    internal static bool CouldBeInlineArray(TypeDeclarationSyntax type) =>
        type is StructDeclarationSyntax { AttributeLists.Count: > 0 };

    /// <summary>Returns whether the field supplies the compiler-required storage for an inline array.</summary>
    /// <param name="field">The field to check.</param>
    /// <returns><see langword="true"/> when the field is an instance field of an inline array.</returns>
    internal static bool Is(IFieldSymbol field) =>
        !field.IsStatic && IsInlineArrayType(field.ContainingType);

    /// <summary>Returns whether a type is an <c>[InlineArray]</c> struct.</summary>
    /// <param name="type">The type to check.</param>
    /// <returns><see langword="true"/> when the type is a struct carrying <c>System.Runtime.CompilerServices.InlineArrayAttribute</c>.</returns>
    /// <remarks>
    /// A field of such a type converts to a writable <c>Span&lt;T&gt;</c> only while the field itself is writable, so
    /// any use of it outside a constructor may be a write.
    /// </remarks>
    internal static bool IsInlineArrayType(ITypeSymbol? type)
    {
        if (type is not INamedTypeSymbol { TypeKind: TypeKind.Struct } named)
        {
            return false;
        }

        foreach (var attribute in named.GetAttributes())
        {
            if (attribute.AttributeClass is
                {
                    Name: "InlineArrayAttribute",
                    Arity: 0,
                    ContainingType: null,
                    ContainingNamespace:
                    {
                        Name: "CompilerServices",
                        ContainingNamespace:
                        {
                            Name: "Runtime",
                            ContainingNamespace: { Name: nameof(System), ContainingNamespace.IsGlobalNamespace: true },
                        },
                    },
                })
            {
                return true;
            }
        }

        return false;
    }
}
