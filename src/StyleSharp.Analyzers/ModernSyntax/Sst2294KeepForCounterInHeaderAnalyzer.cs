// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Operations;

namespace StyleSharp.Analyzers;

/// <summary>Reports a counted for loop that splits its stop test and counter step between the header and body (SST2294).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2294KeepForCounterInHeaderAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The rule reported for counted loops with split control.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(ModernSyntaxRules.KeepForCounterInHeader);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.ForStatement);
    }

    /// <summary>Looks for a declared counter whose stop test or step is in the loop body.</summary>
    /// <param name="context">The for statement's context.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var loop = (ForStatementSyntax)context.Node;
        if (loop is not { Declaration.Variables: [{ Initializer: not null } declaration], Incrementors: [var step], Statement: BlockSyntax body }
            || GetStepTarget(step) is not { } target)
        {
            return;
        }

        if (loop.Condition is not null)
        {
            ReportSplitStep(context, loop, declaration, target);
            return;
        }

        ReportSplitTest(context, body, declaration, step, target);
    }

    /// <summary>Reports when the body starts with the counter test missing from the header.</summary>
    /// <param name="context">The for statement's context.</param>
    /// <param name="body">The body that can contain a stop test.</param>
    /// <param name="declaration">The counter the header declares.</param>
    /// <param name="step">The update in the header.</param>
    /// <param name="target">The update's target.</param>
    private static void ReportSplitTest(
        in SyntaxNodeAnalysisContext context,
        BlockSyntax body,
        VariableDeclaratorSyntax declaration,
        ExpressionSyntax step,
        IdentifierNameSyntax target)
    {
        var counterName = declaration.Identifier.ValueText;
        if (target.Identifier.ValueText == counterName
            && body.Statements is [IfStatementSyntax { Else: null } guard, _, ..]
            && guard.Statement is BreakStatementSyntax or BlockSyntax { Statements: [BreakStatementSyntax] }
            && GetCounter(context, declaration) is { } counter
            && TestsCounter(context, guard.Condition, counter)
            && IsCounterStep(context, step, target, counter))
        {
            context.ReportDiagnostic(DiagnosticHelper.Create(ModernSyntaxRules.KeepForCounterInHeader, guard.IfKeyword.GetLocation(), counterName));
        }
    }

    /// <summary>Reports when the body ends by stepping the tested counter but the header steps an unrelated value.</summary>
    /// <param name="context">The for statement's context.</param>
    /// <param name="loop">The loop with a condition, a block body and one header update.</param>
    /// <param name="declaration">The counter the header declares.</param>
    /// <param name="target">The update target in the header.</param>
    private static void ReportSplitStep(
        in SyntaxNodeAnalysisContext context,
        ForStatementSyntax loop,
        VariableDeclaratorSyntax declaration,
        IdentifierNameSyntax target)
    {
        var body = (BlockSyntax)loop.Statement;
        var condition = loop.Condition!;
        var counterName = declaration.Identifier.ValueText;
        var targetName = target.Identifier.ValueText;
        if (targetName == counterName
            || body.Statements is not [.., ExpressionStatementSyntax last]
            || GetStepTarget(last.Expression) is not { } bodyTarget
            || bodyTarget.Identifier.ValueText != counterName
            || IdentifierReferences.MentionsName(condition, targetName)
            || GetCounter(context, declaration) is not { } counter
            || !TestsCounter(context, condition, counter)
            || !IsCounterStep(context, last.Expression, bodyTarget, counter)
            || !IsSeparateStep(context, loop.Incrementors[0], target))
        {
            return;
        }

        context.ReportDiagnostic(DiagnosticHelper.Create(ModernSyntaxRules.KeepForCounterInHeader, target.GetLocation(), counterName));
    }

    /// <summary>Finds the name stepped directly by an arithmetic increment or decrement.</summary>
    /// <param name="step">The update expression.</param>
    /// <returns>The identifier only for a direct step.</returns>
    private static IdentifierNameSyntax? GetStepTarget(ExpressionSyntax step)
    {
        var kind = step.Kind();
        return kind switch
        {
            SyntaxKind.PreIncrementExpression or SyntaxKind.PreDecrementExpression =>
                ExpressionShapes.WalkDownParentheses(((PrefixUnaryExpressionSyntax)step).Operand) as IdentifierNameSyntax,
            SyntaxKind.PostIncrementExpression or SyntaxKind.PostDecrementExpression =>
                ExpressionShapes.WalkDownParentheses(((PostfixUnaryExpressionSyntax)step).Operand) as IdentifierNameSyntax,
            SyntaxKind.AddAssignmentExpression or SyntaxKind.SubtractAssignmentExpression =>
                ExpressionShapes.WalkDownParentheses(((AssignmentExpressionSyntax)step).Left) as IdentifierNameSyntax,
            _ => null,
        };
    }

    /// <summary>Resolves the header's declared integral counter.</summary>
    /// <param name="context">The for statement's context.</param>
    /// <param name="declaration">The header declaration.</param>
    /// <returns>The local if it is a supported counter type.</returns>
    private static ILocalSymbol? GetCounter(in SyntaxNodeAnalysisContext context, VariableDeclaratorSyntax declaration) =>
        context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is ILocalSymbol { RefKind: RefKind.None } local
        && IsIntegral(local.Type)
        && (!local.Type.IsNativeIntegerType || LanguageVersions.IsAtLeast(declaration, LanguageVersion.CSharp9)) ? local : null;

    /// <summary>Checks for a valid arithmetic step of the declared counter.</summary>
    /// <param name="context">The for statement's context.</param>
    /// <param name="step">The increment or assignment.</param>
    /// <param name="target">The name updated by the step.</param>
    /// <param name="counter">The declared counter.</param>
    /// <returns>Whether the step advances the counter itself.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsCounterStep(in SyntaxNodeAnalysisContext context, ExpressionSyntax step, IdentifierNameSyntax target, ILocalSymbol counter) =>
        IsReferenceToCounter(context, target, counter) && IsArithmeticStep(context, step);

    /// <summary>Checks for a valid arithmetic step of an unrelated local or parameter.</summary>
    /// <param name="context">The for statement's context.</param>
    /// <param name="step">The increment or assignment.</param>
    /// <param name="target">The name updated by the step.</param>
    /// <returns>Whether the updated variable is a non-ref local or parameter.</returns>
    private static bool IsSeparateStep(in SyntaxNodeAnalysisContext context, ExpressionSyntax step, IdentifierNameSyntax target) =>
        context.SemanticModel.GetSymbolInfo(target, context.CancellationToken).Symbol is ILocalSymbol { RefKind: RefKind.None }
            or IParameterSymbol { RefKind: RefKind.None }
        && IsArithmeticStep(context, step);

    /// <summary>Checks that the step binds to built-in arithmetic with a valid result conversion.</summary>
    /// <param name="context">The for statement's context.</param>
    /// <param name="step">The increment or assignment.</param>
    /// <returns>Whether the compiler can perform the integral step.</returns>
    private static bool IsArithmeticStep(in SyntaxNodeAnalysisContext context, ExpressionSyntax step) =>
        context.SemanticModel.GetOperation(step, context.CancellationToken) switch
        {
            IIncrementOrDecrementOperation { OperatorMethod: null } increment => IsIntegral(increment.Type),
            ICompoundAssignmentOperation { OperatorMethod: null, InConversion.Exists: true, OutConversion.Exists: true } assignment => IsIntegral(assignment.Type),
            _ => false,
        };

    /// <summary>Checks that an expression reads the declared counter in a comparison or relational pattern.</summary>
    /// <param name="context">The for statement's context.</param>
    /// <param name="condition">The stop test.</param>
    /// <param name="counter">The declared counter.</param>
    /// <returns>Whether the counter is directly tested against a recognizable bound.</returns>
    private static bool TestsCounter(in SyntaxNodeAnalysisContext context, ExpressionSyntax condition, ILocalSymbol counter) =>
        ExpressionShapes.WalkDownParentheses(condition) switch
        {
            BinaryExpressionSyntax comparison when IsComparison(comparison.Kind()) =>
                (IsCounterAndBound(context, comparison.Left, comparison.Right, counter)
                    || IsCounterAndBound(context, comparison.Right, comparison.Left, counter))
                && context.SemanticModel.GetSymbolInfo(comparison, context.CancellationToken).Symbol is IMethodSymbol { MethodKind: MethodKind.BuiltinOperator },
            IsPatternExpressionSyntax pattern => LanguageVersions.IsAtLeast(pattern, LanguageVersion.CSharp9)
                && IsReferenceToCounter(context, pattern.Expression, counter)
                && IsRelationalPattern(context, pattern.Pattern),
            _ => false,
        };

    /// <summary>Recognizes binary operators that compare operands without modifying them.</summary>
    /// <param name="kind">The operator expression's kind.</param>
    /// <returns>Whether the operator is a comparison.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsComparison(SyntaxKind kind) =>
        kind is SyntaxKind.LessThanExpression or SyntaxKind.LessThanOrEqualExpression
            or SyntaxKind.GreaterThanExpression or SyntaxKind.GreaterThanOrEqualExpression
            or SyntaxKind.EqualsExpression or SyntaxKind.NotEqualsExpression;

    /// <summary>Checks for a counter compared with an integral literal, name, length or count.</summary>
    /// <param name="context">The for statement's context.</param>
    /// <param name="expression">The possible counter reference.</param>
    /// <param name="bound">The other operand of the comparison.</param>
    /// <param name="counter">The declared counter.</param>
    /// <returns>Whether the operands form a direct counter comparison.</returns>
    private static bool IsCounterAndBound(in SyntaxNodeAnalysisContext context, ExpressionSyntax expression, ExpressionSyntax bound, ILocalSymbol counter)
    {
        var unwrapped = ExpressionShapes.WalkDownParentheses(bound);
        return unwrapped is LiteralExpressionSyntax or IdentifierNameSyntax or MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Length" or "Count" }
            && !IdentifierReferences.MentionsName(unwrapped, counter.Name)
            && IsReferenceToCounter(context, expression, counter)
            && IsIntegral(context.SemanticModel.GetTypeInfo(unwrapped, context.CancellationToken).Type);
    }

    /// <summary>Checks for a reference to the declared counter, allowing parentheses.</summary>
    /// <param name="context">The for statement's context.</param>
    /// <param name="expression">The name to bind.</param>
    /// <param name="counter">The declared counter.</param>
    /// <returns>Whether the expression directly refers to the local.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsReferenceToCounter(in SyntaxNodeAnalysisContext context, ExpressionSyntax expression, ILocalSymbol counter) =>
        ExpressionShapes.WalkDownParentheses(expression) is IdentifierNameSyntax name
        && IdentifierReferences.IsReferenceTo(name, counter, context.SemanticModel, context.CancellationToken);

    /// <summary>Checks that a pattern contains only relational tests, with optional grouping and combinators.</summary>
    /// <param name="context">The for statement's context.</param>
    /// <param name="pattern">The counter's test pattern.</param>
    /// <returns>Whether all leaves are meaningful relational tests.</returns>
    private static bool IsRelationalPattern(SyntaxNodeAnalysisContext context, PatternSyntax pattern) =>
        IsRelationalPatternPart(pattern, ref context)
        && DescendantTraversalHelper.VisitDescendants<PatternSyntax, SyntaxNodeAnalysisContext>(pattern, ref context, IsRelationalPatternPart);

    /// <summary>Rejects a pattern part that is not a relational test or a combinator joining such tests.</summary>
    /// <param name="pattern">The pattern part visited.</param>
    /// <param name="context">The for statement's context.</param>
    /// <returns>Whether to keep checking the pattern.</returns>
    private static bool IsRelationalPatternPart(PatternSyntax pattern, ref SyntaxNodeAnalysisContext context) =>
        pattern is ParenthesizedPatternSyntax or BinaryPatternSyntax or UnaryPatternSyntax
        || (pattern is RelationalPatternSyntax
            && context.SemanticModel.GetOperation(pattern, context.CancellationToken) is IRelationalPatternOperation
                { Value: { ConstantValue: { HasValue: true, Value: not null } } bound }
            && IsIntegral(bound.Type));

    /// <summary>Recognizes built-in integral types without treating ordinary legacy IntPtr as a numeric counter.</summary>
    /// <param name="type">The operand's resolved type.</param>
    /// <returns>Whether the operand is integral.</returns>
    private static bool IsIntegral(ITypeSymbol? type) =>
        type is { IsNativeIntegerType: true }
        or { SpecialType: SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16
            or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64 or SpecialType.System_Char };
}
