// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers;

/// <summary>Adds the <c>static</c> modifier to a class whose members are all static (SST1432).</summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MakeClassStaticCodeFixProvider))]
[Shared]
public sealed class MakeClassStaticCodeFixProvider : CodeFixProvider
{
    /// <summary>Batches this fix's edits across a document.</summary>
    private static readonly BatchEditFixAllProvider FixAll = new(
        DiagnosticEnclosingNode.Find<ClassDeclarationSyntax>,
        static (current, _) => MakeStatic((ClassDeclarationSyntax)current));

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArrays.Of(MaintainabilityRules.MakeClassStatic.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => FixAll;

    /// <inheritdoc/>
    public override Task RegisterCodeFixesAsync(CodeFixContext context) =>
        TargetCodeFix.RegisterAsync(
            context,
            "Mark the class 'static'",
            nameof(MakeClassStaticCodeFixProvider),
            DiagnosticEnclosingNode.Find<ClassDeclarationSyntax>,
            MakeStatic);

    /// <summary>Builds the class declaration with <c>static</c> inserted after the access modifiers and <c>sealed</c> dropped.</summary>
    /// <param name="declaration">The class declaration to mark static.</param>
    /// <returns>The rewritten declaration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ClassDeclarationSyntax MakeStatic(ClassDeclarationSyntax declaration) =>
        ClassModifierInsertion.InsertBeforePartial(RemoveSealed(declaration), SyntaxKind.StaticKeyword, takePartialIndentation: false);

    /// <summary>Removes <c>sealed</c>, which a static class already implies and cannot be combined with (CS0441).</summary>
    /// <param name="declaration">The class declaration.</param>
    /// <returns>The declaration without a <c>sealed</c> modifier.</returns>
    private static ClassDeclarationSyntax RemoveSealed(ClassDeclarationSyntax declaration)
    {
        var index = declaration.Modifiers.IndexOf(SyntaxKind.SealedKeyword);
        if (index < 0)
        {
            return declaration;
        }

        var sealedToken = declaration.Modifiers[index];
        var modifiers = declaration.Modifiers.RemoveAt(index);
        if (index != 0)
        {
            return declaration.WithModifiers(modifiers);
        }

        // The removed keyword carried the declaration's indentation, so the next token takes it over.
        return modifiers.Count > 0
            ? declaration.WithModifiers(modifiers.Replace(modifiers[0], modifiers[0].WithLeadingTrivia(sealedToken.LeadingTrivia)))
            : declaration.WithModifiers(modifiers).WithKeyword(declaration.Keyword.WithLeadingTrivia(sealedToken.LeadingTrivia));
    }
}
