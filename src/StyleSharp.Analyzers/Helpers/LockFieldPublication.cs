// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Recognizes private locks whose only write is the null-only update by LazyInitializer.</summary>
internal static class LockFieldPublication
{
    /// <summary>Checks every declaration of the owning type for writes to the field.</summary>
    /// <param name="field">The mutable lock field.</param>
    /// <param name="model">The semantic model of the lock statement.</param>
    /// <param name="types">The framework types used to verify by-reference calls.</param>
    /// <param name="cancellationToken">A token that cancels the reference scan.</param>
    /// <returns>Whether the field can only be published once.</returns>
    internal static bool IsPublishedOnce(IFieldSymbol field, SemanticModel model, LockTargetTypes types, CancellationToken cancellationToken)
    {
        // A write to the entire struct can replace an instance field without naming it.
        if (field is not { DeclaredAccessibility: Accessibility.Private, RefKind: RefKind.None, Type.IsReferenceType: true }
            || (!field.IsStatic && field.ContainingType.TypeKind == TypeKind.Struct)
            || field.OriginalDefinition.DeclaringSyntaxReferences is not [var fieldDeclaration]
            || fieldDeclaration.GetSyntax(cancellationToken) is not VariableDeclaratorSyntax { Initializer: null, Parent.Parent.Parent: TypeDeclarationSyntax owner })
        {
            return false;
        }

        var declarations = field.ContainingType.DeclaringSyntaxReferences;
        var scan = new ReferenceScan(field.OriginalDefinition, model, types, cancellationToken);
        if (declarations.Length == 1)
        {
            return CheckIndexedReferences(owner, ref scan);
        }

        // A partial declaration can contain writes even when it doesn't declare the field itself.
        foreach (var declaration in declarations)
        {
            scan.Model = declaration.SyntaxTree == model.SyntaxTree ? model : model.Compilation.GetSemanticModel(declaration.SyntaxTree);
            if (!DescendantTraversalHelper.VisitDescendants<IdentifierNameSyntax, ReferenceScan>(
                declaration.GetSyntax(cancellationToken),
                ref scan,
                CheckReference))
            {
                return false;
            }
        }

        return scan.FoundInitializer;
    }

    /// <summary>Checks cached field-name references when the type has one declaration.</summary>
    /// <param name="owner">The only declaration of the type that owns the field.</param>
    /// <param name="scan">The state for the field and its declaring source.</param>
    /// <returns>Whether the initializer is the only write to the field.</returns>
    private static bool CheckIndexedReferences(TypeDeclarationSyntax owner, ref ReferenceScan scan)
    {
        var references = FieldReferenceAnalysis.FieldNameReferences(owner, scan.Field.Name);
        for (var i = 0; i < references.Count; i++)
        {
            if (!CheckReference(references[i], ref scan))
            {
                return false;
            }
        }

        return scan.FoundInitializer;
    }

    /// <summary>Rejects writes and writable references other than the known initializer.</summary>
    /// <param name="identifier">A possible reference to the field.</param>
    /// <param name="scan">The state for this field and source part.</param>
    /// <returns>Whether the rest of the references can be checked.</returns>
    private static bool CheckReference(IdentifierNameSyntax identifier, ref ReferenceScan scan)
    {
        scan.CancellationToken.ThrowIfCancellationRequested();
        if (identifier.Identifier.ValueText != scan.Field.Name)
        {
            return true;
        }

        var expression = GetWriteTarget(identifier);
        var use = expression.Parent;
        if (!CanWrite(use, expression)
            || !SymbolEqualityComparer.Default.Equals(scan.Model.GetSymbolInfo(identifier, scan.CancellationToken).Symbol?.OriginalDefinition, scan.Field))
        {
            return true;
        }

        if (GetSingleRefCall(use, scan.Model, scan.CancellationToken) is not { } method)
        {
            return false;
        }

        if (method.Name == "EnsureInitialized" && SymbolEqualityComparer.Default.Equals(method.ContainingType, scan.Types.LazyInitializer))
        {
            scan.FoundInitializer = true;
            return true;
        }

        return method.Name == "Read" && SymbolEqualityComparer.Default.Equals(method.ContainingType, scan.Types.Volatile);
    }

