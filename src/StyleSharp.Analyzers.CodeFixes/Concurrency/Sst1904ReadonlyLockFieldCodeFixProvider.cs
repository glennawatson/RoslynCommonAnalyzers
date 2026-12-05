// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Formatting;

namespace StyleSharp.Analyzers;

/// <summary>
/// Makes a non-readonly lock field <c>readonly</c> (SST1904) so no later assignment can swap the lock
/// object out from under a caller already holding it. The fix bails when the field is assigned outside a
/// constructor: there the code is genuinely changing the lock object, and the author has to decide what
/// that means.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sst1904ReadonlyLockFieldCodeFixProvider))]
[Shared]
public sealed class Sst1904ReadonlyLockFieldCodeFixProvider : CodeFixProvider
{
    /// <summary>Batches this fix's edits across a document.</summary>
    private static readonly BatchEditFixAllProvider FixAll = new(static (root, model, current) => TryRewrite(root, model, current, CancellationToken.None));

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArrays.Of(ConcurrencyRules.DoNotLockOnNonReadonlyField.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => FixAll;

    /// <inheritdoc/>
    public override Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var cancellationToken = context.CancellationToken;
        return ReplaceNodeCodeFix.RegisterAsync(
            context,
            "Make the lock field readonly",
            nameof(Sst1904ReadonlyLockFieldCodeFixProvider),
            (root, model, diagnostic) => CanRewrite(root, model, diagnostic, cancellationToken),
            static (root, model, diagnostic) => TryRewrite(root, model, diagnostic, CancellationToken.None));
    }

    /// <summary>Resolves the reported lock field and builds its readonly replacement.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="model">The semantic model for the document.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <param name="cancellationToken">A token that cancels symbol resolution and the assignment scan.</param>
    /// <returns>The nodes to swap, or <see langword="null"/> when the field must not be made readonly here.</returns>
    private static NodeReplacement? TryRewrite(SyntaxNode root, SemanticModel model, Diagnostic diagnostic, CancellationToken cancellationToken)
    {
        if (root.FindNode(diagnostic.Location.SourceSpan) is not { } target
            || model.GetSymbolInfo(target, cancellationToken).Symbol is not IFieldSymbol field
            || field.DeclaringSyntaxReferences is not [var reference]
            || reference.GetSyntax(cancellationToken) is not VariableDeclaratorSyntax { Parent.Parent: FieldDeclarationSyntax declaration }
            || declaration.Declaration.Variables.Count != 1
            || declaration.Modifiers.Any(SyntaxKind.ReadOnlyKeyword)
            || AssignedOutsideConstructor(declaration.Parent, field, model, cancellationToken))
        {
            return null;
        }

        var replacement = AddReadonly(declaration);
        return new NodeReplacement(declaration, replacement, static current => AddReadonly((FieldDeclarationSyntax)current));
    }

    /// <summary>Checks the field's declaration and writes before offering the modifier edit.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <param name="cancellationToken">The registration cancellation token.</param>
    /// <returns>Whether the field can be made readonly.</returns>
    private static bool CanRewrite(SyntaxNode root, SemanticModel model, Diagnostic diagnostic, CancellationToken cancellationToken) =>
        root.FindNode(diagnostic.Location.SourceSpan)is { } target
            && model.GetSymbolInfo(target, cancellationToken).Symbol is IFieldSymbol field
            && field.DeclaringSyntaxReferences is [var reference]
            && reference.GetSyntax(cancellationToken)is VariableDeclaratorSyntax { Parent.Parent: FieldDeclarationSyntax declaration }
            && declaration.Declaration.Variables.Count == 1
            && !declaration.Modifiers.Any(SyntaxKind.ReadOnlyKeyword)
            && !AssignedOutsideConstructor(declaration.Parent, field, model, cancellationToken);

