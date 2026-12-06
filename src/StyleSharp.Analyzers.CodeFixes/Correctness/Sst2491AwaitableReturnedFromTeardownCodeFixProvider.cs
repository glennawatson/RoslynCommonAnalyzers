// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

namespace StyleSharp.Analyzers;

/// <summary>
/// Rewrites the method or local function reported by SST2491 to be <c>async</c> and to <c>await</c> its
/// returned tasks, so the teardown runs after the work completes. A generic task return becomes
/// <c>return await X;</c>; a non-generic <c>Task</c>/<c>ValueTask</c> return becomes <c>await X; return;</c>.
/// The fix is withheld where <c>await</c> would not compile — a return inside a <c>lock</c> body — leaving
/// that restructuring to the author.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sst2491AwaitableReturnedFromTeardownCodeFixProvider))]
[Shared]
public sealed class Sst2491AwaitableReturnedFromTeardownCodeFixProvider : CodeFixProvider
{
    /// <summary>Batches this fix's edits across a document.</summary>
    private static readonly BatchEditFixAllProvider FixAll = new(TryRewrite, TryGetBatchEditSpan);

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArrays.Of(CorrectnessRules.AwaitableReturnedFromTeardown.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => FixAll;

    /// <inheritdoc/>
    public override Task RegisterCodeFixesAsync(CodeFixContext context) =>
        ReplaceNodeCodeFix.RegisterAsync(
            context,
            "Make the method 'async' and await the call",
            nameof(Sst2491AwaitableReturnedFromTeardownCodeFixProvider),
            CanRewrite,
            TryRewrite);

    /// <summary>Resolves the span one diagnostic's edit replaces.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to inspect.</param>
    /// <param name="span">The span that identifies the edit target.</param>
    /// <returns><see langword="true"/> when an edit target resolves.</returns>
    internal static bool TryGetBatchEditSpan(SyntaxNode root, Diagnostic diagnostic, out TextSpan span)
    {
        var function = FindFixableFunction(root, diagnostic);
        span = function?.Span ?? default;
        return function is not null;
    }

    /// <summary>Checks applicability without constructing replacement syntax.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>Whether the reported shape can be rewritten.</returns>
    private static bool CanRewrite(SyntaxNode root, SemanticModel model, Diagnostic diagnostic)
    {
        if (FindFixableFunction(root, diagnostic)is not { } function
            || Decompose(function)is not (var modifiers, { } body)
            || modifiers.Any(SyntaxKind.AsyncKeyword))
        {
            return false;
        }

        var returns = new List<ReturnStatementSyntax>(capacity: 4);
        CollectOwnedReturns(body, returns);
        if (returns.Count == 0)
        {
            return false;
        }

        for (var i = 0; i < returns.Count; i++)
        {
            if (SyntaxAncestry.HasAncestorBefore<LockStatementSyntax>(returns[i], function))
            {
                return false;
            }
        }

        // A method or local function always declares a method symbol.
        return ((IMethodSymbol)model.GetDeclaredSymbol(function)!).ReturnType is INamedTypeSymbol;
    }

    /// <summary>Resolves the reported return to its function and builds the async replacement.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="model">The semantic model for the document.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>The nodes to swap, or <see langword="null"/> when no fix compiles here.</returns>
    private static NodeReplacement? TryRewrite(SyntaxNode root, SemanticModel model, Diagnostic diagnostic)
    {
        if (FindFixableFunction(root, diagnostic) is not { } function
            || Decompose(function) is not (var modifiers, { } body)
            || modifiers.Any(SyntaxKind.AsyncKeyword))
        {
            return null;
        }

        var returns = new List<ReturnStatementSyntax>(capacity: 4);
        CollectOwnedReturns(body, returns);
        if (returns.Count == 0)
        {
            return null;
        }

        for (var i = 0; i < returns.Count; i++)
        {
            if (SyntaxAncestry.HasAncestorBefore<LockStatementSyntax>(returns[i], function))
            {
                return null;
            }
        }

        // A method or local function always declares a method symbol.
        if (((IMethodSymbol)model.GetDeclaredSymbol(function)!).ReturnType is not INamedTypeSymbol returnType)
        {
            return null;
        }

        var producesValue = returnType.IsGenericType;
        var newBody = body.ReplaceNodes(returns, (original, _) => Awaitify(original, producesValue));
        var rewritten = ToAsyncFunction(function, newBody).WithAdditionalAnnotations(Microsoft.CodeAnalysis.Formatting.Formatter.Annotation);
        return new NodeReplacement(function, rewritten);
    }

    /// <summary>Finds the method or local function owning the reported return, when it is fixable.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>The owning method or local function, or <see langword="null"/> when it is neither.</returns>
    private static SyntaxNode? FindFixableFunction(SyntaxNode root, Diagnostic diagnostic)
    {
        if (root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<ReturnStatementSyntax>() is not { } returnStatement)
        {
            return null;
        }

        for (var node = returnStatement.Parent; node is not null; node = node.Parent)
        {
            switch (node)
            {
                case MethodDeclarationSyntax or LocalFunctionStatementSyntax:
                    return node;
                case AnonymousFunctionExpressionSyntax or BaseMethodDeclarationSyntax or AccessorDeclarationSyntax:
                    return null;
            }
        }

        return null;
    }

    /// <summary>Reads the modifiers and block body of a method or local function.</summary>
    /// <param name="function">The method or local function, as <see cref="FindFixableFunction"/> returns.</param>
    /// <returns>The modifiers and block body; the body is <see langword="null"/> when the function is expression-bodied.</returns>
    private static FunctionParts Decompose(SyntaxNode function)
    {
        if (function is MethodDeclarationSyntax method)
        {
            return new(method.Modifiers, method.Body);
        }

        var localFunction = (LocalFunctionStatementSyntax)function;
        return new(localFunction.Modifiers, localFunction.Body);
    }

    /// <summary>Collects the returns owned by a function's body, not descending into nested functions.</summary>
    /// <param name="node">The node to scan.</param>
    /// <param name="returns">The accumulating list of owned returns.</param>
    private static void CollectOwnedReturns(SyntaxNode node, List<ReturnStatementSyntax> returns)
    {
        foreach (var child in node.ChildNodes())
        {
            if (child is LocalFunctionStatementSyntax or AnonymousFunctionExpressionSyntax)
            {
                continue;
            }

            if (child is ReturnStatementSyntax { Expression: not null } returnStatement)
            {
                returns.Add(returnStatement);
                continue;
            }

            CollectOwnedReturns(child, returns);
        }
    }

    /// <summary>Rewrites one return so its task is awaited.</summary>
    /// <param name="returnStatement">The return to rewrite.</param>
    /// <param name="producesValue">Whether the method returns a generic task and the awaited value is returned.</param>
    /// <returns>The awaited replacement statement.</returns>
    private static StatementSyntax Awaitify(ReturnStatementSyntax returnStatement, bool producesValue)
    {
        var expression = returnStatement.Expression!;
        var awaitKeyword = SyntaxFactory.Token(expression.GetLeadingTrivia(), SyntaxKind.AwaitKeyword, SyntaxFactory.TriviaList(SyntaxFactory.Space));
        var awaited = SyntaxFactory.AwaitExpression(awaitKeyword, expression.WithLeadingTrivia());

        if (producesValue)
        {
            return returnStatement.WithExpression(awaited);
        }

        var awaitStatement = SyntaxFactory.ExpressionStatement(awaited);
        var bareReturn = SyntaxFactory.ReturnStatement();
        return SyntaxFactory.Block(
            SyntaxFactory.Token(returnStatement.GetLeadingTrivia(), SyntaxKind.OpenBraceToken, SyntaxFactory.TriviaList(SyntaxFactory.ElasticMarker)),
            SyntaxFactory.List<StatementSyntax>([awaitStatement, bareReturn]),
            SyntaxFactory.Token(SyntaxKind.CloseBraceToken));
    }

    /// <summary>Rebuilds a function node with the <c>async</c> modifier and a rewritten body.</summary>
    /// <param name="function">The original function.</param>
    /// <param name="body">The rewritten body.</param>
    /// <returns>The async function.</returns>
    private static SyntaxNode ToAsyncFunction(SyntaxNode function, BlockSyntax body)
    {
        if (function is MethodDeclarationSyntax method)
        {
            var (modifiers, returnType) = WithAsyncModifier(method.Modifiers, method.ReturnType);
            return method.Update(
                method.AttributeLists,
                modifiers,
                returnType,
                method.ExplicitInterfaceSpecifier,
                method.Identifier,
                method.TypeParameterList,
                method.ParameterList,
                method.ConstraintClauses,
                body,
                method.ExpressionBody,
                method.SemicolonToken);
        }

        var localFunction = (LocalFunctionStatementSyntax)function;
        var (localModifiers, localReturnType) = WithAsyncModifier(localFunction.Modifiers, localFunction.ReturnType);
        return localFunction.Update(
            localFunction.AttributeLists,
            localModifiers,
            localReturnType,
            localFunction.Identifier,
            localFunction.TypeParameterList,
            localFunction.ParameterList,
            localFunction.ConstraintClauses,
            body,
            localFunction.ExpressionBody,
            localFunction.SemicolonToken);
    }

    /// <summary>Adds the <c>async</c> modifier immediately before the return type, carrying trivia across.</summary>
    /// <param name="modifiers">The declaration's modifiers.</param>
    /// <param name="returnType">The declaration's return type.</param>
    /// <returns>The modifiers with async, and the return type adjusted when it led the declaration.</returns>
    private static AsyncSignature WithAsyncModifier(in SyntaxTokenList modifiers, TypeSyntax returnType)
    {
        if (modifiers.Count == 0)
        {
            var leading = SyntaxFactory.Token(returnType.GetLeadingTrivia(), SyntaxKind.AsyncKeyword, SyntaxFactory.TriviaList(SyntaxFactory.Space));
            return new(SyntaxFactory.TokenList(leading), returnType.WithLeadingTrivia());
        }

        var last = modifiers[modifiers.Count - 1];
        var placed = SyntaxFactory.Token(SyntaxFactory.TriviaList(SyntaxFactory.Space), SyntaxKind.AsyncKeyword, last.TrailingTrivia);
        return new(modifiers.Replace(last, last.WithTrailingTrivia()).Add(placed), returnType);
    }
}
