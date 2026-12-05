// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>The classes a compilation derives from, or constrains a type parameter to, so none of them may be sealed.</summary>
/// <remarks>
/// Built in one pass and then only read, so the readers need no synchronization once the finished
/// set is published.
/// </remarks>
internal sealed class SealBlockedTypes
{
    /// <summary>The classes something derives from, or a type parameter is constrained to.</summary>
    private readonly HashSet<INamedTypeSymbol> _types = new(SymbolEqualityComparer.Default);

    /// <summary>The simple names a local function constrains a type parameter to, allocated on the first one.</summary>
    private HashSet<string>? _localFunctionConstraintNames;

    /// <summary>Records everything in the compilation that forbids sealing a class.</summary>
    /// <param name="compilation">The compilation being analyzed.</param>
    /// <param name="cancellationToken">A token that cancels the build.</param>
    /// <returns>The finished set.</returns>
    internal static SealBlockedTypes Build(Compilation compilation, CancellationToken cancellationToken)
    {
        var blocked = new SealBlockedTypes();
        blocked.CollectDeclaredTypes(compilation.Assembly.GlobalNamespace, cancellationToken);
        blocked.CollectLocalFunctionConstraints(compilation, cancellationToken);
        return blocked;
    }

    /// <summary>Returns whether a class may not be sealed.</summary>
    /// <param name="type">The class definition.</param>
    /// <returns><see langword="true"/> when something derives from it or constrains to it.</returns>
    internal bool Contains(INamedTypeSymbol type) =>
        _types.Contains(type) || _localFunctionConstraintNames?.Contains(type.Name) == true;

    /// <summary>Records a local function's constraint targets while walking a tree.</summary>
    /// <param name="localFunction">The visited local function.</param>
    /// <param name="blocked">The set being built.</param>
    /// <returns>Always <see langword="true"/>, so the whole tree is walked.</returns>
    private static bool VisitLocalFunction(LocalFunctionStatementSyntax localFunction, ref SealBlockedTypes blocked)
    {
        var clauses = localFunction.ConstraintClauses;
        for (var i = 0; i < clauses.Count; i++)
        {
            var constraints = clauses[i].Constraints;
            for (var j = 0; j < constraints.Count; j++)
            {
                if (constraints[j] is TypeConstraintSyntax typeConstraint && SyntaxNames.GetSimpleName(typeConstraint.Type) is { } name)
                {
                    blocked.BlockName(name);
                }
            }
        }

        return true;
    }

    /// <summary>Records the base types and constraint targets of every class under one namespace.</summary>
    /// <param name="namespaceSymbol">The namespace to walk.</param>
    /// <param name="cancellationToken">A token that cancels the build.</param>
    private void CollectDeclaredTypes(INamespaceSymbol namespaceSymbol, CancellationToken cancellationToken)
    {
        foreach (var child in namespaceSymbol.GetNamespaceMembers())
        {
            cancellationToken.ThrowIfCancellationRequested();
            CollectDeclaredTypes(child, cancellationToken);
        }

        var types = namespaceSymbol.GetTypeMembers();
        for (var i = 0; i < types.Length; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            CollectDeclaredTypes(types[i], cancellationToken);
        }
    }

    /// <summary>Records what one type declaration blocks, then descends into the types nested in it.</summary>
    /// <param name="type">The declared type.</param>
    /// <param name="cancellationToken">A token that cancels the build.</param>
    /// <remarks>
    /// The declaration syntax decides what needs binding: asking every type for its base type and every member
    /// symbol made the compiler bind every base list and build every member of every type in the compilation.
    /// </remarks>
    private void CollectDeclaredTypes(INamedTypeSymbol type, CancellationToken cancellationToken)
    {
        var shape = SealDeclarationShape.Of(type, cancellationToken);
        if (shape.HasBaseList)
        {
            RecordBaseType(type);
        }

        if (shape.HasTypeConstraints)
        {
            RecordConstraints(type.TypeParameters);
        }

        if (shape.HasConstrainedMethod)
        {
            RecordMethodConstraints(type);
        }

        if (!shape.HasNestedType)
        {
            return;
        }

        var nested = type.GetTypeMembers();
        for (var i = 0; i < nested.Length; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            CollectDeclaredTypes(nested[i], cancellationToken);
        }
    }