    /// <summary>Recognizes the call shape shared by the framework initializer and read methods.</summary>
    /// <param name="use">The potential ref argument.</param>
    /// <param name="model">The semantic model for the call.</param>
    /// <param name="cancellationToken">A token that cancels symbol binding.</param>
    /// <returns>The method if it comes from metadata and takes one ref parameter; otherwise null.</returns>
    private static IMethodSymbol? GetSingleRefCall(SyntaxNode? use, SemanticModel model, CancellationToken cancellationToken)
    {
        // Volatile.Read uses ref readonly on newer frameworks instead of ref.
        return use is ArgumentSyntax
            {
                RefOrOutKeyword.RawKind: (int)SyntaxKind.RefKeyword or (int)SyntaxKind.InKeyword,
                Parent: ArgumentListSyntax { Arguments.Count: 1 } arguments,
            }
            && arguments.Parent is InvocationExpressionSyntax invocation
            && model.GetSymbolInfo(invocation, cancellationToken).Symbol is IMethodSymbol { IsStatic: true, Arity: 1, Parameters.Length: 1 } method
            && method.ContainingType.DeclaringSyntaxReferences.IsEmpty
            ? method
            : null;
    }

    /// <summary>Finds the assignment target or by-reference operand that contains the field access.</summary>
    /// <param name="identifier">The name of the field.</param>
    /// <returns>The expression whose parent determines whether it can be written.</returns>
    private static SyntaxNode GetWriteTarget(IdentifierNameSyntax identifier)
    {
        SyntaxNode current = identifier.Parent switch
        {
            MemberAccessExpressionSyntax access when access.Name == identifier => access,
            MemberBindingExpressionSyntax binding => binding,
            _ => identifier,
        };

        while (true)
        {
            ExpressionSyntax? wrapper = current.Parent switch
            {
                ParenthesizedExpressionSyntax parenthesized => parenthesized,
                PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression } suppression => suppression,
                ConditionalAccessExpressionSyntax conditional when conditional.WhenNotNull == current => conditional,
                ArgumentSyntax { Parent: TupleExpressionSyntax tuple } => tuple,
                _ => null,
            };
            if (wrapper is null)
            {
                return current;
            }

            current = wrapper;
        }
    }

    /// <summary>Checks whether an expression is used as writable storage, rather than read as a value.</summary>
    /// <param name="use">The expression's parent.</param>
    /// <param name="target">The expression that may be written.</param>
    /// <returns>Whether the use may update the storage or pass it by reference.</returns>
    private static bool CanWrite(SyntaxNode? use, SyntaxNode target) => use switch
    {
        AssignmentExpressionSyntax assignment => assignment.Left == target,
        ArgumentSyntax argument => argument.RefOrOutKeyword.RawKind != 0,
        RefExpressionSyntax or MakeRefExpressionSyntax => true,
        PrefixUnaryExpressionSyntax prefix => prefix.Kind() is SyntaxKind.AddressOfExpression or SyntaxKind.PreIncrementExpression or SyntaxKind.PreDecrementExpression,
        PostfixUnaryExpressionSyntax postfix => postfix.Kind() is SyntaxKind.PostIncrementExpression or SyntaxKind.PostDecrementExpression,
        _ => false,
    };

    /// <summary>Carries the field and framework symbols through the source scans.</summary>
    /// <param name="Field">The field's original definition, independent of type arguments.</param>
    /// <param name="Model">The semantic model for the declaration being scanned.</param>
    /// <param name="Types">The framework types that can access the field safely by reference.</param>
    /// <param name="CancellationToken">A token that cancels the scan.</param>
    private record struct ReferenceScan(IFieldSymbol Field, SemanticModel Model, LockTargetTypes Types, CancellationToken CancellationToken)
    {
        /// <summary>Gets or sets a value indicating whether the initializer has been found.</summary>
        public bool FoundInitializer { get; set; }
    }
}
