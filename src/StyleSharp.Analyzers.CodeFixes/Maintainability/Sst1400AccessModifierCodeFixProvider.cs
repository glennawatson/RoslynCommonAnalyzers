// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Editing;

namespace StyleSharp.Analyzers;

/// <summary>Adds the implicit access modifier to a declaration that omits one (SST1400).</summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sst1400AccessModifierCodeFixProvider))]
[Shared]
public sealed class Sst1400AccessModifierCodeFixProvider : CodeFixProvider
{
    /// <summary>Batches this fix's edits across a document.</summary>
    private static readonly BatchEditFixAllProvider FixAll = new(RegisterBatchEdits);

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArrays.Of(
        MaintainabilityRules.AccessModifierDeclared.Id,
        OrderingRules.PartialElementAccess.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => FixAll;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetRequiredSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        foreach (var diagnostic in context.Diagnostics)
        {
            if (!TryGetTarget(root, diagnostic, out var member, out var modifier, out var accessibility))
            {
                continue;
            }

            // Another part of a partial type may already declare the accessibility this part leaves implicit.
            if (AsPartialType(member) is { } partialType)
            {
                var model = await context.Document.GetRequiredSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
                accessibility = EffectiveAccessibility(partialType, model, context.CancellationToken);
                modifier = SyntaxFacts.GetText(accessibility);
            }

            var chosen = accessibility;
            context.RegisterCodeFix(
                CodeAction.Create(
                    $"Add '{modifier}' modifier",
                    _ => AddAsync(context.Document, root, member, chosen),
                    equivalenceKey: nameof(Sst1400AccessModifierCodeFixProvider)),
                diagnostic);
        }
    }

    /// <summary>Registers the edits that fix one diagnostic against the editor's original root.</summary>
    /// <param name="editor">The shared document editor.</param>
    /// <param name="diagnostic">The diagnostic to fix.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    internal static void RegisterBatchEdits(DocumentEditor editor, Diagnostic diagnostic, CancellationToken cancellationToken)
    {
        if (!TryGetTarget(editor.OriginalRoot, diagnostic, out var member, out _, out var accessibility))
        {
            return;
        }

        if (AsPartialType(member) is { } partialType)
        {
            accessibility = EffectiveAccessibility(partialType, editor.SemanticModel, cancellationToken);
        }

        editor.ReplaceNode(member, (current, generator) => generator.WithAccessibility(current, accessibility));
    }

    /// <summary>Applies the implicit accessibility to the member.</summary>
    /// <param name="document">The document being fixed.</param>
    /// <param name="root">The syntax root of the document.</param>
    /// <param name="member">The member that omits an access modifier.</param>
    /// <param name="accessibility">The accessibility to declare.</param>
    /// <returns>The updated document.</returns>
    /// <remarks>The rewrite is a pure syntax edit over a root the caller already has, so there is nothing to cancel.</remarks>
    internal static Task<Document> AddAsync(Document document, SyntaxNode root, MemberDeclarationSyntax member, Accessibility accessibility)
    {
        var generator = SyntaxGenerator.GetGenerator(document);
        var updated = generator.WithAccessibility(member, accessibility);
        return Task.FromResult(document.WithSyntaxRoot(root.ReplaceNode(member, updated)));
    }

    /// <summary>Resolves a diagnostic to the member that omits its access modifier and the modifier the analyzer chose.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <param name="member">The member that omits an access modifier.</param>
    /// <param name="modifier">The modifier the analyzer chose.</param>
    /// <param name="accessibility">The accessibility that modifier declares.</param>
    /// <returns><see langword="true"/> when the diagnostic names a modifier and still resolves to a member.</returns>
    private static bool TryGetTarget(
        SyntaxNode root,
        Diagnostic diagnostic,
        [NotNullWhen(true)] out MemberDeclarationSyntax? member,
        out string? modifier,
        out Accessibility accessibility)
    {
        member = null;
        accessibility = Accessibility.NotApplicable;
        if (!diagnostic.Properties.TryGetValue(Sst1400AccessModifierAnalyzer.ModifierKey, out modifier) || string.IsNullOrEmpty(modifier))
        {
            return false;
        }

        member = DiagnosticEnclosingNode.Find<MemberDeclarationSyntax>(root, diagnostic);
        if (member is null)
        {
            return false;
        }

        // Both parts of a partial method must declare the same access. This document-level fix edits only one declaration.
        if (member is MethodDeclarationSyntax && diagnostic.Id == OrderingRules.PartialElementAccess.Id)
        {
            return false;
        }

        accessibility = string.Equals(modifier, "internal", StringComparison.Ordinal) ? Accessibility.Internal : Accessibility.Private;
        return true;
    }

    /// <summary>Returns a member as a type declared in more than one part.</summary>
    /// <param name="member">The member the diagnostic resolved to.</param>
    /// <returns>The <c>partial</c> type declaration, or <see langword="null"/> for any other member.</returns>
    private static TypeDeclarationSyntax? AsPartialType(MemberDeclarationSyntax member) =>
        member is TypeDeclarationSyntax type && type.Modifiers.Any(SyntaxKind.PartialKeyword) ? type : null;

    /// <summary>Gets the accessibility a partial type has across all its parts.</summary>
    /// <param name="type">The partial type declaration that omits an access modifier.</param>
    /// <param name="model">The semantic model of the declaration's tree.</param>
    /// <param name="cancellationToken">A token that cancels symbol resolution.</param>
    /// <returns>The accessibility another part declares, or the type's default when no part declares one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Accessibility EffectiveAccessibility(TypeDeclarationSyntax type, SemanticModel model, CancellationToken cancellationToken) =>
        model.GetDeclaredSymbol(type, cancellationToken)!.DeclaredAccessibility;
}