    /// <summary>Records the class a type declaration derives from, when that base could itself be a candidate.</summary>
    /// <param name="type">The declared type.</param>
    private void RecordBaseType(INamedTypeSymbol type)
    {
        // A struct's ValueType, an enum's Enum, a delegate's MulticastDelegate, and a class's object
        // are all special types, and an interface has no base at all. None of them can be sealed by
        // this rule, so the common case records nothing.
        if (type.BaseType is not { SpecialType: SpecialType.None } baseType)
        {
            return;
        }

        Block(baseType.OriginalDefinition);
    }

    /// <summary>Records the classes a type's generic methods constrain their type parameters to.</summary>
    /// <param name="type">The declared type.</param>
    private void RecordMethodConstraints(INamedTypeSymbol type)
    {
        var members = type.GetMembers();
        for (var i = 0; i < members.Length; i++)
        {
            if (members[i] is IMethodSymbol { TypeParameters.Length: > 0 } method)
            {
                RecordConstraints(method.TypeParameters);
            }
        }
    }

    /// <summary>Records the classes a declaration's type parameters are constrained to.</summary>
    /// <param name="typeParameters">The declaration's type parameters.</param>
    private void RecordConstraints(ImmutableArray<ITypeParameterSymbol> typeParameters)
    {
        for (var i = 0; i < typeParameters.Length; i++)
        {
            var constraints = typeParameters[i].ConstraintTypes;
            for (var j = 0; j < constraints.Length; j++)
            {
                if (constraints[j] is INamedTypeSymbol constrained)
                {
                    Block(constrained.OriginalDefinition);
                }
            }
        }
    }

    /// <summary>Records the constraint targets of every local function in the compilation.</summary>
    /// <param name="compilation">The compilation being analyzed.</param>
    /// <param name="cancellationToken">A token that cancels the build.</param>
    /// <remarks>
    /// A local function is a member of no symbol the compilation exposes, so its type parameters —
    /// and the <c>where T : Widget</c> that forbids sealing <c>Widget</c> just as a method's would —
    /// are reachable only through syntax, and an analyzer may not spin up a semantic model of its
    /// own (RS1030) to bind them. The constraint is therefore matched on its written name: the worst
    /// case is that a class sharing a name with a constrained one keeps its unsealed status, which
    /// costs a suggestion rather than a broken build.
    /// </remarks>
    private void CollectLocalFunctionConstraints(Compilation compilation, CancellationToken cancellationToken)
    {
        var state = this;
        foreach (var tree in compilation.SyntaxTrees)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _ = DescendantTraversalHelper.VisitDescendants<LocalFunctionStatementSyntax, SealBlockedTypes>(
                tree.GetRoot(cancellationToken),
                ref state,
                VisitLocalFunction);
        }
    }

    /// <summary>Records a class that may not be sealed.</summary>
    /// <param name="type">The class definition.</param>
    private void Block(INamedTypeSymbol type)
    {
        if (type.TypeKind != TypeKind.Class || type.IsSealed || type.ContainingAssembly is not ISourceAssemblySymbol)
        {
            return;
        }

        _ = _types.Add(type);
    }

    /// <summary>Records the written name of a class a local function constrains a type parameter to.</summary>
    /// <param name="name">The constraint's simple name.</param>
    private void BlockName(string name)
    {
        _localFunctionConstraintNames ??= new HashSet<string>(StringComparer.Ordinal);
        _ = _localFunctionConstraintNames.Add(name);
    }
}
