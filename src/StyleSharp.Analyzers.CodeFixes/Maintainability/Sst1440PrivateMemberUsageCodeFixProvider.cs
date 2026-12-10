// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Removes unused private members reported by SST1440.</summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sst1440PrivateMemberUsageCodeFixProvider))]
[Shared]
public sealed class Sst1440PrivateMemberUsageCodeFixProvider : CodeFixProvider
{
    /// <summary>Batches this fix's edits across a document.</summary>
    private static readonly BatchEditFixAllProvider FixAll = new(RegisterBatchEdits);

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArrays.Of(MaintainabilityRules.RemoveUnusedPrivateMember.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => FixAll;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetRequiredSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var model = await context.Document.GetRequiredSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
        foreach (var diagnostic in context.Diagnostics)
        {
            if (FindTarget(root, model, diagnostic, context.CancellationToken) is null)
            {
                continue;
            }

            context.RegisterCodeFix(
                CodeAction.Create(
                    "Remove unused private member",
                    token => Task.FromResult(Apply(context.Document, root, diagnostic, model, token)),
                    nameof(Sst1440PrivateMemberUsageCodeFixProvider)),
                diagnostic);
        }
    }

    /// <summary>Registers the edits that fix one diagnostic against the editor's original root.</summary>
    /// <param name="editor">The shared document editor.</param>
    /// <param name="diagnostic">The diagnostic to fix.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    internal static void RegisterBatchEdits(DocumentEditor editor, Diagnostic diagnostic, CancellationToken cancellationToken)
    {
        if (!TryCreateReplacement(editor.OriginalRoot, editor.SemanticModel, diagnostic, cancellationToken, out var oldNode, out var replacement))
        {
            return;
        }

        if (replacement is null)
        {
            editor.RemoveNode(oldNode, SyntaxRemoveOptions.KeepUnbalancedDirectives);
            return;
        }

        editor.ReplaceNode(oldNode, replacement);
    }

    /// <summary>Applies one unused-member fix.</summary>
    /// <param name="document">The document.</param>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic.</param>
    /// <param name="model">The semantic model, if the root is attached to a compilation.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The updated document.</returns>
    internal static Document Apply(Document document, SyntaxNode root, Diagnostic diagnostic, SemanticModel? model, CancellationToken cancellationToken)
    {
        if (!TryCreateReplacement(root, model, diagnostic, cancellationToken, out var oldNode, out var replacement))
        {
            return document;
        }

        var updated = replacement is null
            ? root.RemoveNode(oldNode, SyntaxRemoveOptions.KeepUnbalancedDirectives)
            : root.ReplaceNode(oldNode, replacement);
        return updated is null ? document : document.WithSyntaxRoot(updated);
    }

    /// <summary>Creates the member removal or narrowed field/event declaration edit.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="model">The semantic model, if available.</param>
    /// <param name="diagnostic">The diagnostic.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <param name="oldNode">The node to remove or replace.</param>
    /// <param name="replacement">The replacement node, or <see langword="null"/> for removal.</param>
    /// <returns><see langword="true"/> when a safe edit was found.</returns>
    private static bool TryCreateReplacement(
        SyntaxNode root,
        SemanticModel? model,
        Diagnostic diagnostic,
        CancellationToken cancellationToken,
        [NotNullWhen(true)] out SyntaxNode? oldNode,
        out SyntaxNode? replacement)
    {
        replacement = null;
        oldNode = FindTarget(root, model, diagnostic, cancellationToken);
        if (oldNode is not VariableDeclaratorSyntax variable)
        {
            return oldNode is not null;
        }

        // FindTarget only returns the declarator of a field or an event field.
        var declaration = (VariableDeclarationSyntax)variable.Parent!;
        if (declaration.Parent is FieldDeclarationSyntax field)
        {
            oldNode = field;
            replacement = RemoveVariable(field, declaration, variable);
            return true;
        }

        var eventField = (EventFieldDeclarationSyntax)declaration.Parent!;
        oldNode = eventField;
        replacement = RemoveVariable(eventField, declaration, variable);
        return true;
    }

