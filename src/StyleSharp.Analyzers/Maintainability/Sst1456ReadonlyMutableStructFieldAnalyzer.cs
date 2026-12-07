// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers;

/// <summary>
/// Reports readonly fields whose type is a mutable source-defined struct (SST1456), unless the field is a
/// writable <c>readonly ref</c>, or is private and every use of it is visibly copy-free.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst1456ReadonlyMutableStructFieldAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(MaintainabilityRules.NoReadonlyMutableStructField);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        // One action per type, not per field, so a single walk over the type checks the uses of all its fields.
        context.RegisterSyntaxNodeAction(
            AnalyzeType,
            SyntaxKind.ClassDeclaration,
            SyntaxKind.StructDeclaration,
            SyntaxKind.RecordDeclaration,
            SyntaxKind.RecordStructDeclaration);
    }

    /// <summary>Reports each readonly field declarator in a type that stores a mutable struct and may be copied defensively.</summary>
    /// <param name="context">The syntax node context.</param>
    private static void AnalyzeType(SyntaxNodeAnalysisContext context)
    {
        var state = CollectType(context, (TypeDeclarationSyntax)context.Node);
        if (state.CopyFree is null || state.Candidates is null)
        {
            return;
        }

        ReadonlyStructFieldUses.RemoveCopiedFields(state.Type!, state.CopyFree, context.SemanticModel, context.CancellationToken);
        for (var i = 0; i < state.Candidates.Count; i++)
        {
            if (!state.CopyFree.Contains(state.Candidates[i].Field))
            {
                Report(context, state.Candidates[i].Identifier);
            }
        }
    }

    /// <summary>Reports the readonly mutable struct fields that cannot be proven copy-free, and gathers the rest.</summary>
    /// <param name="context">The syntax node context.</param>
    /// <param name="declaration">The type declaration.</param>
    /// <returns>The fields left to check against the type's uses.</returns>
    private static TypeState CollectType(in SyntaxNodeAnalysisContext context, TypeDeclarationSyntax declaration)
    {
        var members = declaration.Members;
        var state = default(TypeState);
        for (var i = 0; i < members.Count; i++)
        {
            if (members[i] is not FieldDeclarationSyntax field
                || !ModifierListHelper.Contains(field.Modifiers, SyntaxKind.ReadOnlyKeyword)
                || field.Declaration.Variables.Count == 0
                || IsWritableRef(field.Declaration.Type))
            {
                continue;
            }

            // A type declaration always declares a type symbol.
            state.Type ??= context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken)!;
            if (FindField(state.Type, field.Declaration.Variables[0]) is { Type: INamedTypeSymbol fieldType } first && IsMutableSourceStruct(fieldType))
            {
                CollectFields(context, members, i, first, ref state);
            }
        }

        return state;
    }

    /// <summary>Returns whether a field's type is a writable reference, <c>ref T</c> rather than <c>ref readonly T</c>.</summary>
    /// <param name="type">The field declaration's type syntax.</param>
    /// <returns><see langword="true"/> for <c>ref T</c>.</returns>
    /// <remarks>
    /// On such a field, <c>readonly</c> only stops the reference being rebound. Members run on the referenced value
    /// itself, so nothing is copied.
    /// </remarks>
    private static bool IsWritableRef(TypeSyntax type) =>
        type is RefTypeSyntax refType && refType.ReadOnlyKeyword.IsKind(SyntaxKind.None);

    /// <summary>Finds the field a declarator declares among the type's members of that name.</summary>
    /// <param name="type">The type declaring the field.</param>
    /// <param name="declarator">The field declarator.</param>
    /// <returns>The field.</returns>
    /// <remarks>A by-name member lookup allocates less than <c>GetDeclaredSymbol</c> on the declarator, which matches locations.</remarks>
    private static IFieldSymbol FindField(INamedTypeSymbol type, VariableDeclaratorSyntax declarator)
    {
        // Roslyn declares a field for every declarator, even one missing its name, so the lookup always holds one.
        // A method of the same name (CS0102) can come before it.
        var members = type.GetMembers(declarator.Identifier.ValueText);
        var i = 0;
        while (members[i] is not IFieldSymbol)
        {
            i++;
        }

        return (IFieldSymbol)members[i];
    }

    /// <summary>Reports each declarator whose uses cannot be proven copy-free, and collects the rest for the type walk.</summary>
    /// <param name="context">The syntax node context.</param>
    /// <param name="members">The type's members.</param>
    /// <param name="index">The index of the readonly field declaration to collect.</param>
    /// <param name="first">The field the first declarator declares.</param>
    /// <param name="state">The candidates so far and the type's verdict, each worked out on first use.</param>
    private static void CollectFields(
        in SyntaxNodeAnalysisContext context,
        in SyntaxList<MemberDeclarationSyntax> members,
        int index,
        IFieldSymbol first,
        ref TypeState state)
    {
        var variables = ((FieldDeclarationSyntax)members[index]).Declaration.Variables;
        for (var j = 0; j < variables.Count; j++)
        {
            var identifier = variables[j].Identifier;
            var symbol = j == 0 ? first : FindField(state.Type!, variables[j]);
            if (symbol.DeclaredAccessibility != Accessibility.Private
                || !(state.CanProveCopyFree ??= ReadonlyStructFieldUses.CanProveCopyFree(state.Type!, context.Node.SyntaxTree)))
            {
                Report(context, identifier);
                continue;
            }

            state.CopyFree ??= new(SymbolEqualityComparer.Default);
            state.Candidates ??= new(CountReadonlyDeclarators(members, index));
            _ = state.CopyFree.Add(symbol);
            state.Candidates.Add(new(symbol, identifier));
        }
    }

    /// <summary>Counts the readonly field declarators from one member on, which bounds how many candidates the type can still add.</summary>
    /// <param name="members">The type's members.</param>
    /// <param name="index">The index of the first member to count.</param>
    /// <returns>The number of declarators.</returns>
    private static int CountReadonlyDeclarators(in SyntaxList<MemberDeclarationSyntax> members, int index)
    {
        var count = 0;
        for (var i = index; i < members.Count; i++)
        {
            if (members[i] is FieldDeclarationSyntax field
                && ModifierListHelper.Contains(field.Modifiers, SyntaxKind.ReadOnlyKeyword)
                && !IsWritableRef(field.Declaration.Type))
            {
                count += field.Declaration.Variables.Count;
            }
        }

        return count;
    }

    /// <summary>Reports one field declarator.</summary>
    /// <param name="context">The syntax node context.</param>
    /// <param name="identifier">The declarator's identifier.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Report(in SyntaxNodeAnalysisContext context, in SyntaxToken identifier) =>
        context.ReportDiagnostic(Diagnostic.Create(
            MaintainabilityRules.NoReadonlyMutableStructField,
            identifier.GetLocation(),
            identifier.ValueText));

    /// <summary>Returns whether a type is a mutable struct declared in source.</summary>
    /// <param name="type">The type symbol.</param>
    /// <returns><see langword="true"/> for non-readonly source structs.</returns>
    private static bool IsMutableSourceStruct(INamedTypeSymbol type) =>
        type.TypeKind == TypeKind.Struct
            && type.SpecialType == SpecialType.None
            && !type.IsReadOnly
            && !type.DeclaringSyntaxReferences.IsEmpty;

    /// <summary>A private readonly field that may turn out to be copy-free.</summary>
    /// <param name="Field">The field symbol.</param>
    /// <param name="Identifier">The declarator's identifier, where a diagnostic goes.</param>
    private readonly record struct FieldCandidate(IFieldSymbol Field, SyntaxToken Identifier);

    /// <summary>What one walk over a type has gathered.</summary>
    /// <param name="Type">The type's symbol, resolved for its first readonly field.</param>
    /// <param name="CopyFree">The fields that may turn out to be copy-free, created on first use.</param>
    /// <param name="Candidates">The same fields with their identifiers, created on first use.</param>
    /// <param name="CanProveCopyFree">Whether the type's uses can prove a field copy-free, worked out for its first private field.</param>
    private record struct TypeState(INamedTypeSymbol? Type, HashSet<ISymbol>? CopyFree, List<FieldCandidate>? Candidates, bool? CanProveCopyFree);
}
