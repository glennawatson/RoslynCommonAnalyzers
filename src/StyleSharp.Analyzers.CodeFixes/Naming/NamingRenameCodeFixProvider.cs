// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Rename;

namespace StyleSharp.Analyzers;

/// <summary>
/// A single rename code fix shared by every naming (SST13xx) rule. Each analyzer
/// records the suggested replacement name in the diagnostic's properties under
/// <see cref="NamingDiagnostic.NewNameKey"/>; this fix reads it and renames the
/// declared symbol across the whole solution.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(NamingRenameCodeFixProvider))]
[Shared]
public sealed class NamingRenameCodeFixProvider : CodeFixProvider
{
    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => NamingRules.AllFixableIds;

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = null;
        foreach (var diagnostic in context.Diagnostics)
        {
            if (!TryGetNewName(diagnostic, out var newName))
            {
                continue;
            }

            // A local or parameter renamed to a name the member already uses would shadow it or collide with it.
            root ??= await context.Document.GetRequiredSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
            if (NameIsUsedInDeclaringScope(root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true), newName))
            {
                continue;
            }

            context.RegisterCodeFix(
                CodeAction.Create(
                    $"Rename to '{newName}'",
                    cancellationToken => RenameAsync(context.Document, diagnostic, newName, cancellationToken),
                    equivalenceKey: nameof(NamingRenameCodeFixProvider)),
                diagnostic);
        }
    }

    /// <summary>Renames the declared symbol at <paramref name="node"/> to <paramref name="newName"/> across the solution.</summary>
    /// <param name="document">The document containing the declaration.</param>
    /// <param name="node">The declaration node whose symbol should be renamed.</param>
    /// <param name="newName">The replacement name.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The updated solution.</returns>
    internal static async Task<Solution> RenameAsync(Document document, SyntaxNode node, string newName, CancellationToken cancellationToken)
    {
        var solution = document.Project.Solution;

        var model = await document.GetRequiredSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        return model.GetDeclaredSymbol(node, cancellationToken) is not { } symbol
            ? solution
            : await Renamer
                .RenameSymbolAsync(solution, symbol, default, newName, cancellationToken)
                .ConfigureAwait(false);
    }

    /// <summary>Reads the replacement name the analyzer stored on a diagnostic.</summary>
    /// <param name="diagnostic">The diagnostic.</param>
    /// <param name="newName">The replacement name.</param>
    /// <returns><see langword="true"/> when the diagnostic carries a non-empty name.</returns>
    private static bool TryGetNewName(Diagnostic diagnostic, out string newName)
    {
        newName = string.Empty;
        if (!diagnostic.Properties.TryGetValue(NamingDiagnostic.NewNameKey, out var stored) || string.IsNullOrEmpty(stored))
        {
            return false;
        }

        newName = stored!;
        return true;
    }

    /// <summary>Returns whether a local or parameter declaration sits in a member that already uses the new name.</summary>
    /// <param name="declaration">The declaration node the diagnostic points at.</param>
    /// <param name="newName">The replacement name.</param>
    /// <returns><see langword="true"/> when renaming could collide with, or capture, another name in the member.</returns>
    /// <remarks>Fields, properties, methods, and types are not scoped to a member body, so they are never held back here.</remarks>
    private static bool NameIsUsedInDeclaringScope(SyntaxNode declaration, string newName)
    {
        if (!IsLocalScoped(declaration) || declaration.FirstAncestorOrSelf<MemberDeclarationSyntax>() is not { } scope)
        {
            return false;
        }

        foreach (var token in scope.DescendantTokens())
        {
            if (token.IsKind(SyntaxKind.IdentifierToken) && string.Equals(token.ValueText, newName, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether a declaration names a parameter or a local, whose scope is a member body.</summary>
    /// <param name="declaration">The declaration node.</param>
    /// <returns><see langword="true"/> for a parameter, local, loop variable, catch variable, pattern variable, or local function.</returns>
    private static bool IsLocalScoped(SyntaxNode declaration) =>
        declaration is ParameterSyntax
            or ForEachStatementSyntax
            or CatchDeclarationSyntax
            or SingleVariableDesignationSyntax
            or LocalFunctionStatementSyntax
            or VariableDeclaratorSyntax { Parent.Parent: not (FieldDeclarationSyntax or EventFieldDeclarationSyntax) };

    /// <summary>Resolves the declaration only when the rename action is invoked.</summary>
    /// <param name="document">The document containing the declaration.</param>
    /// <param name="diagnostic">The diagnostic identifying the declaration.</param>
    /// <param name="newName">The replacement name.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The updated solution.</returns>
    private static async Task<Solution> RenameAsync(Document document, Diagnostic diagnostic, string newName, CancellationToken cancellationToken)
    {
        var root = await document.GetRequiredSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        var node = root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true);
        return await RenameAsync(document, node, newName, cancellationToken).ConfigureAwait(false);
    }
}
