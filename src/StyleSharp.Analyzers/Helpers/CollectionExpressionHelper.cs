// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Shared target-type and context checks for collection-expression analyzers.</summary>
internal static class CollectionExpressionHelper
{
    /// <summary>The numeric C# 12 language-version value.</summary>
    public const LanguageVersion CSharp12 = LanguageVersion.CSharp12;

    /// <summary>Resolves the conservative set of generic collection target definitions.</summary>
    /// <param name="compilation">The compilation.</param>
    /// <returns>The accepted target definitions.</returns>
    internal static INamedTypeSymbol[] ResolveTargets(Compilation compilation)
    {
        var targets = new INamedTypeSymbol[6];
        var count = 0;
        Add(compilation, targets, ref count, "System.Collections.Generic.List`1");
        Add(compilation, targets, ref count, "System.Collections.Generic.IList`1");
        Add(compilation, targets, ref count, "System.Collections.Generic.IEnumerable`1");
        Add(compilation, targets, ref count, "System.Collections.Generic.IReadOnlyList`1");
        Add(compilation, targets, ref count, "System.Collections.Generic.ICollection`1");
        Add(compilation, targets, ref count, "System.Collections.Generic.IReadOnlyCollection`1");

        if (count == targets.Length)
        {
            return targets;
        }

        var resized = new INamedTypeSymbol[count];
        Array.Copy(targets, resized, count);
        return resized;
    }

    /// <summary>Returns whether collection expressions are enabled for the syntax tree.</summary>
    /// <param name="node">A node in the syntax tree.</param>
    /// <returns><see langword="true"/> for C# 12 or later.</returns>
    internal static bool IsLanguageSupported(SyntaxNode node) =>
        ((CSharpParseOptions)node.SyntaxTree.Options).LanguageVersion >= CSharp12;

    /// <summary>Returns whether the expression has an explicit target type and that type is accepted.</summary>
    /// <param name="context">The syntax analysis context.</param>
    /// <param name="expression">The candidate expression.</param>
    /// <param name="targets">The accepted named target definitions.</param>
    /// <returns><see langword="true"/> when replacement with a collection expression is conservative.</returns>
    internal static bool HasAcceptedTarget(
        in SyntaxNodeAnalysisContext context,
        ExpressionSyntax expression,
        INamedTypeSymbol[] targets)
    {
        if (!TryGetConvertedTypeWithExplicitTarget(context, expression, out var converted))
        {
            return false;
        }

        return converted is IArrayTypeSymbol { Rank: 1 }
            || (converted is INamedTypeSymbol named && TypeRelations.IsOneOf(named.OriginalDefinition, targets));
    }

    /// <summary>Gets the converted type only when the expression has an explicit target context.</summary>
    /// <param name="context">The syntax analysis context.</param>
    /// <param name="expression">The candidate expression.</param>
    /// <param name="converted">The converted target type.</param>
    /// <returns><see langword="true"/> when a target context exists and a converted type was resolved.</returns>
    internal static bool TryGetConvertedTypeWithExplicitTarget(
        in SyntaxNodeAnalysisContext context,
        ExpressionSyntax expression,
        out ITypeSymbol? converted)
    {
        converted = null;
        if (!HasExplicitTarget(expression) || SuppliesAnInferredTypeArgument(context, expression))
        {
            return false;
        }

        converted = context.SemanticModel.GetTypeInfo(expression, context.CancellationToken).ConvertedType;
        return converted is not null;
    }

