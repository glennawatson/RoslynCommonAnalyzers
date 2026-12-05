// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>
/// Reports a type that pairs an enum discriminator with several mutually exclusive payload members —
/// a discriminated union written by hand, which C# 15 can state directly (SST2338).
/// </summary>
/// <remarks>
/// Gated on C# 15 being available and on the union marker interface resolving in the compilation,
/// so the suggested syntax would actually compile. The marker is resolved only after a type matches
/// the union shape. A type holding a value-typed payload is left alone
/// by default: a union stores its payload in a single object field, so that arm would box on every
/// construction. Set <c>stylesharp.SST2338.report_value_type_payloads = true</c> to report it anyway.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2338PreferUnionAnalyzer : DiagnosticAnalyzer
{
    /// <summary>How many distinct payload types make a tagged type a union rather than a plain record.</summary>
    /// <remarks>A single payload beside a tag is an optional value, not a choice between alternatives.</remarks>
    private const int MinimumPayloads = 2;

    /// <summary>The metadata name of the marker interface that identifies a union.</summary>
    private const string UnionMarkerMetadataName = "System.Runtime.CompilerServices.IUnion";

    /// <summary>The name endings that read as a discriminator rather than as data.</summary>
    private static readonly string[] DiscriminatorSuffixes = ["Kind", "Tag", "Case", "Discriminator", "Type"];

    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue =
        ImmutableArrays.Of(DesignRules.PreferUnion);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        CompilationStateRegistration.RegisterSyntaxNodeAction(
            context,
            static compilation => new LazyMetadataType(compilation, UnionMarkerMetadataName),
            Analyze,
            SyntaxKind.ClassDeclaration,
            SyntaxKind.StructDeclaration,
            SyntaxKind.RecordDeclaration,
            SyntaxKind.RecordStructDeclaration);
    }

    /// <summary>Reports one type whose shape is a hand-rolled union.</summary>
    /// <param name="context">The symbol analysis context.</param>
    /// <param name="unionMarker">The union marker resolved on first demand.</param>
    private static void Analyze(in SyntaxNodeAnalysisContext context, LazyMetadataType unionMarker)
    {
        var declaration = (TypeDeclarationSyntax)context.Node;
        if (declaration.Members.Count < MinimumPayloads + 1
            || !LanguageVersions.SupportsCSharp15(declaration)
            || context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is not INamedTypeSymbol type
            || !IsPrimaryDeclaration(type, declaration)
            || !HasSingleDiscriminator(type)
            || !HasExclusiveConstructorAlternatives(type, context.SemanticModel, context.CancellationToken))
        {
            return;
        }

        if (!HasReportablePayloads(context, type, declaration))
        {
            return;
        }

        if (unionMarker.Get() is not { } marker || ImplementsUnion(type, marker))
        {
            return;
        }

        context.ReportDiagnostic(DiagnosticHelper.Create(
            DesignRules.PreferUnion,
            declaration.Identifier.GetLocation(),
            type.Name));
    }

    /// <summary>Checks payload count and the setting that permits boxing value-type alternatives.</summary>
    /// <param name="context">The current analysis context.</param>
    /// <param name="type">The candidate type.</param>
    /// <param name="declaration">The current declaration.</param>
    /// <returns>Whether the payloads can be suggested as union cases.</returns>
    private static bool HasReportablePayloads(in SyntaxNodeAnalysisContext context, INamedTypeSymbol type, TypeDeclarationSyntax declaration) =>
        CountDistinctPayloads(type, context.CancellationToken, out var hasValueTypePayload) >= MinimumPayloads
        && (!hasValueTypePayload
            || PreferUnionOptions.Read(context.Options.AnalyzerConfigOptionsProvider.GetOptions(declaration.SyntaxTree)).ReportValueTypePayloads);

    /// <summary>Gets whether a type is the kind of declaration this rule considers at all.</summary>
    /// <param name="type">The declared type.</param>
    /// <returns>Whether the type is a concrete class or struct declared in source.</returns>
    private static bool IsEligible(INamedTypeSymbol type) =>
        type.TypeKind is TypeKind.Class or TypeKind.Struct
            && !type.IsAbstract
            && !type.IsStatic
            && !type.DeclaringSyntaxReferences.IsEmpty;

    /// <summary>Checks that this is the first declaration of an eligible type.</summary>
    /// <param name="type">The declared type.</param>
    /// <param name="declaration">The current declaration.</param>
    /// <returns>Whether this declaration should be analyzed.</returns>
    private static bool IsPrimaryDeclaration(INamedTypeSymbol type, TypeDeclarationSyntax declaration) =>
        IsEligible(type)
        && type.DeclaringSyntaxReferences[0].Span == declaration.Span
        && type.DeclaringSyntaxReferences[0].SyntaxTree == declaration.SyntaxTree;

    /// <summary>Gets whether a type already implements the union marker.</summary>
    /// <param name="type">The declared type.</param>
    /// <param name="unionMarker">The resolved union marker symbol.</param>
    /// <returns>Whether the type is already a union.</returns>
    private static bool ImplementsUnion(INamedTypeSymbol type, INamedTypeSymbol unionMarker)
    {
        foreach (var implemented in type.AllInterfaces)
        {
            if (SymbolEqualityComparer.Default.Equals(implemented, unionMarker))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Gets whether a type declares exactly one enum-typed member that reads as a discriminator.</summary>
    /// <param name="type">The declared type.</param>
    /// <returns><see langword="true"/> when there is exactly one.</returns>
    private static bool HasSingleDiscriminator(INamedTypeSymbol type)
    {
        var found = 0;
        foreach (var member in type.GetMembers())
        {
            var memberType = PayloadType(member);
            if (memberType is { TypeKind: TypeKind.Enum } && IsDiscriminatorName(member.Name))
            {
                found++;
            }
        }

        return found == 1;
    }

    /// <summary>Requires constructors to establish distinct, immutable tagged alternatives.</summary>
    /// <param name="type">The candidate type.</param>
    /// <param name="model">The declaration's semantic model.</param>
    /// <param name="cancellationToken">The analysis cancellation token.</param>
    /// <returns>Whether every constructor stores exactly one payload with a constant enum tag.</returns>
    private static bool HasExclusiveConstructorAlternatives(INamedTypeSymbol type, SemanticModel model, CancellationToken cancellationToken)
    {
        if (type.InstanceConstructors.Length != MinimumPayloads || !HasImmutableState(type, cancellationToken))
        {
            return false;
        }

        return TryGetConstructorAlternative(type.InstanceConstructors[0], model, cancellationToken, out var firstTag, out var firstPayload)
            && TryGetConstructorAlternative(type.InstanceConstructors[1], model, cancellationToken, out var secondTag, out var secondPayload)
            && !Equals(firstTag!.ConstantValue, secondTag!.ConstantValue)
            && !SymbolEqualityComparer.Default.Equals(PayloadType(firstPayload!), PayloadType(secondPayload!));
    }

    /// <summary>Checks that potential alternatives cannot be assigned independently.</summary>
    /// <param name="type">The candidate type.</param>
    /// <param name="cancellationToken">The analysis cancellation token.</param>
    /// <returns>Whether all potential state is immutable and uninitialized.</returns>
    private static bool HasImmutableState(INamedTypeSymbol type, CancellationToken cancellationToken)
    {
        foreach (var member in type.GetMembers())
        {
            var memberType = PayloadType(member);
            if (memberType is not null && (IsPayload(memberType) || memberType.TypeKind == TypeKind.Enum)
                && !IsImmutableMember(member, cancellationToken))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks a member for independent writes and initial values.</summary>
    /// <param name="member">The potential state member.</param>
    /// <param name="cancellationToken">The analysis cancellation token.</param>
    /// <returns>Whether the member is immutable and uninitialized.</returns>
    private static bool IsImmutableMember(ISymbol member, CancellationToken cancellationToken)
    {
        if (member is IFieldSymbol { IsReadOnly: false } or IPropertySymbol { SetMethod: not null })
        {
            return false;
        }

        foreach (var reference in member.DeclaringSyntaxReferences)
        {
            if (reference.GetSyntax(cancellationToken) is VariableDeclaratorSyntax { Initializer: not null }
                or PropertyDeclarationSyntax { Initializer: not null })
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Gets the alternative established by one simple constructor.</summary>
    /// <param name="constructor">The constructor symbol.</param>
    /// <param name="model">The declaration's semantic model.</param>
    /// <param name="cancellationToken">The analysis cancellation token.</param>
    /// <param name="tag">The assigned enum constant.</param>
    /// <param name="payload">The assigned payload.</param>
    /// <returns>Whether the constructor establishes one alternative.</returns>
    private static bool TryGetConstructorAlternative(
        IMethodSymbol constructor,
        SemanticModel model,
        CancellationToken cancellationToken,
        out IFieldSymbol? tag,
        out ISymbol? payload)
    {
        tag = null;
        payload = null;
        return !constructor.IsImplicitlyDeclared
            && constructor.DeclaringSyntaxReferences.Length == 1
            && constructor.DeclaringSyntaxReferences[0].SyntaxTree == model.SyntaxTree
            && constructor.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken) is ConstructorDeclarationSyntax
                { Initializer: null, Body: { Statements.Count: MinimumPayloads } } declaration
            && TryGetAlternative(declaration, constructor, model, cancellationToken, out tag, out payload);
    }

    /// <summary>Gets the tag and payload assigned directly by a simple constructor.</summary>
    /// <param name="declaration">The constructor declaration.</param>
    /// <param name="constructor">The constructor symbol.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">The analysis cancellation token.</param>
    /// <param name="tag">The enum constant identifying the alternative.</param>
    /// <param name="payload">The assigned payload member.</param>
    /// <returns>Whether both assignments establish an alternative.</returns>
    private static bool TryGetAlternative(
        ConstructorDeclarationSyntax declaration,
        IMethodSymbol constructor,
        SemanticModel model,
        CancellationToken cancellationToken,
        out IFieldSymbol? tag,
        out ISymbol? payload)
    {
        tag = null;
        payload = null;
        if (!TryGetAssignment(declaration.Body!.Statements[0], model, cancellationToken, out var firstTarget, out var firstValue)
            || !TryGetAssignment(declaration.Body.Statements[1], model, cancellationToken, out var secondTarget, out var secondValue))
        {
            return false;
        }

        if (PayloadType(firstTarget!)?.TypeKind != TypeKind.Enum)
        {
            (firstTarget, secondTarget) = (secondTarget, firstTarget);
            (firstValue, secondValue) = (secondValue, firstValue);
        }

        if (!IsTagAssignment(firstTarget!, firstValue!, constructor.ContainingType)
            || !IsPayloadAssignment(secondTarget!, secondValue!, constructor, cancellationToken))
        {
            return false;
        }

        tag = (IFieldSymbol)firstValue!;
        payload = secondTarget;
        return true;
    }

    /// <summary>Checks that a member receives a constant from its discriminator enum.</summary>
    /// <param name="target">The assigned member.</param>
    /// <param name="value">The assigned value symbol.</param>
    /// <param name="type">The containing type.</param>
    /// <returns>Whether this assignment establishes the tag.</returns>
    private static bool IsTagAssignment(ISymbol target, ISymbol value, INamedTypeSymbol type) =>
        PayloadType(target) is { TypeKind: TypeKind.Enum } tagType
        && IsDiscriminatorName(target.Name)
        && value is IFieldSymbol { HasConstantValue: true } enumValue
        && SymbolEqualityComparer.Default.Equals(enumValue.ContainingType, tagType)
        && SymbolEqualityComparer.Default.Equals(target.ContainingType, type);

    /// <summary>Checks that an optional payload receives a constructor parameter.</summary>
    /// <param name="target">The assigned member.</param>
    /// <param name="value">The assigned value symbol.</param>
    /// <param name="constructor">The constructor.</param>
    /// <param name="cancellationToken">The analysis cancellation token.</param>
    /// <returns>Whether this assignment establishes the payload.</returns>
    private static bool IsPayloadAssignment(ISymbol target, ISymbol value, IMethodSymbol constructor, CancellationToken cancellationToken) =>
        PayloadType(target) is { } payloadType
        && IsPayload(payloadType)
        && IsOptionalState(target, cancellationToken)
        && value is IParameterSymbol parameter
        && SymbolEqualityComparer.Default.Equals(parameter.ContainingSymbol, constructor)
        && SymbolEqualityComparer.Default.Equals(target.ContainingType, constructor.ContainingType);

    /// <summary>Gets a direct assignment to this instance and the symbol supplying its value.</summary>
    /// <param name="statement">The constructor statement.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">The analysis cancellation token.</param>
    /// <param name="target">The assigned member.</param>
    /// <param name="value">The value symbol.</param>
    /// <returns>Whether the statement is a direct assignment.</returns>
    private static bool TryGetAssignment(
        StatementSyntax statement,
        SemanticModel model,
        CancellationToken cancellationToken,
        out ISymbol? target,
        out ISymbol? value)
    {
        target = null;
        value = null;
        if (statement is not ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax assignment }
            || !assignment.IsKind(SyntaxKind.SimpleAssignmentExpression)
            || assignment.Left is not IdentifierNameSyntax and not MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax })
        {
            return false;
        }

        target = model.GetSymbolInfo(assignment.Left, cancellationToken).Symbol;
        value = model.GetSymbolInfo(assignment.Right, cancellationToken).Symbol;
        return target is not null && value is not null;
    }

    /// <summary>Counts the distinct payload types held alongside the discriminator.</summary>
    /// <param name="type">The declared type.</param>
    /// <param name="cancellationToken">The analysis cancellation token.</param>
    /// <param name="hasValueTypePayload">Whether any payload is a value type, which a union would box.</param>
    /// <returns>The number of distinct nullable or reference-typed members.</returns>
    private static int CountDistinctPayloads(INamedTypeSymbol type, CancellationToken cancellationToken, out bool hasValueTypePayload)
    {
        hasValueTypePayload = false;
        ITypeSymbol? first = null;
        var foundDistinct = false;
        foreach (var member in type.GetMembers())
        {
            var memberType = PayloadType(member);
            if (memberType is null || !IsPayload(memberType) || !IsOptionalState(member, cancellationToken))
            {
                continue;
            }

            hasValueTypePayload |= memberType.IsValueType;
            if (first is null)
            {
                first = memberType;
            }
            else if (!SymbolEqualityComparer.Default.Equals(first, memberType))
            {
                foundDistinct = true;
            }
        }

        if (foundDistinct)
        {
            return MinimumPayloads;
        }

        return first is null ? 0 : 1;
    }

    /// <summary>Gets whether a member stores an optional alternative rather than required metadata or a projection.</summary>
    /// <param name="member">The candidate state member.</param>
    /// <param name="cancellationToken">The analysis cancellation token.</param>
    /// <returns>Whether the member can represent an absent alternative.</returns>
    private static bool IsOptionalState(ISymbol member, CancellationToken cancellationToken)
    {
        if (member is IFieldSymbol field)
        {
            return !field.IsRequired;
        }

        if (member is not IPropertySymbol { IsRequired: false } property)
        {
            return false;
        }

        // A getter-only auto-property can be assigned by a constructor. A computed getter cannot store an arm.
        if (property.SetMethod is not null)
        {
            return true;
        }

        foreach (var reference in property.DeclaringSyntaxReferences)
        {
            if (reference.GetSyntax(cancellationToken) is PropertyDeclarationSyntax { ExpressionBody: null, AccessorList: { } accessors })
            {
                foreach (var accessor in accessors.Accessors)
                {
                    if (accessor.IsKind(SyntaxKind.GetAccessorDeclaration)
                        && accessor.Body is null && accessor.ExpressionBody is null)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    /// <summary>Gets the type of a member that could hold a payload, ignoring everything else.</summary>
    /// <param name="member">The type member.</param>
    /// <returns>The member's type, or <see langword="null"/> when it cannot hold state.</returns>
    private static ITypeSymbol? PayloadType(ISymbol member) => member.IsStatic || member.IsImplicitlyDeclared
        ? null
        : member switch
        {
            IFieldSymbol { IsConst: false } field => field.Type,
            IPropertySymbol { IsIndexer: false } property => property.Type,
            _ => null,
        };

    /// <summary>Gets whether a member type can be one arm of a discriminated value.</summary>
    /// <param name="type">The member type.</param>
    /// <returns><see langword="true"/> for a reference type or a nullable value type.</returns>
    private static bool IsPayload(ITypeSymbol type) =>
        type.TypeKind != TypeKind.Enum
            && ((type.IsReferenceType && type.NullableAnnotation != NullableAnnotation.NotAnnotated)
                || type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T);

    /// <summary>Gets whether a member name reads as a discriminator.</summary>
    /// <param name="name">The member name.</param>
    /// <returns><see langword="true"/> when the name ends in a discriminator word.</returns>
    private static bool IsDiscriminatorName(string name)
    {
        foreach (var suffix in DiscriminatorSuffixes)
        {
            if (name.EndsWith(suffix, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
