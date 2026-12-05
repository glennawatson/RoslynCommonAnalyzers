// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>Which parts of a type's declarations can name a class that must stay unsealed, read from syntax alone.</summary>
/// <param name="HasBaseList">Whether any declaration has a base list, so the type may derive from a source class.</param>
/// <param name="HasTypeConstraints">Whether any declaration constrains the type's own type parameters.</param>
/// <param name="HasConstrainedMethod">Whether any declaration holds a method with a <c>where</c> clause.</param>
/// <param name="HasNestedType">Whether any declaration holds a nested type or delegate.</param>
/// <remarks>
/// An overriding or explicitly implementing method inherits its constraints without writing them, but the method
/// it inherits from writes them itself, and a constraint naming a source class can only be written in source.
/// </remarks>
internal readonly record struct SealDeclarationShape(bool HasBaseList, bool HasTypeConstraints, bool HasConstrainedMethod, bool HasNestedType)
{
    /// <summary>Reads the shape of every declaration of a type.</summary>
    /// <param name="type">The declared type.</param>
    /// <param name="cancellationToken">A token that cancels the syntax lookup.</param>
    /// <returns>The combined shape of all its declarations.</returns>
    internal static SealDeclarationShape Of(INamedTypeSymbol type, CancellationToken cancellationToken)
    {
        var shape = default(SealDeclarationShape);
        foreach (var reference in type.DeclaringSyntaxReferences)
        {
            var syntax = reference.GetSyntax(cancellationToken);
            if (syntax is TypeDeclarationSyntax declaration)
            {
                shape = shape.With(declaration);
            }
            else if (syntax is DelegateDeclarationSyntax { ConstraintClauses.Count: > 0 })
            {
                shape = shape with { HasTypeConstraints = true };
            }
        }

        return shape;
    }

    /// <summary>Adds one type declaration to the shape.</summary>
    /// <param name="declaration">The type declaration.</param>
    /// <returns>The combined shape.</returns>
    private SealDeclarationShape With(TypeDeclarationSyntax declaration)
    {
        var hasConstrainedMethod = HasConstrainedMethod;
        var hasNestedType = HasNestedType;
        foreach (var member in declaration.Members)
        {
            hasConstrainedMethod |= member is MethodDeclarationSyntax { ConstraintClauses.Count: > 0 };
            hasNestedType |= member is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax;
        }

        return new(
            HasBaseList || declaration.BaseList is not null,
            HasTypeConstraints || declaration.ConstraintClauses.Count > 0,
            hasConstrainedMethod,
            hasNestedType);
    }
}