    /// <summary>Returns whether the field is assigned anywhere outside a constructor.</summary>
    /// <param name="typeDeclaration">The declaring type node.</param>
    /// <param name="field">The field symbol.</param>
    /// <param name="model">The semantic model for the document.</param>
    /// <param name="cancellationToken">A token that cancels the assignment scan.</param>
    /// <returns><see langword="true"/> when a write outside a constructor makes the fix unsafe.</returns>
    private static bool AssignedOutsideConstructor(SyntaxNode? typeDeclaration, IFieldSymbol field, SemanticModel model, CancellationToken cancellationToken)
    {
        if (typeDeclaration is null)
        {
            return false;
        }

        var state = new SymbolReferenceSearch(field, model, cancellationToken);

        // A readonly field cannot be passed by ref or out (CS0192), or returned or bound by ref, outside a constructor.
        var byRef = !DescendantTraversalHelper.VisitDescendants(
            typeDeclaration,
            ref state,
            static (ArgumentSyntax argument, ref SymbolReferenceSearch current) =>
                !(argument.RefKindKeyword.Kind() is SyntaxKind.RefKeyword or SyntaxKind.OutKeyword
                    && IsTheField(argument.Expression, ref current)));
        if (byRef)
        {
            return true;
        }

        byRef = !DescendantTraversalHelper.VisitDescendants(
            typeDeclaration,
            ref state,
            static (RefExpressionSyntax refExpression, ref SymbolReferenceSearch current) =>
                !IsTheField(refExpression.Expression, ref current));
        if (byRef)
        {
            return true;
        }

        return !DescendantTraversalHelper.VisitDescendants(
            typeDeclaration,
            ref state,
            static (AssignmentExpressionSyntax assignment, ref SymbolReferenceSearch current) =>
            {
                current.CancellationToken.ThrowIfCancellationRequested();
                var target = assignment.Left;
                while (target is ParenthesizedExpressionSyntax parenthesized)
                {
                    target = parenthesized.Expression;
                }

                if ((target is IdentifierNameSyntax identifier && identifier.Identifier.ValueText != current.Symbol.Name)
                    || (target is MemberAccessExpressionSyntax access && access.Name.Identifier.ValueText != current.Symbol.Name))
                {
                    return true;
                }

                return assignment.FirstAncestorOrSelf<ConstructorDeclarationSyntax>() is not null
                    || !SymbolEqualityComparer.Default.Equals(current.Model.GetSymbolInfo(assignment.Left, current.CancellationToken).Symbol, current.Symbol);
            });
    }

    /// <summary>Returns whether an expression names the field, ignoring parentheses and a <c>this.</c> style qualifier.</summary>
    /// <param name="expression">The expression to test.</param>
    /// <param name="current">The search state holding the field and the semantic model.</param>
    /// <returns><see langword="true"/> when the expression binds to the field.</returns>
    private static bool IsTheField(ExpressionSyntax expression, ref SymbolReferenceSearch current)
    {
        while (expression is ParenthesizedExpressionSyntax parenthesized)
        {
            expression = parenthesized.Expression;
        }

        var name = expression switch
        {
            IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
            MemberAccessExpressionSyntax access => access.Name.Identifier.ValueText,
            _ => null,
        };

        return name == current.Symbol.Name
            && SymbolEqualityComparer.Default.Equals(current.Model.GetSymbolInfo(expression, current.CancellationToken).Symbol, current.Symbol);
    }

    /// <summary>Inserts <c>readonly</c> into a field declaration's modifiers.</summary>
    /// <param name="declaration">The field declaration.</param>
    /// <returns>The updated declaration.</returns>
    private static FieldDeclarationSyntax AddReadonly(FieldDeclarationSyntax declaration)
    {
        var modifiers = declaration.Modifiers;
        if (modifiers.Count == 0)
        {
            var lone = SyntaxFactory.Token(declaration.GetLeadingTrivia(), SyntaxKind.ReadOnlyKeyword, SyntaxFactory.TriviaList(SyntaxFactory.Space));
            return declaration.Update(
                declaration.AttributeLists,
                SyntaxFactory.TokenList(lone),
                declaration.Declaration.WithLeadingTrivia(SyntaxFactory.TriviaList()),
                declaration.SemicolonToken);
        }

        var appended = SyntaxFactory.Token(default, SyntaxKind.ReadOnlyKeyword, SyntaxFactory.TriviaList(SyntaxFactory.Space));
        return declaration.WithModifiers(modifiers.Add(appended)).WithAdditionalAnnotations(Formatter.Annotation);
    }
}
