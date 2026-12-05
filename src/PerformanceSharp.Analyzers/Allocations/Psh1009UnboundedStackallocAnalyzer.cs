// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Flags <c>stackalloc</c> expressions whose length is neither a compile-time constant nor
/// visibly bounded by one (PSH1009). Recognized bounds keep the rule false-positive-averse: a
/// constant or const/static-readonly-field length, a source-declared static getter that only returns
/// a constant, a <c>Math.Min</c>/<c>Math.Clamp</c> length, a
/// surrounding conditional expression whose condition compares against a constant, or an
/// enclosing <c>if</c> whose condition does. Anything that looks bounded is trusted; only a raw
/// data-driven length with no constant in sight is reported.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Psh1009UnboundedStackallocAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(AllocationRules.UnboundedStackalloc);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(AnalyzeStackalloc, SyntaxKind.StackAllocArrayCreationExpression);
    }

    /// <summary>Reports PSH1009 for a stackalloc whose length is data-driven with no constant bound in sight.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    private static void AnalyzeStackalloc(SyntaxNodeAnalysisContext context)
    {
        var stackallocExpression = (StackAllocArrayCreationExpressionSyntax)context.Node;
        if (stackallocExpression.Type is not ArrayTypeSyntax arrayType
            || arrayType.RankSpecifiers.Count == 0
            || arrayType.RankSpecifiers[0].Sizes.Count != 1
            || arrayType.RankSpecifiers[0].Sizes[0] is OmittedArraySizeExpressionSyntax)
        {
            return;
        }

        var size = arrayType.RankSpecifiers[0].Sizes[0];
        if (IsBoundedSize(context, size) || IsGuarded(context, stackallocExpression))
        {
            return;
        }

        context.ReportDiagnostic(DiagnosticHelper.Create(
            AllocationRules.UnboundedStackalloc,
            stackallocExpression.SyntaxTree,
            stackallocExpression.Span));
    }

    /// <summary>Returns whether the length expression itself carries a bound.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="size">The length expression.</param>
    /// <returns><see langword="true"/> for constants, const or static readonly fields, and Min/Clamp results.</returns>
    private static bool IsBoundedSize(in SyntaxNodeAnalysisContext context, ExpressionSyntax size)
    {
        if (context.SemanticModel.GetConstantValue(size, context.CancellationToken).HasValue)
        {
            return true;
        }

        if (size is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax sizeCall }
            && sizeCall.Name.Identifier.ValueText is "Min" or "Clamp")
        {
            return true;
        }

        return context.SemanticModel.GetSymbolInfo(size, context.CancellationToken).Symbol switch
        {
            IFieldSymbol { IsStatic: true, IsReadOnly: true } => true,
            IPropertySymbol property => IsConstantReturningStaticGetter(context, property),
            _ => false,
        };
    }

    /// <summary>Returns whether a property is a source-declared static getter that only returns a compile-time constant.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="property">The property the length reads.</param>
    /// <returns><see langword="true"/> when the getter can only ever return one constant value.</returns>
    private static bool IsConstantReturningStaticGetter(in SyntaxNodeAnalysisContext context, IPropertySymbol property)
    {
        // A virtual, abstract or extern getter can be replaced or implemented elsewhere, so only a
        // plain static getter with no setter is pinned to the value its own body returns.
        if (property is not { IsStatic: true, IsVirtual: false, IsAbstract: false, IsOverride: false, IsExtern: false, IsIndexer: false, SetMethod: null, GetMethod: not null }
            || property.DeclaringSyntaxReferences.Length != 1
            || property.DeclaringSyntaxReferences[0].GetSyntax(context.CancellationToken) is not PropertyDeclarationSyntax declaration
            || GetSingleReturnedExpression(declaration) is not { } returned)
        {
            return false;
        }

        return IsConstantExpression(returned, property.ContainingType);
    }

    /// <summary>Returns whether an expression in another member's body is built only from constants.</summary>
    /// <param name="expression">The returned expression.</param>
    /// <param name="declaringType">The type declaring the getter, used to resolve bare const field names.</param>
    /// <returns><see langword="true"/> for literals, <c>sizeof</c>, const fields, and arithmetic over them.</returns>
    /// <remarks>
    /// The getter may live in another syntax tree, which this callback's semantic model cannot bind, so the
    /// check is structural and deliberately narrow: anything it does not recognize counts as not constant.
    /// </remarks>
    private static bool IsConstantExpression(ExpressionSyntax expression, INamedTypeSymbol declaringType) =>
        expression switch
        {
            LiteralExpressionSyntax { RawKind: (int)SyntaxKind.NumericLiteralExpression } or SizeOfExpressionSyntax { Type: PredefinedTypeSyntax } => true,
            ParenthesizedExpressionSyntax parenthesized => IsConstantExpression(parenthesized.Expression, declaringType),
            PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression or (int)SyntaxKind.UnaryPlusExpression } unary
                => IsConstantExpression(unary.Operand, declaringType),
            BinaryExpressionSyntax binary when IsConstantArithmeticKind(binary.Kind())
                => IsConstantExpression(binary.Left, declaringType) && IsConstantExpression(binary.Right, declaringType),
            IdentifierNameSyntax identifier => NamesConstField(identifier.Identifier.ValueText, declaringType),
            _ => false,
        };

    /// <summary>Returns whether a binary operator kind keeps two constant operands constant.</summary>
    /// <param name="kind">The syntax kind to classify.</param>
    /// <returns><see langword="true"/> for the arithmetic and shift operators.</returns>
    private static bool IsConstantArithmeticKind(SyntaxKind kind) =>
        kind is SyntaxKind.AddExpression
            or SyntaxKind.SubtractExpression
            or SyntaxKind.MultiplyExpression
            or SyntaxKind.DivideExpression
            or SyntaxKind.LeftShiftExpression;

    /// <summary>Returns whether a bare name resolves to a const field of the declaring type, its bases, or its containing types.</summary>
    /// <param name="name">The identifier text.</param>
    /// <param name="declaringType">The type declaring the getter.</param>
    /// <returns><see langword="true"/> when the first member found with that name is a const field.</returns>
    private static bool NamesConstField(string name, INamedTypeSymbol declaringType)
    {
        for (var outer = declaringType; outer is not null; outer = outer.ContainingType)
        {
            for (var type = outer; type is not null; type = type.BaseType)
            {
                var members = type.GetMembers(name);
                if (!members.IsEmpty)
                {
                    return members[0] is IFieldSymbol { IsConst: true };
                }
            }
        }

        return false;
    }

    /// <summary>Returns the one expression a getter-only property declaration returns, if its body is that simple.</summary>
    /// <param name="declaration">The property declaration.</param>
    /// <returns>The returned expression, or <see langword="null"/> for any other getter shape.</returns>
    private static ExpressionSyntax? GetSingleReturnedExpression(PropertyDeclarationSyntax declaration)
    {
        if (declaration.ExpressionBody is { } propertyBody)
        {
            return propertyBody.Expression;
        }

        // The caller admits only a getter-only property, so without an expression body its one accessor is the getter.
        var getter = declaration.AccessorList!.Accessors[0];
        if (getter.ExpressionBody is { } getterBody)
        {
            return getterBody.Expression;
        }

        return getter.Body is { Statements.Count: 1 } body && body.Statements[0] is ReturnStatementSyntax { Expression: { } returned }
            ? returned
            : null;
    }

    /// <summary>Returns whether a surrounding conditional or if statement compares against a constant.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="stackallocExpression">The stackalloc expression.</param>
    /// <returns><see langword="true"/> when a constant guard encloses the stackalloc.</returns>
    private static bool IsGuarded(in SyntaxNodeAnalysisContext context, StackAllocArrayCreationExpressionSyntax stackallocExpression)
    {
        for (SyntaxNode? current = stackallocExpression; current is not null; current = current.Parent)
        {
            switch (current.Parent)
            {
                case ConditionalExpressionSyntax conditional when conditional.Condition != current
                    && ConditionComparesConstant(context, conditional.Condition):
                    return true;
                case IfStatementSyntax ifStatement when ifStatement.Condition != current
                    && ConditionComparesConstant(context, ifStatement.Condition):
                    return true;
                case MemberDeclarationSyntax or AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax:
                    return false;
                default:
                    continue;
            }
        }

        return false;
    }

    /// <summary>Returns whether a condition contains a comparison against a compile-time constant.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="condition">The condition to inspect.</param>
    /// <returns><see langword="true"/> when a constant relational comparison or relational pattern is found.</returns>
    private static bool ConditionComparesConstant(in SyntaxNodeAnalysisContext context, ExpressionSyntax condition) =>
        condition switch
        {
            BinaryExpressionSyntax binary when binary.Kind() is SyntaxKind.LogicalAndExpression or SyntaxKind.LogicalOrExpression
                => ConditionComparesConstant(context, binary.Left) || ConditionComparesConstant(context, binary.Right),
            BinaryExpressionSyntax binary when IsComparisonKind(binary.Kind())
                => context.SemanticModel.GetConstantValue(binary.Left, context.CancellationToken).HasValue
                    || context.SemanticModel.GetConstantValue(binary.Right, context.CancellationToken).HasValue,
            IsPatternExpressionSyntax pattern => PatternHasRelationalConstant(pattern.Pattern),
            ParenthesizedExpressionSyntax parenthesized => ConditionComparesConstant(context, parenthesized.Expression),
            PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalNotExpression } negation
                => ConditionComparesConstant(context, negation.Operand),
            _ => false,
        };

    /// <summary>Returns whether a syntax kind is a relational or equality comparison.</summary>
    /// <param name="kind">The syntax kind to classify.</param>
    /// <returns><see langword="true"/> for the comparison operators a guard can use.</returns>
    private static bool IsComparisonKind(SyntaxKind kind) =>
        kind is SyntaxKind.LessThanExpression
            or SyntaxKind.LessThanOrEqualExpression
            or SyntaxKind.GreaterThanExpression
            or SyntaxKind.GreaterThanOrEqualExpression
            or SyntaxKind.EqualsExpression;

    /// <summary>Returns whether a pattern contains a relational or constant sub-pattern.</summary>
    /// <param name="pattern">The pattern to inspect.</param>
    /// <returns><see langword="true"/> when a bounding pattern is found.</returns>
    private static bool PatternHasRelationalConstant(PatternSyntax pattern) =>
        pattern switch
        {
            RelationalPatternSyntax or ConstantPatternSyntax => true,
            BinaryPatternSyntax binary => PatternHasRelationalConstant(binary.Left) || PatternHasRelationalConstant(binary.Right),
            UnaryPatternSyntax unary => PatternHasRelationalConstant(unary.Pattern),
            ParenthesizedPatternSyntax parenthesized => PatternHasRelationalConstant(parenthesized.Pattern),
            _ => false,
        };
}