    /// <summary>Returns whether a type is <c>System.Span&lt;T&gt;</c> or <c>System.ReadOnlySpan&lt;T&gt;</c>.</summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for span targets.</returns>
    internal static bool IsSpanTarget(ITypeSymbol? type) =>
        type is INamedTypeSymbol
        {
            TypeArguments.Length: 1,
            ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true },
            Name: "Span" or "ReadOnlySpan"
        };

    /// <summary>Returns whether the expression is the argument a generic call infers a type argument from.</summary>
    /// <param name="context">The syntax analysis context.</param>
    /// <param name="expression">The candidate expression.</param>
    /// <returns><see langword="true"/> when replacing the expression would leave inference nothing to work from.</returns>
    /// <remarks>
    /// A collection expression has no type of its own — it takes one from its target. So where the target
    /// is a method type parameter, the "target type" the model reports was inferred from this very
    /// expression, and removing it takes the only evidence inference had: the call then fails with CS0411
    /// or CS0311. The parameter is read in its original definition, because after a successful inference
    /// the substituted parameter type is the concrete type inference produced, which looks like an
    /// explicit target. A type parameter of the containing type is fine — the receiver already fixed it.
    /// </remarks>
    private static bool SuppliesAnInferredTypeArgument(in SyntaxNodeAnalysisContext context, ExpressionSyntax expression)
    {
        if (expression.Parent is not ArgumentSyntax argument
            || argument.Parent is not ArgumentListSyntax argumentList
            || argumentList.Parent is not SyntaxNode call
            || context.SemanticModel.GetSymbolInfo(call, context.CancellationToken).Symbol is not IMethodSymbol method
            || method.TypeParameters.IsEmpty)
        {
            return false;
        }

        var index = argumentList.Arguments.IndexOf(argument);
        return index >= 0
            && ArgumentBinding.FindParameter(method, argumentList.Arguments, index) is { } parameter
            && MentionsMethodTypeParameter(parameter.OriginalDefinition.Type);
    }

    /// <summary>Returns whether a type mentions a type parameter declared by the method itself.</summary>
    /// <param name="type">The parameter's declared type.</param>
    /// <returns><see langword="true"/> when inference has to pin the type down.</returns>
    private static bool MentionsMethodTypeParameter(ITypeSymbol type)
    {
        switch (type)
        {
            case ITypeParameterSymbol { TypeParameterKind: TypeParameterKind.Method }:
                return true;

            case IArrayTypeSymbol array:
                return MentionsMethodTypeParameter(array.ElementType);

            case INamedTypeSymbol named:
            {
                for (var i = 0; i < named.TypeArguments.Length; i++)
                {
                    if (MentionsMethodTypeParameter(named.TypeArguments[i]))
                    {
                        return true;
                    }
                }

                return false;
            }

            default:
                return false;
        }
    }

    /// <summary>Returns whether an expression appears in a context with an explicit target type.</summary>
    /// <param name="expression">The candidate expression.</param>
    /// <returns><see langword="true"/> when the context supplies a target type.</returns>
    private static bool HasExplicitTarget(ExpressionSyntax expression) =>
        expression.Parent is EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax declaration } }
            ? declaration.Type is not IdentifierNameSyntax { Identifier.Text: "var" }
            : expression.Parent is AssignmentExpressionSyntax
                or ArrowExpressionClauseSyntax
                or ArgumentSyntax
                || (expression.Parent is ReturnStatementSyntax statement && HasExplicitReturnType(statement));

    /// <summary>Checks whether a return statement can take its type from a declared return type.</summary>
    /// <param name="statement">The return statement.</param>
    /// <returns>Whether the enclosing function has an explicit return type.</returns>
    private static bool HasExplicitReturnType(ReturnStatementSyntax statement)
    {
        for (var parent = statement.Parent; parent is not null; parent = parent.Parent)
        {
            switch (parent)
            {
                case ParenthesizedLambdaExpressionSyntax { ReturnType: not null } or LocalFunctionStatementSyntax or MemberDeclarationSyntax:
                    return true;

                case AnonymousFunctionExpressionSyntax:

                    // The original expression can supply the lambda's inferred return type.
                    return false;
            }
        }

        return true;
    }

    /// <summary>Adds a well-known target definition when it exists.</summary>
    /// <param name="compilation">The compilation.</param>
    /// <param name="targets">The target set.</param>
    /// <param name="count">The number of populated targets in <paramref name="targets"/>.</param>
    /// <param name="metadataName">The metadata name.</param>
    private static void Add(Compilation compilation, INamedTypeSymbol[] targets, ref int count, string metadataName)
    {
        if (compilation.GetTypeByMetadataName(metadataName) is not { } type)
        {
            return;
        }

        targets[count] = type;
        count++;
    }
}
