// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Operations;

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Flags <c>stackalloc</c> expressions whose length is neither a compile-time constant nor
/// visibly bounded by one (PSH1009). Recognized bounds keep the rule false-positive-averse: a
/// constant or const/static-readonly-field length, a source-declared static getter that only returns
/// a constant, a <c>Math.Min</c> length with a bounded operand, a <c>Math.Clamp</c> length with a bounded upper limit, a
/// surrounding conditional expression whose condition compares against a constant, an
/// enclosing <c>if</c> whose condition does, or an earlier <c>if</c> in an enclosing block that
/// cannot fall through and is taken whenever the same length is above a constant. Anything that looks bounded is trusted; only a raw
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
        if (IsBoundedSize(context, size) || IsGuarded(context, stackallocExpression, size))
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
    /// <returns><see langword="true"/> for constants, const or static readonly fields, and Min/Clamp results capped by one of those.</returns>
    private static bool IsBoundedSize(in SyntaxNodeAnalysisContext context, ExpressionSyntax size)
    {
        if (context.SemanticModel.GetConstantValue(size, context.CancellationToken).HasValue)
        {
            return true;
        }

        return size is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Min" or "Clamp" } } invocation
            ? IsConstantCappedMinOrClamp(context, invocation)
            : context.SemanticModel.GetSymbolInfo(size, context.CancellationToken).Symbol switch
            {
                IFieldSymbol { IsStatic: true, IsReadOnly: true } => true,
                IPropertySymbol property => IsConstantReturningStaticGetter(context, property),
                _ => false,
            };
    }

    /// <summary>Returns whether a <c>Min</c> or <c>Clamp</c> call caps its result at a bounded value.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="invocation">The call that computes the length.</param>
    /// <returns>
    /// <see langword="true"/> for <c>Math.Min</c> or an integer type's <c>Min</c> with a bounded operand, and for
    /// <c>Math.Clamp</c> or an integer type's <c>Clamp</c> with a bounded upper limit.
    /// </returns>
    private static bool IsConstantCappedMinOrClamp(in SyntaxNodeAnalysisContext context, InvocationExpressionSyntax invocation)
    {
        if (context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol is not IMethodSymbol { IsStatic: true } method
            || !IsMathOrIntegerType(method.ContainingType))
        {
            return false;
        }

        // The call's syntax already named Min or Clamp, so the bound method is one of the two. These types only
        // declare Min(a, b) and Clamp(value, min, max).
        var parameters = method.Parameters;
        return method.Name == "Min"
            ? IsBoundedArgument(context, invocation.ArgumentList, parameters[0]) || IsBoundedArgument(context, invocation.ArgumentList, parameters[1])
            : IsBoundedArgument(context, invocation.ArgumentList, parameters[2]);
    }

    /// <summary>Returns whether the argument passed for one parameter is itself a bounded length.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="arguments">The call's arguments.</param>
    /// <param name="parameter">The parameter whose argument to check.</param>
    /// <returns><see langword="true"/> when that argument is bounded as a length would be.</returns>
    private static bool IsBoundedArgument(in SyntaxNodeAnalysisContext context, ArgumentListSyntax arguments, IParameterSymbol parameter)
    {
        // The call bound to a method with no optional parameters, so every parameter has exactly one argument.
        var list = arguments.Arguments;
        var i = 0;
        while (!IsArgumentFor(list[i], i, parameter))
        {
            i++;
        }

        return IsBoundedSize(context, list[i].Expression);
    }

    /// <summary>Returns whether an argument is the one passed for a parameter.</summary>
    /// <param name="argument">The argument.</param>
    /// <param name="position">The argument's position in the call.</param>
    /// <param name="parameter">The parameter.</param>
    /// <returns><see langword="true"/> for a named argument with the parameter's name, or an unnamed one at its position.</returns>
    private static bool IsArgumentFor(ArgumentSyntax argument, int position, IParameterSymbol parameter) =>
        argument.NameColon is { } nameColon
            ? nameColon.Name.Identifier.ValueText == parameter.Name
            : position == parameter.Ordinal;

    /// <summary>Returns whether a type is <c>System.Math</c> or a built-in integer type, whose <c>Min</c> and <c>Clamp</c> keep their usual meaning.</summary>
    /// <param name="type">The type declaring the called method.</param>
    /// <returns><see langword="true"/> for <c>System.Math</c> and the built-in integer types.</returns>
    private static bool IsMathOrIntegerType(INamedTypeSymbol type) =>
        type.SpecialType is >= SpecialType.System_SByte and <= SpecialType.System_UInt64
            || type is { Name: "Math", ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true } };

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

    /// <summary>Returns whether a surrounding conditional or if statement, or a preceding early exit, bounds the stackalloc.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="stackallocExpression">The stackalloc expression.</param>
    /// <param name="size">The length expression.</param>
    /// <returns><see langword="true"/> when a constant guard encloses or precedes the stackalloc.</returns>
    private static bool IsGuarded(in SyntaxNodeAnalysisContext context, StackAllocArrayCreationExpressionSyntax stackallocExpression, ExpressionSyntax size)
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
                case BlockSyntax block when HasPrecedingUpperBoundExit(context, block, current, size):
                    return true;
                case MemberDeclarationSyntax or AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax:
                    return false;
                default:
                    continue;
            }
        }

        return false;
    }

    /// <summary>Returns whether an earlier statement in the block leaves when the length is above a constant.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="block">The block holding the statement that contains the stackalloc.</param>
    /// <param name="statement">The statement that contains the stackalloc.</param>
    /// <param name="size">The length expression.</param>
    /// <returns><see langword="true"/> for a preceding <c>if (size &gt; C) return;</c> shaped guard.</returns>
    private static bool HasPrecedingUpperBoundExit(in SyntaxNodeAnalysisContext context, BlockSyntax block, SyntaxNode statement, ExpressionSyntax size)
    {
        if (statement is LabeledStatementSyntax)
        {
            return false;
        }

        var statements = block.Statements;

        // The ancestor immediately below a block is one of its statements.
        for (var index = statements.IndexOf((StatementSyntax)statement) - 1; index >= 0; index--)
        {
            // A jump can reach this label without going through any guard before it.
            if (statements[index] is LabeledStatementSyntax)
            {
                return false;
            }

            // Only a branch that cannot fall through keeps oversized lengths away from the statements after it.
            if (statements[index] is IfStatementSyntax { Else: null } guard
                && AlwaysExits(guard.Statement)
                && RejectsAboveConstant(context, guard.Condition, size))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether a statement always leaves the enclosing block.</summary>
    /// <param name="statement">The if statement's body.</param>
    /// <returns><see langword="true"/> when the statement, or the last statement of its block, is a jump.</returns>
    private static bool AlwaysExits(StatementSyntax statement)
    {
        while (statement is BlockSyntax { Statements.Count: > 0 } block)
        {
            statement = block.Statements[block.Statements.Count - 1];
        }

        return statement is ReturnStatementSyntax
            or ThrowStatementSyntax
            or BreakStatementSyntax
            or ContinueStatementSyntax
            or GotoStatementSyntax
            or YieldStatementSyntax { RawKind: (int)SyntaxKind.YieldBreakStatement };
    }

    /// <summary>Returns whether a condition is true whenever the length is above a constant.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="condition">The early-exit condition.</param>
    /// <param name="size">The length expression.</param>
    /// <returns><see langword="true"/> for <c>size &gt; C</c>, <c>C &lt; size</c>, <c>size is &gt; C</c>, and <c>||</c>/<c>or</c> combinations holding one.</returns>
    private static bool RejectsAboveConstant(in SyntaxNodeAnalysisContext context, ExpressionSyntax condition, ExpressionSyntax size) =>
        condition switch
        {
            BinaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalOrExpression } either
                => RejectsAboveConstant(context, either.Left, size) || RejectsAboveConstant(context, either.Right, size),
            BinaryExpressionSyntax { RawKind: (int)SyntaxKind.GreaterThanExpression or (int)SyntaxKind.GreaterThanOrEqualExpression
                or (int)SyntaxKind.LessThanExpression or (int)SyntaxKind.LessThanOrEqualExpression } comparison
                => ComparisonRejectsAboveConstant(context, comparison, size),
            IsPatternExpressionSyntax pattern => SyntaxFactory.AreEquivalent(pattern.Expression, size, topLevel: false) && PatternRejectsAbove(pattern.Pattern),
            ParenthesizedExpressionSyntax parenthesized => RejectsAboveConstant(context, parenthesized.Expression, size),
            _ => false,
        };

    /// <summary>Recognizes upper-bound comparisons on the length itself or on its unsigned representation.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="comparison">The early-exit comparison.</param>
    /// <param name="size">The stack allocation length.</param>
    /// <returns>True when the comparison rejects the specified length above an upper bound.</returns>
    private static bool ComparisonRejectsAboveConstant(in SyntaxNodeAnalysisContext context, BinaryExpressionSyntax comparison, ExpressionSyntax size)
    {
        var reversed = comparison.Kind() is SyntaxKind.LessThanExpression or SyntaxKind.LessThanOrEqualExpression;
        var operand = reversed ? comparison.Right : comparison.Left;
        var bound = reversed ? comparison.Left : comparison.Right;
        if (SyntaxFactory.AreEquivalent(operand, size, topLevel: false))
        {
            return context.SemanticModel.GetConstantValue(bound, context.CancellationToken).HasValue;
        }

        operand = ExpressionShapes.WalkDownParentheses(operand);
        if (operand is CheckedExpressionSyntax overflowContext)
        {
            operand = ExpressionShapes.WalkDownParentheses(overflowContext.Expression);
        }

        return operand is CastExpressionSyntax cast
            && SyntaxFactory.AreEquivalent(ExpressionShapes.WalkDownParentheses(cast.Expression), ExpressionShapes.WalkDownParentheses(size), topLevel: false)
            && UnsignedComparisonRejectsAboveConstant(context, comparison, reversed);
    }

    /// <summary>Checks that the cast preserves all nonnegative lengths and the comparison rejects oversized ones.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="comparison">The early-exit comparison.</param>
    /// <param name="reversed">Whether the cast is on the right.</param>
    /// <returns>True when the unsigned comparison bounds the length.</returns>
    private static bool UnsignedComparisonRejectsAboveConstant(in SyntaxNodeAnalysisContext context, BinaryExpressionSyntax comparison, bool reversed)
    {
        if (context.SemanticModel.GetOperation(comparison, context.CancellationToken) is not IBinaryOperation { OperatorMethod: null } operation)
        {
            return false;
        }

        var comparedLength = reversed ? operation.RightOperand : operation.LeftOperand;
        if (comparedLength is IConversionOperation { IsImplicit: true } promotion)
        {
            comparedLength = promotion.Operand;
        }

        if (comparedLength is not IConversionOperation { OperatorMethod: null, Type.SpecialType: SpecialType.System_UInt32, Operand.Type.SpecialType: SpecialType.System_Int32 })
        {
            return false;
        }

        var comparedBound = reversed ? operation.LeftOperand : operation.RightOperand;
        return IsUnsignedUpperBound(comparison.Kind(), comparedBound.ConstantValue.Value);
    }

    /// <summary>Checks whether an unsigned comparison excludes any nonnegative lengths.</summary>
    /// <param name="comparisonKind">The comparison operator.</param>
    /// <param name="constant">The constant after numeric promotion, or null for a nonconstant expression.</param>
    /// <returns>True for a nonnegative integral bound that excludes the largest signed length.</returns>
    private static bool IsUnsignedUpperBound(SyntaxKind comparisonKind, object? constant)
    {
        // A larger constant can reject negative lengths without limiting positive ones.
        var largestBound = comparisonKind is SyntaxKind.GreaterThanExpression or SyntaxKind.LessThanExpression ? int.MaxValue - 1 : int.MaxValue;
        return constant switch
        {
            uint value => value <= (uint)largestBound,
            long value => value >= 0 && value <= largestBound,
            ulong value => value <= (ulong)largestBound,
            _ => false,
        };
    }

    /// <summary>Returns whether a pattern matches every value above some constant.</summary>
    /// <param name="pattern">The pattern to inspect.</param>
    /// <returns><see langword="true"/> for <c>&gt; C</c>, <c>&gt;= C</c>, <c>not &lt;= C</c>, <c>not &lt; C</c>, and <c>or</c> combinations holding one.</returns>
    private static bool PatternRejectsAbove(PatternSyntax pattern) =>
        pattern switch
        {
            RelationalPatternSyntax relational => relational.OperatorToken.RawKind is (int)SyntaxKind.GreaterThanToken or (int)SyntaxKind.GreaterThanEqualsToken,
            BinaryPatternSyntax { RawKind: (int)SyntaxKind.OrPattern } either => PatternRejectsAbove(either.Left) || PatternRejectsAbove(either.Right),
            UnaryPatternSyntax { Pattern: RelationalPatternSyntax negated }
                => negated.OperatorToken.RawKind is (int)SyntaxKind.LessThanToken or (int)SyntaxKind.LessThanEqualsToken,
            ParenthesizedPatternSyntax parenthesized => PatternRejectsAbove(parenthesized.Pattern),
            _ => false,
        };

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
