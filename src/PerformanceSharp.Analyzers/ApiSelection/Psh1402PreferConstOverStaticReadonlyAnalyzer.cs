// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Reports compile-time-constant values that are not declared <c>const</c> (PSH1402):
/// non-public <c>static readonly</c> fields whose initializer is a compile-time constant
/// of a const-capable type, and locals with such an initializer that are never written
/// again. A <c>const</c> folds the value into use sites instead of paying a load on every
/// use. Public and protected fields are skipped because const values bake into consuming
/// assemblies; locals written after initialization — reassigned, incremented, passed by
/// <c>ref</c>/<c>out</c>/<c>in</c>, aliased, or mutated through a capture — are skipped
/// because they cannot be const.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Psh1402PreferConstOverStaticReadonlyAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The diagnostic property key holding the explicit type that replaces <c>var</c> in the fix.</summary>
    internal const string ExplicitTypeKey = "ExplicitType";

    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(ApiSelectionRules.PreferConstOverStaticReadonly);

    /// <summary>The type declarations whose fields are checked, all at once per declaration.</summary>
    private static readonly ImmutableArray<SyntaxKind> TypeKinds = ImmutableArrays.Of(
        SyntaxKind.ClassDeclaration,
        SyntaxKind.StructDeclaration,
        SyntaxKind.RecordDeclaration,
        SyntaxKind.RecordStructDeclaration,
        SyntaxKind.InterfaceDeclaration);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterSyntaxNodeAction(AnalyzeType, TypeKinds);
        context.RegisterSyntaxNodeAction(AnalyzeLocal, SyntaxKind.LocalDeclarationStatement);
    }

    /// <summary>Gets the syntax that bounds where a local can be referenced.</summary>
    /// <param name="node">The local declaration statement.</param>
    /// <returns>The enclosing block, or the compilation unit for top-level statements.</returns>
    /// <remarks>
    /// A local declared straight into a switch section is in scope across the whole switch, so the
    /// walk climbs past the section to the enclosing block. A scope that is too wide can only find
    /// more writes, which can only silence a report; a scope that is too narrow would invent one.
    /// </remarks>
    internal static SyntaxNode? GetEnclosingScope(SyntaxNode node)
    {
        for (var current = node.Parent; current is not null; current = current.Parent)
        {
            if (current is BlockSyntax or CompilationUnitSyntax)
            {
                return current;
            }
        }

        return null;
    }

    /// <summary>Returns whether anything in the scope writes the named local after initialization.</summary>
    /// <param name="scope">The syntax that bounds the local.</param>
    /// <param name="name">The local's name.</param>
    /// <returns><see langword="true"/> as soon as one write is found.</returns>
    /// <remarks>
    /// Writes are found by name, not by symbol: a plain identifier inside the local's scope can only
    /// mean that local, because C# does not let a nested declaration shadow it, and every write to a
    /// local must spell its name. That keeps the whole check off the semantic model, and the scan
    /// covers lambda and local-function bodies, so a captured-and-mutated local is seen exactly
    /// where it is written.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsWrittenInScope(SyntaxNode scope, string name) => IsWrittenInScope(scope, name, throughMemberAccess: false);

    /// <summary>Returns the declarations of a type that a <c>static readonly</c> field of it can be used from.</summary>
    /// <param name="model">The semantic model.</param>
    /// <param name="type">The type declaration that declares the field.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>Every part of a partial type, or <see langword="default"/> when <paramref name="type"/> is the only part.</returns>
    /// <remarks>
    /// Only the containing type is scanned because the rule skips public and protected fields, and a
    /// <c>readonly</c> field cannot be written outside its type.
    /// </remarks>
    internal static ImmutableArray<SyntaxReference> GetOtherParts(SemanticModel model, TypeDeclarationSyntax type, CancellationToken cancellationToken) =>
        ModifierListHelper.Contains(type.Modifiers, SyntaxKind.PartialKeyword)
            && model.GetDeclaredSymbol(type, cancellationToken) is { } symbol
            ? symbol.DeclaringSyntaxReferences
            : default;

    /// <summary>Returns whether anything in the scope writes the named variable.</summary>
    /// <param name="scope">The syntax that bounds the variable.</param>
    /// <param name="name">The variable's name.</param>
    /// <param name="throughMemberAccess">Whether a qualified name such as <c>C.Field</c> also names the variable.</param>
    /// <returns><see langword="true"/> as soon as one write is found.</returns>
    private static bool IsWrittenInScope(SyntaxNode scope, string name, bool throughMemberAccess)
    {
        var state = new WriteScanState(name, throughMemberAccess);
        _ = DescendantTraversalHelper.VisitDescendants(
            scope,
            ref state,
            static (IdentifierNameSyntax identifier, ref WriteScanState scan) => scan.Observe(identifier));
        return state.Written;
    }

    /// <summary>Reports PSH1402 for each static readonly field of a type declaration whose initializer is a compile-time constant.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <remarks>
    /// A <c>static readonly</c> field can still be assigned in a static constructor and passed or returned by
    /// <c>ref</c>; a <c>const</c> can do neither. The fields are checked together so the type is walked once
    /// for all of them rather than once per field.
    /// </remarks>
    private static void AnalyzeType(SyntaxNodeAnalysisContext context)
    {
        var type = (TypeDeclarationSyntax)context.Node;
        var members = type.Members;
        var firstIndex = NextConstCandidate(context, members, 0, out var first);
        if (first is null)
        {
            return;
        }

        var parts = GetOtherParts(context.SemanticModel, type, context.CancellationToken);
        var secondIndex = NextConstCandidate(context, members, firstIndex + 1, out var second);
        if (second is not null)
        {
            ReportUnwrittenFields(context, type, parts, [first, second], secondIndex + 1);
            return;
        }

        // The common shape: one candidate, scanned without a name set and stopping at its first write.
        if (IsFieldWrittenInParts(type, parts, first.Identifier.ValueText, context.CancellationToken))
        {
            return;
        }

        ReportField(context, first);
    }

    /// <summary>Finds the next field from a starting member index that would compile as <c>const</c>, before its uses are checked.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="members">The type's members.</param>
    /// <param name="start">The member index to start at.</param>
    /// <param name="candidate">The candidate's declarator, or <see langword="null"/> when none is left.</param>
    /// <returns>The candidate's member index, or the member count when none is left.</returns>
    private static int NextConstCandidate(
        in SyntaxNodeAnalysisContext context,
        in SyntaxList<MemberDeclarationSyntax> members,
        int start,
        out VariableDeclaratorSyntax? candidate)
    {
        for (var i = start; i < members.Count; i++)
        {
            if (members[i] is not FieldDeclarationSyntax field || GetConstCandidate(context, field) is not { } variable)
            {
                continue;
            }

            candidate = variable;
            return i;
        }

        candidate = null;
        return members.Count;
    }

    /// <summary>Collects the remaining candidates, scans the type once for all of them, and reports the unwritten ones.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="type">The type declaration.</param>
    /// <param name="parts">Every part of a partial type, or <see langword="default"/> to scan only <paramref name="type"/>.</param>
    /// <param name="candidates">The candidates found so far.</param>
    /// <param name="next">The member index to continue collecting from.</param>
    private static void ReportUnwrittenFields(
        in SyntaxNodeAnalysisContext context,
        TypeDeclarationSyntax type,
        ImmutableArray<SyntaxReference> parts,
        List<VariableDeclaratorSyntax> candidates,
        int next)
    {
        var index = NextConstCandidate(context, type.Members, next, out var candidate);
        while (candidate is not null)
        {
            candidates.Add(candidate);
            index = NextConstCandidate(context, type.Members, index + 1, out candidate);
        }

        var unwritten = new HashSet<string>(StringComparer.Ordinal);
        foreach (var variable in candidates)
        {
            _ = unwritten.Add(variable.Identifier.ValueText);
        }

        RemoveWrittenFields(type, parts, unwritten, context.CancellationToken);
        foreach (var variable in candidates)
        {
            if (unwritten.Contains(variable.Identifier.ValueText))
            {
                ReportField(context, variable);
            }
        }
    }

    /// <summary>Returns the single declarator of a field that would compile as <c>const</c>, before its uses are checked.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="field">The field declaration.</param>
    /// <returns>The declarator, or <see langword="null"/> when the modifiers, type, or initializer rule <c>const</c> out.</returns>
    private static VariableDeclaratorSyntax? GetConstCandidate(in SyntaxNodeAnalysisContext context, FieldDeclarationSyntax field)
    {
        if (!HasConstConvertibleModifiers(field.Modifiers)
            || field.Declaration.Variables is not [var variable]
            || variable.Initializer is not { } initializer)
        {
            return null;
        }

        var fieldType = context.SemanticModel.GetTypeInfo(field.Declaration.Type, context.CancellationToken).Type;
        return fieldType is not null
            && AdmitsConst(fieldType)
            && IsConstantValue(context.SemanticModel, initializer.Value, context.CancellationToken)
            ? variable
            : null;
    }

    /// <summary>Returns whether any part of a type writes, aliases, or takes the address of the named field.</summary>
    /// <param name="type">The declaration that declares the field.</param>
    /// <param name="parts">Every part of a partial type, or <see langword="default"/> to scan only <paramref name="type"/>.</param>
    /// <param name="name">The field's name.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns><see langword="true"/> as soon as one use a <c>const</c> could not satisfy is found.</returns>
    private static bool IsFieldWrittenInParts(TypeDeclarationSyntax type, ImmutableArray<SyntaxReference> parts, string name, CancellationToken cancellationToken)
    {
        if (parts.IsDefault)
        {
            return IsWrittenInScope(type, name, throughMemberAccess: true);
        }

        foreach (var part in parts)
        {
            if (IsWrittenInScope(part.GetSyntax(cancellationToken), name, throughMemberAccess: true))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Removes from the set every field name that some part of the type writes, aliases, or takes the address of.</summary>
    /// <param name="type">The declaration that declares the fields.</param>
    /// <param name="parts">Every part of a partial type, or <see langword="default"/> to scan only <paramref name="type"/>.</param>
    /// <param name="unwritten">The candidate field names; on return, only the names nothing writes.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    private static void RemoveWrittenFields(TypeDeclarationSyntax type, ImmutableArray<SyntaxReference> parts, HashSet<string> unwritten, CancellationToken cancellationToken)
    {
        if (parts.IsDefault)
        {
            RemoveWrittenInScope(type, unwritten);
            return;
        }

        foreach (var part in parts)
        {
            RemoveWrittenInScope(part.GetSyntax(cancellationToken), unwritten);
        }
    }

    /// <summary>Removes from the set every field name written in one scope, stopping once the set is empty.</summary>
    /// <param name="scope">The syntax to scan.</param>
    /// <param name="unwritten">The field names not yet seen written.</param>
    private static void RemoveWrittenInScope(SyntaxNode scope, HashSet<string> unwritten) =>
        _ = DescendantTraversalHelper.VisitDescendants(
            scope,
            ref unwritten,
            static (IdentifierNameSyntax identifier, ref HashSet<string> pending) =>
            {
                if (pending.Contains(identifier.Identifier.ValueText)
                    && WriteScanState.IsWriteReference(WriteScanState.UseSite(identifier, throughMemberAccess: true)))
                {
                    _ = pending.Remove(identifier.Identifier.ValueText);
                }

                return pending.Count > 0;
            });

    /// <summary>Returns whether an initializer is a compile-time constant.</summary>
    /// <param name="model">The semantic model.</param>
    /// <param name="value">The initializer expression.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the value folds at compile time.</returns>
    /// <remarks>
    /// A literal is constant whenever its declaration compiles, so the semantic model, which boxes every numeric
    /// constant it returns, is only asked about other shapes.
    /// </remarks>
    private static bool IsConstantValue(SemanticModel model, ExpressionSyntax value, CancellationToken cancellationToken) =>
        value is LiteralExpressionSyntax || model.GetConstantValue(value, cancellationToken).HasValue;

    /// <summary>Reports PSH1402 for a field declarator.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="variable">The field's declarator.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ReportField(in SyntaxNodeAnalysisContext context, VariableDeclaratorSyntax variable) =>
        context.ReportDiagnostic(DiagnosticHelper.Create(
            ApiSelectionRules.PreferConstOverStaticReadonly,
            variable.SyntaxTree,
            variable.Identifier.Span,
            variable.Identifier.ValueText));

    /// <summary>Reports PSH1402 for a local whose initializer is a compile-time constant and that is never written again.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    private static void AnalyzeLocal(SyntaxNodeAnalysisContext context)
    {
        var local = (LocalDeclarationStatementSyntax)context.Node;
        if (local.IsConst
            || !local.UsingKeyword.IsKind(SyntaxKind.None)
            || local.Declaration.Type is RefTypeSyntax
            || local.Declaration.Variables is not [var variable]
            || variable.Initializer is not { } initializer
            || IsNeverConstant(initializer.Value))
        {
            return;
        }

        var localType = context.SemanticModel.GetTypeInfo(local.Declaration.Type, context.CancellationToken).Type;
        if (localType is null || !AllowsConstLocal(context, localType, initializer, local, variable))
        {
            return;
        }

        ReportLocal(context, local, variable, localType);
    }

    /// <summary>Returns whether the local's type, initializer, and later uses all allow <c>const</c>.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="localType">The local's declared or inferred type.</param>
    /// <param name="initializer">The local's initializer.</param>
    /// <param name="local">The local declaration statement.</param>
    /// <param name="variable">The single declarator.</param>
    /// <returns><see langword="true"/> when the type admits const, the value folds, and nothing writes the local.</returns>
    private static bool AllowsConstLocal(
        in SyntaxNodeAnalysisContext context,
        ITypeSymbol localType,
        EqualsValueClauseSyntax initializer,
        LocalDeclarationStatementSyntax local,
        VariableDeclaratorSyntax variable) =>
        AdmitsConst(localType)
            && context.SemanticModel.GetConstantValue(initializer.Value, context.CancellationToken).HasValue
            && GetEnclosingScope(local) is { } scope
            && !IsWrittenInScope(scope, variable.Identifier.ValueText)
            && ConstLocalUsageSafety.IsSafe(scope, variable.Identifier.ValueText, context.SemanticModel, context.CancellationToken);

    /// <summary>Reports the local, carrying the explicit type spelling when the declaration used <c>var</c>.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="local">The local declaration statement.</param>
    /// <param name="variable">The single declarator.</param>
    /// <param name="localType">The local's declared or inferred type.</param>
    private static void ReportLocal(
        in SyntaxNodeAnalysisContext context,
        LocalDeclarationStatementSyntax local,
        VariableDeclaratorSyntax variable,
        ITypeSymbol localType)
    {
        var typeSyntax = local.Declaration.Type;
        if (typeSyntax.IsVar)
        {
            var properties = ImmutableDictionary<string, string?>.Empty.Add(
                ExplicitTypeKey,
                localType.ToMinimalDisplayString(context.SemanticModel, typeSyntax.SpanStart));
            context.ReportDiagnostic(DiagnosticHelper.Create(
                ApiSelectionRules.PreferConstOverStaticReadonly,
                variable.SyntaxTree,
                variable.Identifier.Span,
                properties,
                variable.Identifier.ValueText));
            return;
        }

        context.ReportDiagnostic(DiagnosticHelper.Create(
            ApiSelectionRules.PreferConstOverStaticReadonly,
            variable.SyntaxTree,
            variable.Identifier.Span,
            variable.Identifier.ValueText));
    }

    /// <summary>Returns whether an initializer's shape can never be a compile-time constant.</summary>
    /// <param name="value">The initializer expression.</param>
    /// <returns><see langword="true"/> for creations, element accesses, awaits, and non-<c>nameof</c> invocations.</returns>
    /// <remarks>
    /// A syntax-only prepass that skips semantic binding for the initializer shapes that dominate
    /// real code and can never fold. It only rejects; every other shape is still verified with
    /// <see cref="SemanticModel.GetConstantValue(SyntaxNode, CancellationToken)"/>.
    /// </remarks>
    private static bool IsNeverConstant(ExpressionSyntax value) =>
        value switch
        {
            BaseObjectCreationExpressionSyntax
                or ArrayCreationExpressionSyntax
                or ImplicitArrayCreationExpressionSyntax
                or CollectionExpressionSyntax or ElementAccessExpressionSyntax or AwaitExpressionSyntax => true,
            InvocationExpressionSyntax invocation => invocation.Expression is not IdentifierNameSyntax { Identifier.ValueText: "nameof" },
            _ => false,
        };

    /// <summary>Returns whether a modifier list is <c>static readonly</c> without public exposure.</summary>
    /// <param name="modifiers">The modifier list to inspect.</param>
    /// <returns><see langword="true"/> when both <c>static</c> and <c>readonly</c> are present and neither <c>public</c> nor <c>protected</c> is.</returns>
    private static bool HasConstConvertibleModifiers(in SyntaxTokenList modifiers)
    {
        var hasStatic = false;
        var hasReadonly = false;
        for (var i = 0; i < modifiers.Count; i++)
        {
            switch (modifiers[i].Kind())
            {
                case SyntaxKind.StaticKeyword:
                    {
                        hasStatic = true;
                        break;
                    }

                case SyntaxKind.ReadOnlyKeyword:
                    {
                        hasReadonly = true;
                        break;
                    }

                case SyntaxKind.PublicKeyword or SyntaxKind.ProtectedKeyword:
                    return false;
                default:
                    break;
            }
        }

        return hasStatic && hasReadonly;
    }

    /// <summary>Returns whether a type can be declared <c>const</c>.</summary>
    /// <param name="type">The field or local type to inspect.</param>
    /// <returns><see langword="true"/> for enum types and the const-capable special types.</returns>
    /// <remarks>
    /// <see cref="SpecialType.System_Boolean"/> through <see cref="SpecialType.System_String"/> is a
    /// contiguous run covering exactly the const-capable primitives: bool, char, the integral types,
    /// decimal, float, double, and string.
    /// </remarks>
    private static bool AdmitsConst(ITypeSymbol type) =>
        type.TypeKind == TypeKind.Enum
            || type.SpecialType is >= SpecialType.System_Boolean and <= SpecialType.System_String;

    /// <summary>Tracks whether one named variable has been written, and stops the walk as soon as it has.</summary>
    /// <remarks>
    /// Mutable state passed by <c>ref</c> through one walk: it is never compared, never a key, and declares no
    /// equality members, since a hash taken over state the walk still changes would not survive the walk.
    /// </remarks>
    private struct WriteScanState
    {
        /// <summary>The variable's name.</summary>
        private readonly string _name;

        /// <summary>Whether a qualified name such as <c>C.Field</c> also names the variable.</summary>
        private readonly bool _throughMemberAccess;

        /// <summary>Initializes a new instance of the <see cref="WriteScanState"/> struct.</summary>
        /// <param name="name">The variable's name.</param>
        /// <param name="throughMemberAccess">Whether a qualified name such as <c>C.Field</c> also names the variable.</param>
        public WriteScanState(string name, bool throughMemberAccess)
        {
            _name = name;
            _throughMemberAccess = throughMemberAccess;
            Written = false;
        }

        /// <summary>Gets a value indicating whether a write has been seen.</summary>
        public bool Written { get; private set; }

        /// <summary>Observes one identifier and returns whether scanning should continue.</summary>
        /// <param name="identifier">The identifier.</param>
        /// <returns><see langword="false"/> once a write has been seen.</returns>
        public bool Observe(IdentifierNameSyntax identifier)
        {
            if (identifier.Identifier.ValueText == _name && IsWriteReference(UseSite(identifier, _throughMemberAccess)))
            {
                Written = true;
            }

            return !Written;
        }

        /// <summary>Returns the expression whose parent decides how the variable is used.</summary>
        /// <param name="identifier">The identifier naming the variable.</param>
        /// <param name="throughMemberAccess">Whether a qualified name such as <c>C.Field</c> also names the variable.</param>
        /// <returns>The member access when the identifier is its name and fields are scanned, otherwise the identifier.</returns>
        /// <remarks>
        /// For a local, the name of a member access (<c>this.x = 1</c>) is a member write, never a local write, so the
        /// identifier itself is classified and falls through to the read default.
        /// </remarks>
        internal static ExpressionSyntax UseSite(IdentifierNameSyntax identifier, bool throughMemberAccess) =>
            throughMemberAccess && identifier.Parent is MemberAccessExpressionSyntax access && access.Name == identifier
                ? access
                : identifier;

        /// <summary>Returns whether an expression writes, aliases, or takes the address of the variable it names.</summary>
        /// <param name="identifier">The expression naming the variable.</param>
        /// <returns><see langword="true"/> for any use a <c>const</c> could not satisfy.</returns>
        internal static bool IsWriteReference(ExpressionSyntax identifier) =>
            identifier.Parent switch
            {
                AssignmentExpressionSyntax assignment => assignment.Left == identifier,
                PostfixUnaryExpressionSyntax postfix => postfix.IsKind(SyntaxKind.PostIncrementExpression) || postfix.IsKind(SyntaxKind.PostDecrementExpression),
                PrefixUnaryExpressionSyntax prefix => IsMutatingPrefix(prefix),
                ArgumentSyntax argument => !argument.RefKindKeyword.IsKind(SyntaxKind.None) || IsDeconstructionTarget(argument),
                RefExpressionSyntax or MakeRefExpressionSyntax => true,
                _ => false,
            };

        /// <summary>Returns whether a prefix operator writes or takes the address of its operand.</summary>
        /// <param name="prefix">The prefix expression to classify.</param>
        /// <returns><see langword="true"/> for pre-increment, pre-decrement, and address-of.</returns>
        private static bool IsMutatingPrefix(PrefixUnaryExpressionSyntax prefix) =>
            prefix.IsKind(SyntaxKind.PreIncrementExpression)
                || prefix.IsKind(SyntaxKind.PreDecrementExpression)
                || prefix.IsKind(SyntaxKind.AddressOfExpression);

        /// <summary>Returns whether a tuple argument sits on the left of a deconstruction assignment.</summary>
        /// <param name="argument">The tuple argument holding the identifier.</param>
        /// <returns><see langword="true"/> when the enclosing tuple — however deeply nested — is a deconstruction target.</returns>
        private static bool IsDeconstructionTarget(ArgumentSyntax argument)
        {
            SyntaxNode node = argument;
            while (node.Parent is TupleExpressionSyntax tuple)
            {
                if (tuple.Parent is AssignmentExpressionSyntax assignment && assignment.Left == tuple)
                {
                    return true;
                }

                if (tuple.Parent is not ArgumentSyntax outer)
                {
                    return false;
                }

                node = outer;
            }

            return false;
        }
    }
}
