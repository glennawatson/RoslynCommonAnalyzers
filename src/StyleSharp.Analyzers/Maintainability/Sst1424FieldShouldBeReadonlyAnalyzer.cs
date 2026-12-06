// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers;

/// <summary>Reports private instance fields that are assigned only during construction (SST1424).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst1424FieldShouldBeReadonlyAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(MaintainabilityRules.FieldShouldBeReadonly);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.FieldDeclaration);
    }

    /// <summary>Reports a candidate whose variables have no writes outside constructors.</summary>
    /// <param name="context">The syntax node context.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var declaration = (FieldDeclarationSyntax)context.Node;
        if (!IsCandidate(declaration)
            || declaration.Parent is not TypeDeclarationSyntax type
            || ModifierListHelper.Contains(type.Modifiers, SyntaxKind.PartialKeyword))
        {
            return;
        }

        for (var i = 0; i < declaration.Declaration.Variables.Count; i++)
        {
            var variable = declaration.Declaration.Variables[i];

            // The element field of an [InlineArray] struct is written through the indexer and its Span conversion.
            if (context.SemanticModel.GetDeclaredSymbol(variable, context.CancellationToken) is not IFieldSymbol field
                || (InlineArrayElementField.CouldBeInlineArray(type) && InlineArrayElementField.Is(field))
                || HasWriteOutsideConstructor(context.SemanticModel, type, field, context.CancellationToken))
            {
                return;
            }
        }

        var first = declaration.Declaration.Variables[0];
        context.ReportDiagnostic(Diagnostic.Create(MaintainabilityRules.FieldShouldBeReadonly, first.Identifier.GetLocation(), first.Identifier.ValueText));
    }

    /// <summary>Returns whether a field declaration is eligible for readonly analysis.</summary>
    /// <param name="declaration">The field declaration.</param>
    /// <returns><see langword="true"/> when eligible.</returns>
    private static bool IsCandidate(FieldDeclarationSyntax declaration) =>
        ModifierListHelper.Contains(declaration.Modifiers, SyntaxKind.PrivateKeyword)
        && !ModifierListHelper.Contains(declaration.Modifiers, SyntaxKind.StaticKeyword)
        && !ModifierListHelper.Contains(declaration.Modifiers, SyntaxKind.ReadOnlyKeyword)
        && !ModifierListHelper.Contains(declaration.Modifiers, SyntaxKind.ConstKeyword)
        && !ModifierListHelper.Contains(declaration.Modifiers, SyntaxKind.VolatileKeyword);

    /// <summary>Returns whether a field is written outside an instance constructor.</summary>
    /// <param name="model">The semantic model.</param>
    /// <param name="type">The containing type.</param>
    /// <param name="field">The field symbol.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns><see langword="true"/> when an invalid write exists.</returns>
    private static bool HasWriteOutsideConstructor(
        SemanticModel model,
        TypeDeclarationSyntax type,
        IFieldSymbol field,
        CancellationToken cancellationToken)
    {
        // A non-readonly struct field can be mutated in place through a non-readonly member; making it
        // 'readonly' would run that member against a defensive copy and silently drop the mutation.
        var mutableStruct = field.Type is INamedTypeSymbol { TypeKind: TypeKind.Struct, IsReadOnly: false, SpecialType: SpecialType.None };

        // An inline array field converts to a writable Span<T> only while it is writable, so every use may be a write.
        var inlineArray = mutableStruct && InlineArrayElementField.IsInlineArrayType(field.Type);

        var references = FieldReferenceAnalysis.FieldNameReferences(type, field.Name);
        for (var i = 0; i < references.Count; i++)
        {
            if (IsDisqualifyingUseOutsideConstructor(references[i], model, type, field, mutableStruct, inlineArray, cancellationToken))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether an identifier writes to (or mutates) the field outside an allowed instance constructor.</summary>
    /// <param name="identifier">The identifier to inspect.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="type">The containing type.</param>
    /// <param name="field">The field symbol.</param>
    /// <param name="mutableStruct">Whether the field is a non-readonly struct that can be mutated in place.</param>
    /// <param name="inlineArray">Whether the field is an inline array, whose every use may write through a span.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the identifier disqualifies the field from a readonly suggestion.</returns>
    private static bool IsDisqualifyingUseOutsideConstructor(
        IdentifierNameSyntax identifier,
        SemanticModel model,
        TypeDeclarationSyntax type,
        IFieldSymbol field,
        bool mutableStruct,
        bool inlineArray,
        CancellationToken cancellationToken)
    {
        if (identifier.Identifier.ValueText != field.Name || !IsOutsideInstanceConstructor(identifier, type))
        {
            return false;
        }

        // A plain read of an ordinary field cannot stop it being readonly, so only a use that could write is resolved.
        var write = FieldReferenceAnalysis.IsWrite(identifier);
        var receiver = mutableStruct && IsAccessReceiver(identifier);
        return (write || inlineArray || receiver)
            && RefersToField(identifier, model, field, cancellationToken)
            && (write || inlineArray || MutatesReceiver(identifier, model, cancellationToken));
    }

    /// <summary>Returns whether an identifier is the receiver of a member or element access.</summary>
    /// <param name="identifier">The identifier to inspect.</param>
    /// <returns><see langword="true"/> for <c>x.Member</c> or <c>x[i]</c> where the identifier is <c>x</c>.</returns>
    private static bool IsAccessReceiver(IdentifierNameSyntax identifier) =>
        (identifier.Parent is MemberAccessExpressionSyntax { Expression: var memberReceiver } && memberReceiver == identifier)
            || (identifier.Parent is ElementAccessExpressionSyntax { Expression: var elementReceiver } && elementReceiver == identifier);

    /// <summary>Returns whether an identifier refers to the field.</summary>
    /// <param name="identifier">The identifier with the field's name.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="field">The field symbol.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the identifier names the field.</returns>
    /// <remarks>
    /// A simple name means whatever name lookup finds at its position, and lookup reads the scope without binding the
    /// statement around it. A name after a dot depends on the receiver, so only that form is bound.
    /// </remarks>
    private static bool RefersToField(IdentifierNameSyntax identifier, SemanticModel model, IFieldSymbol field, CancellationToken cancellationToken)
    {
        if (identifier.Parent is MemberAccessExpressionSyntax { Name: var name } && name == identifier)
        {
            return SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(identifier, cancellationToken).Symbol, field);
        }

        foreach (var found in model.LookupSymbols(identifier.SpanStart, name: field.Name))
        {
            if (SymbolEqualityComparer.Default.Equals(found, field))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether an identifier lies outside an instance constructor of the field's own type.</summary>
    /// <param name="identifier">The identifier to inspect.</param>
    /// <param name="type">The containing type.</param>
    /// <returns><see langword="true"/> when the identifier is not in a direct constructor body of <paramref name="type"/>.</returns>
    private static bool IsOutsideInstanceConstructor(IdentifierNameSyntax identifier, TypeDeclarationSyntax type) =>
        identifier.FirstAncestorOrSelf<AnonymousFunctionExpressionSyntax>() is not null
            || identifier.FirstAncestorOrSelf<LocalFunctionStatementSyntax>() is not null
            || identifier.FirstAncestorOrSelf<ConstructorDeclarationSyntax>() is not { } constructor
            || constructor.Parent != type;

    /// <summary>Returns whether a field identifier is the receiver of a member or element access that mutates it.</summary>
    /// <param name="identifier">The field identifier (potential receiver).</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the access is not provably non-mutating.</returns>
    /// <remarks>
    /// Only called once <see cref="IsAccessReceiver"/> has matched, so the parent is the member or element access
    /// the identifier is the receiver of.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool MutatesReceiver(IdentifierNameSyntax identifier, SemanticModel model, CancellationToken cancellationToken) =>
        AccessMutatesReceiver((ExpressionSyntax)identifier.Parent!, model, cancellationToken);

    /// <summary>Returns whether an access on the struct receiver invokes a member that is not provably readonly.</summary>
    /// <param name="access">The member or element access whose receiver is the field.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the accessed member can mutate the struct.</returns>
    private static bool AccessMutatesReceiver(ExpressionSyntax access, SemanticModel model, CancellationToken cancellationToken) =>
        model.GetSymbolInfo(access, cancellationToken).Symbol switch
        {
            // A non-readonly instance method writes through 'this'; a readonly one cannot.
            IMethodSymbol method => !method.IsReadOnly,

            // Writing a property/indexer uses the setter (always mutating); reading uses the getter.
            IPropertySymbol property => IsWritePosition(access)
                ? property.SetMethod is not { IsReadOnly: true }
                : property.GetMethod is not { IsReadOnly: true },

            // Reading a nested field is harmless; assigning one mutates the struct.
            IFieldSymbol => IsWritePosition(access),

            // Unresolved or other member kinds (events, etc.) are treated conservatively as mutating.
            _ => true
        };

    /// <summary>Returns whether an expression occupies an assignment, increment, decrement, or ref/out position.</summary>
    /// <param name="expression">The expression to classify.</param>
    /// <returns><see langword="true"/> when the expression is written rather than read.</returns>
    private static bool IsWritePosition(ExpressionSyntax expression) =>
        expression.Parent switch
        {
            AssignmentExpressionSyntax assignment when assignment.Left == expression => true,
            PrefixUnaryExpressionSyntax prefix => prefix.IsKind(SyntaxKind.PreIncrementExpression) || prefix.IsKind(SyntaxKind.PreDecrementExpression),
            ArgumentSyntax { Parent: TupleExpressionSyntax } => FieldReferenceAnalysis.IsDeconstructionTarget(expression),
            _ => expression.Parent is PostfixUnaryExpressionSyntax or ArgumentSyntax { RefOrOutKeyword.RawKind: not 0 }
        };
}