    /// <summary>Resolves the reported field or event variable, or the reported member, without building the edit.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="model">The semantic model, if available.</param>
    /// <param name="diagnostic">The diagnostic.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The variable declarator of a field or event, the member declaration, or <see langword="null"/> when neither applies.</returns>
    private static SyntaxNode? FindTarget(SyntaxNode root, SemanticModel? model, Diagnostic diagnostic, CancellationToken cancellationToken)
    {
        var parent = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent!;
        if (parent.FirstAncestorOrSelf<VariableDeclaratorSyntax>() is not { } variable)
        {
            return parent.FirstAncestorOrSelf<MemberDeclarationSyntax>();
        }

        if (variable.Parent is not VariableDeclarationSyntax { Parent: BaseFieldDeclarationSyntax field })
        {
            return null;
        }

        var safeToRemove = variable.Initializer is not { } initializer
            || field.Modifiers.Any(SyntaxKind.ConstKeyword)
            || (model is not null && IsConstantInitializer(model, initializer.Value, cancellationToken));
        return safeToRemove ? variable : null;
    }

    /// <summary>Checks for a compile-time constant with no executable conversion.</summary>
    /// <param name="model">The semantic model.</param>
    /// <param name="value">The initializer expression.</param>
    /// <param name="cancellationToken">A token that cancels the query.</param>
    /// <returns>Whether evaluating the initializer is free of side effects.</returns>
    private static bool IsConstantInitializer(SemanticModel model, ExpressionSyntax value, CancellationToken cancellationToken) =>
        model.GetConstantValue(value, cancellationToken).HasValue
        && model.GetConversion(value, cancellationToken) is { IsImplicit: true, IsUserDefined: false, IsDynamic: false };

    /// <summary>Removes one variable from a field declaration or returns <see langword="null"/> when the declaration should be removed.</summary>
    /// <param name="field">The field declaration.</param>
    /// <param name="declaration">The variable declaration.</param>
    /// <param name="variable">The variable to remove.</param>
    /// <returns>The replacement field declaration, or <see langword="null"/>.</returns>
    private static FieldDeclarationSyntax? RemoveVariable(
        FieldDeclarationSyntax field,
        VariableDeclarationSyntax declaration,
        VariableDeclaratorSyntax variable)
    {
        var variables = RemoveVariable(declaration.Variables, variable);
        return variables.Count == 0 ? null : field.WithDeclaration(declaration.WithVariables(variables));
    }

    /// <summary>Removes one variable from an event-field declaration or returns <see langword="null"/> when the declaration should be removed.</summary>
    /// <param name="eventField">The event-field declaration.</param>
    /// <param name="declaration">The variable declaration.</param>
    /// <param name="variable">The variable to remove.</param>
    /// <returns>The replacement event-field declaration, or <see langword="null"/>.</returns>
    private static EventFieldDeclarationSyntax? RemoveVariable(
        EventFieldDeclarationSyntax eventField,
        VariableDeclarationSyntax declaration,
        VariableDeclaratorSyntax variable)
    {
        var variables = RemoveVariable(declaration.Variables, variable);
        return variables.Count == 0 ? null : eventField.WithDeclaration(declaration.WithVariables(variables));
    }

    /// <summary>Removes one variable declarator from a separated list.</summary>
    /// <param name="variables">The original variables.</param>
    /// <param name="variable">The variable to remove.</param>
    /// <returns>The updated variable list.</returns>
    private static SeparatedSyntaxList<VariableDeclaratorSyntax> RemoveVariable(
        SeparatedSyntaxList<VariableDeclaratorSyntax> variables,
        VariableDeclaratorSyntax variable)
    {
        var kept = new List<VariableDeclaratorSyntax>(variables.Count);
        for (var i = 0; i < variables.Count; i++)
        {
            if (variables[i] != variable)
            {
                kept.Add(variables[i].WithoutTrivia());
            }
        }

        return SyntaxFactory.SeparatedList(kept);
    }
}
