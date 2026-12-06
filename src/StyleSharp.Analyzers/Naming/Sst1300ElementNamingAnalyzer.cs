// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>
/// Requires types and members to use the .NET PascalCase convention (SST1300):
/// classes, structs, records, enums, delegates, methods, properties, events, and
/// enum members. Overrides and explicit interface implementations are skipped
/// because their names are dictated elsewhere. Interfaces are handled by SST1302.
/// </summary>
/// <remarks>
/// This rule owns the first character of a name. SST1319 picks up the rest of an
/// enumeration's type name — an underscore, or an acronym written all in capitals —
/// which is why the two never report the same name twice.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst1300ElementNamingAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(NamingRules.ElementPascalCase);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterSyntaxNodeAction(
            Analyze,
            SyntaxKind.ClassDeclaration,
            SyntaxKind.StructDeclaration,
            SyntaxKind.RecordDeclaration,
            SyntaxKind.RecordStructDeclaration,
            SyntaxKind.EnumDeclaration,
            SyntaxKind.DelegateDeclaration,
            SyntaxKind.MethodDeclaration,
            SyntaxKind.PropertyDeclaration,
            SyntaxKind.EventDeclaration,
            SyntaxKind.EventFieldDeclaration,
            SyntaxKind.EnumMemberDeclaration);
    }

    /// <summary>Dispatches a declaration to the PascalCase check, extracting its identifier and skipping inherited members.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        switch (context.Node)
        {
            case EventFieldDeclarationSyntax eventField:
            {
                foreach (var variable in eventField.Declaration.Variables)
                {
                    CheckPascalCase(context, variable.Identifier);
                }

                break;
            }

            case MethodDeclarationSyntax method:
            {
                if (!IsInherited(method.Modifiers, method.ExplicitInterfaceSpecifier))
                {
                    CheckPascalCase(context, method.Identifier);
                }

                break;
            }

            case PropertyDeclarationSyntax property:
            {
                if (!IsInherited(property.Modifiers, property.ExplicitInterfaceSpecifier))
                {
                    CheckPascalCase(context, property.Identifier);
                }

                break;
            }

            case EventDeclarationSyntax @event:
            {
                if (!IsInherited(@event.Modifiers, @event.ExplicitInterfaceSpecifier))
                {
                    CheckPascalCase(context, @event.Identifier);
                }

                break;
            }

            case TypeDeclarationSyntax type:
            {
                CheckPascalCase(context, type.Identifier);
                break;
            }

            case EnumDeclarationSyntax @enum:
            {
                CheckPascalCase(context, @enum.Identifier);
                break;
            }

            case DelegateDeclarationSyntax @delegate:
            {
                CheckPascalCase(context, @delegate.Identifier);
                break;
            }

            default:
            {
                CheckPascalCase(context, ((EnumMemberDeclarationSyntax)context.Node).Identifier);
                break;
            }
        }
    }

    /// <summary>Reports SST1300 when <paramref name="identifier"/> does not begin with an upper-case letter.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="identifier">The identifier token to check.</param>
    private static void CheckPascalCase(in SyntaxNodeAnalysisContext context, SyntaxToken identifier)
    {
        var name = GetIdentifierText(identifier);
        if (NamingHelper.IsAllUnderscores(name) || NamingHelper.BeginsWithUpperCase(name))
        {
            return;
        }

        NamingDiagnostic.Report(context, NamingRules.ElementPascalCase, identifier, name, NamingHelper.SuggestPascalCase(name));
    }

    /// <summary>Returns whether a member is an override or explicit interface implementation (its name is dictated elsewhere).</summary>
    /// <param name="modifiers">The member's modifiers.</param>
    /// <param name="explicitInterface">The member's explicit interface specifier, if any.</param>
    /// <returns><see langword="true"/> when the member should be skipped.</returns>
    private static bool IsInherited(in SyntaxTokenList modifiers, ExplicitInterfaceSpecifierSyntax? explicitInterface) =>
        explicitInterface is not null || ModifierListHelper.Contains(modifiers, SyntaxKind.OverrideKeyword);

    /// <summary>Returns the source identifier text, unescaping verbatim identifiers only when needed.</summary>
    /// <param name="identifier">The identifier token.</param>
    /// <returns>The comparison-ready identifier text.</returns>
    private static string GetIdentifierText(SyntaxToken identifier) =>
        identifier.Text is ['@', ..] ? identifier.ValueText : identifier.Text;
}
