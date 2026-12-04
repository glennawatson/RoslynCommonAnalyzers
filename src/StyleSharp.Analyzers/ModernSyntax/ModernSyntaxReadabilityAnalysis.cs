// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Shared syntax-first helpers for the modern readability analyzer and its code fixes.</summary>
internal static class ModernSyntaxReadabilityAnalysis
{
    /// <summary>Diagnostic property that records whether a UTF-8 literal replacement needs <c>ToArray()</c>.</summary>
    public const string Utf8TargetKey = "Utf8Target";

    /// <summary>Diagnostic property value for <see cref="ReadOnlySpan{T}"/> byte targets.</summary>
    public const string Utf8SpanTarget = "Span";

    /// <summary>Diagnostic property value for <c>byte[]</c> targets.</summary>
    public const string Utf8ArrayTarget = "Array";

    /// <summary>The minimum input count supported by <c>System.HashCode.Combine</c>.</summary>
    public const int HashCodeCombineMinInputs = 2;

    /// <summary>The maximum input count supported by <c>System.HashCode.Combine</c>.</summary>
    public const int HashCodeCombineMaxInputs = 8;

    /// <summary>The metadata name of the tuple type used to swap two values.</summary>
    internal const string SwapTupleMetadataName = "System.ValueTuple`2";

    /// <summary>The multiplier commonly used by generated hash-code implementations.</summary>
    private const int HashMultiplier397 = 397;

    /// <summary>The multiplier commonly used by generated hash-code implementations.</summary>
    private const int HashMultiplier31 = 31;

    /// <summary>The number of statements in a local-swap pattern after the temporary declaration.</summary>
    private const int SwapAssignmentCount = 2;

    /// <summary>The number of tuple element locals currently rewritten by the code fix.</summary>
    private const int SupportedDeconstructionElementCount = 2;

    /// <summary>The name of the root framework namespace the recognized types live under.</summary>
    private const string SystemNamespaceName = "System";

    /// <summary>Returns whether an expression can be replaced with a UTF-8 literal.</summary>
    /// <param name="expression">The candidate expression.</param>
    /// <param name="target">The UTF-8 target kind from the diagnostic.</param>
    /// <param name="replacement">The replacement expression.</param>
    /// <returns><see langword="true"/> when the replacement can be created syntactically.</returns>
    internal static bool TryCreateUtf8Replacement(ExpressionSyntax expression, string target, out ExpressionSyntax replacement)
    {
        replacement = null!;
        if (expression is not InvocationExpressionSyntax { ArgumentList.Arguments: [ArgumentSyntax { Expression: LiteralExpressionSyntax literal }] }
            || !literal.IsKind(SyntaxKind.StringLiteralExpression))
        {
            replacement = null!;
            return false;
        }

        var isArray = target == Utf8ArrayTarget;
        var valueText = literal.Token.ValueText;
        var token = SyntaxFactory.Token(
            expression.GetLeadingTrivia(),
            SyntaxKind.Utf8StringLiteralToken,
            $"{SymbolDisplay.FormatLiteral(valueText, quote: true)}u8",
            valueText,
            isArray ? default : expression.GetTrailingTrivia());
        var utf8Literal = SyntaxFactory.LiteralExpression(SyntaxKind.Utf8StringLiteralExpression, token);
        replacement = isArray
            ? SyntaxFactory.InvocationExpression(
                SyntaxFactory.MemberAccessExpression(
                    SyntaxKind.SimpleMemberAccessExpression,
                    utf8Literal,
                    SyntaxFactory.Token(SyntaxKind.DotToken),
                    SyntaxFactory.IdentifierName("ToArray")),
                SyntaxFactory.ArgumentList(
                    SyntaxFactory.Token(SyntaxKind.OpenParenToken),
                    default,
                    SyntaxFactory.Token(default, SyntaxKind.CloseParenToken, expression.GetTrailingTrivia())))
            : utf8Literal;
        return true;
    }

    /// <summary>Returns whether a tuple argument repeats an inferred element name.</summary>
    /// <param name="argument">The tuple argument.</param>
    /// <param name="inferredName">The inferred name.</param>
    /// <returns><see langword="true"/> when the name can be omitted.</returns>
    internal static bool TryGetInferredTupleElementName(ArgumentSyntax argument, out string inferredName)
    {
        inferredName = string.Empty;
        if (argument.NameColon is null || ExpressionSimplificationAnalyzer.InferredName(argument.Expression) is not { } inferred)
        {
            return false;
        }

        inferredName = inferred;
        return string.Equals(argument.NameColon.Name.Identifier.ValueText, inferred, StringComparison.Ordinal);
    }

    /// <summary>Finds tuple element local declarations following a tuple temporary.</summary>
    /// <param name="local">The tuple temporary declaration.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <param name="candidate">The deconstruction candidate.</param>
    /// <returns><see langword="true"/> when a conservative deconstruction was found.</returns>
    internal static bool TryGetDeconstructionCandidate(
        LocalDeclarationStatementSyntax local,
        SemanticModel model,
        CancellationToken cancellationToken,
        out DeconstructionCandidate candidate)
    {
        candidate = default;
        if (!TryGetTupleTemporary(local, model, cancellationToken, out var temporary)
            || temporary.TupleElements.Length != SupportedDeconstructionElementCount
            || !TryReadTupleElementLocals(temporary, model, cancellationToken)
            || IdentifierAppearsAfter(
                temporary.Block,
                temporary.Variable.Identifier.ValueText,
                temporary.StatementIndex + temporary.TupleElements.Length + 1))
        {
            return false;
        }

        candidate = new(local);
        return true;
    }

    /// <summary>Finds a three-statement local swap that can use tuple assignment.</summary>
    /// <param name="local">The temporary local declaration.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <param name="firstAssignment">The first assignment statement.</param>
    /// <param name="secondAssignment">The second assignment statement.</param>
    /// <returns><see langword="true"/> when the local declaration starts a conservative swap.</returns>
    internal static bool TryGetTupleSwapCandidate(
        LocalDeclarationStatementSyntax local,
        SemanticModel model,
        CancellationToken cancellationToken,
        out ExpressionStatementSyntax firstAssignment,
        out ExpressionStatementSyntax secondAssignment)
    {
        firstAssignment = null!;
        secondAssignment = null!;
        if (!TryGetTupleSwapShape(local, out var shape)
            || IdentifierAppearsAfter(shape.Block, shape.TemporaryName, shape.StatementIndex + SwapAssignmentCount + 1)
            || !CanUseAsTupleElement(shape.Left, model, cancellationToken)
            || !CanUseAsTupleElement(shape.Right, model, cancellationToken))
        {
            return false;
        }

        firstAssignment = shape.FirstAssignment;
        secondAssignment = shape.SecondAssignment;
        return true;
    }

    /// <summary>Collects the inputs from a manual hash-code expression.</summary>
    /// <param name="expression">The hash expression.</param>
    /// <param name="inputs">The hash input expressions.</param>
    /// <returns><see langword="true"/> when inputs were collected.</returns>
    internal static bool TryCollectHashInputs(ExpressionSyntax expression, out List<ExpressionSyntax> inputs)
    {
        inputs = new(HashCodeCombineMaxInputs);
        if (!TryCollectHashInputsCore(ExpressionShapes.WalkDownParentheses(expression), inputs))
        {
            inputs.Clear();
        }

        return inputs.Count >= HashCodeCombineMinInputs;
    }

    /// <summary>Returns whether a manual hash-code expression can be replaced without changing receiver null behaviour.</summary>
    /// <param name="expression">The hash expression.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <returns><see langword="true"/> when the expression is a safe <c>HashCode.Combine</c> candidate.</returns>
    internal static bool HasSafeHashCodeCombineInputs(
        ExpressionSyntax expression,
        SemanticModel model,
        CancellationToken cancellationToken)
    {
        var count = 0;
        return TryValidateHashInputsCore(
                ExpressionShapes.WalkDownParentheses(expression),
                model,
                cancellationToken,
                ref count)
            && count >= HashCodeCombineMinInputs;
    }

    /// <summary>Returns whether the invocation is <c>Encoding.UTF8.GetBytes(string)</c>.</summary>
    /// <param name="invocation">The candidate invocation.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <returns><see langword="true"/> when the invocation is the supported encoding call.</returns>
    internal static bool IsEncodingUtf8GetBytes(InvocationExpressionSyntax invocation, SemanticModel model, CancellationToken cancellationToken)
    {
        if (invocation.Expression is not MemberAccessExpressionSyntax
            {
                Name.Identifier.ValueText: "GetBytes",
                Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "UTF8" } utf8Access
            })
        {
            return false;
        }

        return IsUtf8EncodingProperty(model.GetSymbolInfo(utf8Access, cancellationToken).Symbol)
            && IsUtf8GetBytesMethod(model.GetSymbolInfo(invocation, cancellationToken).Symbol);
    }

    /// <summary>Returns whether the expression's converted type can receive a UTF-8 literal replacement.</summary>
    /// <param name="expression">The candidate expression.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <param name="target">The target kind.</param>
    /// <returns><see langword="true"/> for byte array and read-only byte span targets.</returns>
    internal static bool TryGetUtf8Target(ExpressionSyntax expression, SemanticModel model, CancellationToken cancellationToken, out string target)
    {
        target = string.Empty;
        var type = model.GetTypeInfo(expression, cancellationToken).ConvertedType;
        if (type is IArrayTypeSymbol { ElementType.SpecialType: SpecialType.System_Byte })
        {
            target = Utf8ArrayTarget;
        }
        else if (IsReadOnlySpanOfByte(type))
        {
            target = Utf8SpanTarget;
        }

        return target.Length > 0;
    }

    /// <summary>Returns whether an expression sits inside the current type's <c>GetHashCode</c> member.</summary>
    /// <param name="expression">The candidate expression.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <returns><see langword="true"/> when the containing method is <c>GetHashCode()</c>.</returns>
    internal static bool IsGetHashCodeBody(ExpressionSyntax expression, SemanticModel model, CancellationToken cancellationToken) =>
        model.GetEnclosingSymbol(expression.SpanStart, cancellationToken) is IMethodSymbol
        {
            Name: nameof(GetHashCode),
            Parameters.Length: 0,
            ReturnType.SpecialType: SpecialType.System_Int32
        };

    /// <summary>Returns the index of a statement inside a block.</summary>
    /// <param name="block">The block.</param>
    /// <param name="statement">The statement.</param>
    /// <param name="index">The statement index.</param>
    /// <returns><see langword="true"/> when found.</returns>
    internal static bool TryGetStatementIndex(BlockSyntax block, StatementSyntax statement, out int index)
    {
        for (var i = 0; i < block.Statements.Count; i++)
        {
            if (block.Statements[i].Span != statement.Span)
            {
                continue;
            }

            index = i;
            return true;
        }

        index = -1;
        return false;
    }

    /// <summary>Returns whether a symbol is the <c>Encoding.UTF8</c> property.</summary>
    /// <param name="symbol">The candidate symbol.</param>
    /// <returns><see langword="true"/> when the symbol is the expected property.</returns>
    private static bool IsUtf8EncodingProperty(ISymbol? symbol) =>
        symbol is IPropertySymbol
        {
            Name: "UTF8",
            ContainingType: { Name: "Encoding", ContainingNamespace: { Name: "Text", ContainingNamespace.Name: SystemNamespaceName } }
        };

    /// <summary>Returns whether a symbol is <c>Encoding.GetBytes(string)</c>.</summary>
    /// <param name="symbol">The candidate symbol.</param>
    /// <returns><see langword="true"/> when the symbol is the supported method.</returns>
    private static bool IsUtf8GetBytesMethod(ISymbol? symbol) =>
        symbol is IMethodSymbol
        {
            Name: "GetBytes",
            Parameters.Length: 1,
            Parameters: [{ Type.SpecialType: SpecialType.System_String }],
            ReturnType: IArrayTypeSymbol { ElementType.SpecialType: SpecialType.System_Byte },
            ContainingType: { Name: "Encoding", ContainingNamespace: { Name: "Text", ContainingNamespace.Name: SystemNamespaceName } }
        };

    /// <summary>Returns whether a type is <c>System.ReadOnlySpan&lt;byte&gt;</c>.</summary>
    /// <param name="type">The type to inspect.</param>
    /// <returns><see langword="true"/> for read-only byte spans.</returns>
    private static bool IsReadOnlySpanOfByte(ITypeSymbol? type) =>
        type is INamedTypeSymbol
        {
            Name: "ReadOnlySpan",
            TypeArguments: [{ SpecialType: SpecialType.System_Byte }],
            ContainingNamespace: { Name: SystemNamespaceName, ContainingNamespace.IsGlobalNamespace: true }
        };

    /// <summary>Reads the tuple temporary shape at the start of a deconstruction candidate.</summary>
    /// <param name="local">The tuple local.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <param name="temporary">The tuple temporary details.</param>
    /// <returns><see langword="true"/> when the declaration is a tuple temporary.</returns>
    private static bool TryGetTupleTemporary(
        LocalDeclarationStatementSyntax local,
        SemanticModel model,
        CancellationToken cancellationToken,
        out TupleTemporary temporary)
    {
        temporary = default;
        if (local.Declaration.Variables.Count != 1
            || local.Declaration.Variables[0] is not { Initializer.Value: { } initializer } tupleVariable
            || tupleVariable.Identifier.ValueText.Length == 0
            || local.Parent is not BlockSyntax block
            || !TryGetStatementIndex(block, local, out var index)
            || model.GetTypeInfo(initializer, cancellationToken).Type is not INamedTypeSymbol { IsTupleType: true } tupleType
            || index + tupleType.TupleElements.Length >= block.Statements.Count)
        {
            return false;
        }

        temporary = new(block, tupleVariable, tupleType.TupleElements, index);
        return true;
    }

    /// <summary>Reads the tuple element local declarations that follow a tuple temporary.</summary>
    /// <param name="temporary">The tuple temporary.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <returns><see langword="true"/> when every tuple element is copied to a local.</returns>
    private static bool TryReadTupleElementLocals(
        in TupleTemporary temporary,
        SemanticModel model,
        CancellationToken cancellationToken)
    {
        for (var i = 0; i < temporary.TupleElements.Length; i++)
        {
            if (temporary.Block.Statements[temporary.StatementIndex + i + 1] is not LocalDeclarationStatementSyntax elementLocal
                || !TryGetTupleElementLocal(
                    elementLocal,
                    temporary.Variable.Identifier.ValueText,
                    temporary.TupleElements[i],
                    model,
                    cancellationToken))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Returns whether a local declaration copies one tuple element to one local.</summary>
    /// <param name="local">The local declaration.</param>
    /// <param name="tupleName">The tuple variable name.</param>
    /// <param name="tupleElement">The expected tuple element.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <returns><see langword="true"/> when the local reads the expected tuple element.</returns>
    private static bool TryGetTupleElementLocal(
        LocalDeclarationStatementSyntax local,
        string tupleName,
        IFieldSymbol tupleElement,
        SemanticModel model,
        CancellationToken cancellationToken)
    {
        if (local.Declaration.Variables.Count != 1
            || local.Declaration.Variables[0] is not { Initializer.Value: MemberAccessExpressionSyntax memberAccess } variable
            || memberAccess.Expression is not IdentifierNameSyntax receiver
            || receiver.Identifier.ValueText != tupleName
            || model.GetSymbolInfo(memberAccess.Name, cancellationToken).Symbol is not IFieldSymbol field)
        {
            return false;
        }

        if (!SymbolEqualityComparer.Default.Equals(field.CorrespondingTupleField ?? field, tupleElement.CorrespondingTupleField ?? tupleElement))
        {
            return false;
        }

        return variable.Identifier.ValueText.Length > 0;
    }

    /// <summary>Reads the syntax shape of a local swap.</summary>
    /// <param name="local">The temporary local declaration.</param>
    /// <param name="shape">The swap shape.</param>
    /// <returns><see langword="true"/> when the syntax is the supported local-swap shape.</returns>
    private static bool TryGetTupleSwapShape(LocalDeclarationStatementSyntax local, out TupleSwapShape shape)
    {
        shape = default;
        if (local.Declaration.Variables.Count != 1
            || local.Declaration.Variables[0] is not { Initializer.Value: IdentifierNameSyntax left } temporary
            || local.Parent is not BlockSyntax block
            || !TryGetStatementIndex(block, local, out var index)
            || index + SwapAssignmentCount >= block.Statements.Count
            || !TryGetSwapAssignments(block, index, temporary.Identifier.ValueText, left, out var assignments))
        {
            return false;
        }

        shape = new(
            block,
            temporary.Identifier.ValueText,
            left,
            assignments.Right,
            assignments.First,
            assignments.Second,
            index);
        return true;
    }

    /// <summary>Reads the two assignments that follow a local-swap temporary.</summary>
    /// <param name="block">The containing block.</param>
    /// <param name="index">The temporary declaration index.</param>
    /// <param name="temporaryName">The temporary variable name.</param>
    /// <param name="left">The original left-side local.</param>
    /// <param name="assignments">The swap assignments.</param>
    /// <returns><see langword="true"/> when the assignments complete a local swap.</returns>
    private static bool TryGetSwapAssignments(
        BlockSyntax block,
        int index,
        string temporaryName,
        IdentifierNameSyntax left,
        out TupleSwapAssignments assignments)
    {
        assignments = default;
        if (!TryGetSimpleIdentifierAssignment(block.Statements[index + 1], out var first, out var firstLeft, out var right)
            || !TryGetSimpleIdentifierAssignment(block.Statements[index + SwapAssignmentCount], out var second, out var secondLeft, out var temporaryRead)
            || firstLeft.Identifier.ValueText != left.Identifier.ValueText
            || secondLeft.Identifier.ValueText != right.Identifier.ValueText
            || temporaryRead.Identifier.ValueText != temporaryName)
        {
            return false;
        }

        assignments = new(first, second, right);
        return true;
    }

    /// <summary>Reads a simple identifier-to-identifier assignment statement.</summary>
    /// <param name="statement">The candidate statement.</param>
    /// <param name="expressionStatement">The expression statement.</param>
    /// <param name="left">The assignment target.</param>
    /// <param name="right">The assignment value.</param>
    /// <returns><see langword="true"/> when the statement is a simple identifier assignment.</returns>
    private static bool TryGetSimpleIdentifierAssignment(
        StatementSyntax statement,
        out ExpressionStatementSyntax expressionStatement,
        out IdentifierNameSyntax left,
        out IdentifierNameSyntax right)
    {
        expressionStatement = null!;
        left = null!;
        right = null!;
        if (statement is not ExpressionStatementSyntax candidate
            || candidate.Expression is not AssignmentExpressionSyntax assignment
            || assignment.RawKind != (int)SyntaxKind.SimpleAssignmentExpression
            || assignment.Left is not IdentifierNameSyntax target
            || assignment.Right is not IdentifierNameSyntax value)
        {
            return false;
        }

        expressionStatement = candidate;
        left = target;
        right = value;
        return true;
    }

    /// <summary>Checks that a local or parameter's value can be placed in a tuple.</summary>
    /// <param name="identifier">The identifier expression.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <returns>Whether the value can be used as a <c>ValueTuple</c> type argument.</returns>
    private static bool CanUseAsTupleElement(IdentifierNameSyntax identifier, SemanticModel model, CancellationToken cancellationToken)
    {
        var type = model.GetSymbolInfo(identifier, cancellationToken).Symbol switch
        {
            ILocalSymbol local => local.Type,
            IParameterSymbol parameter => parameter.Type,
            _ => null,
        };

#if ROSLYN_4_14_OR_GREATER
        if (type is ITypeParameterSymbol { AllowsRefLikeType: true })
        {
            return false;
        }
#endif

        return type is { IsRefLikeType: false, TypeKind: not (TypeKind.Pointer or TypeKind.FunctionPointer or TypeKind.Error) };
    }

    /// <summary>Returns whether an identifier appears in a block after a statement index.</summary>
    /// <param name="block">The containing block.</param>
    /// <param name="name">The identifier name.</param>
    /// <param name="start">The first statement index to inspect.</param>
    /// <returns><see langword="true"/> when a matching identifier token appears.</returns>
    private static bool IdentifierAppearsAfter(BlockSyntax block, string name, int start)
    {
        for (var i = start; i < block.Statements.Count; i++)
        {
            if (!DescendantTraversalHelper.VisitDescendantTokens(
                block.Statements[i],
                ref name,
                static (in SyntaxToken token, ref string state) => token.ValueText != state))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Collects hash inputs recursively from a multiplier-based expression.</summary>
    /// <param name="expression">The expression to inspect.</param>
    /// <param name="inputs">The collected hash inputs.</param>
    /// <returns><see langword="true"/> when the expression matches the supported shape.</returns>
    private static bool TryCollectHashInputsCore(ExpressionSyntax expression, List<ExpressionSyntax> inputs)
    {
        expression = ExpressionShapes.WalkDownParentheses(expression);
        if (TryGetHashInput(expression, out var input))
        {
            inputs.Add(input);
            return true;
        }

        if (expression is not BinaryExpressionSyntax binary
            || (!binary.IsKind(SyntaxKind.ExclusiveOrExpression) && !binary.IsKind(SyntaxKind.AddExpression))
            || !TryGetMultipliedHash(binary.Left, out var multiplied)
            || !TryCollectHashInputsCore(multiplied, inputs)
            || !TryCollectHashInputsCore(binary.Right, inputs))
        {
            return false;
        }

        return inputs.Count <= HashCodeCombineMaxInputs;
    }

    /// <summary>Validates hash inputs recursively without materializing expressions for analyzer reporting.</summary>
    /// <param name="expression">The expression to inspect.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <param name="count">The number of validated hash inputs.</param>
    /// <returns><see langword="true"/> when the expression matches the supported shape.</returns>
    private static bool TryValidateHashInputsCore(
        ExpressionSyntax expression,
        SemanticModel model,
        CancellationToken cancellationToken,
        ref int count)
    {
        expression = ExpressionShapes.WalkDownParentheses(expression);
        if (TryGetHashInput(expression, out var input))
        {
            if (count >= HashCodeCombineMaxInputs || !IsValueTypeHashReceiver(input, model, cancellationToken))
            {
                return false;
            }

            count++;
            return true;
        }

        if (expression is not BinaryExpressionSyntax binary
            || (!binary.IsKind(SyntaxKind.ExclusiveOrExpression) && !binary.IsKind(SyntaxKind.AddExpression))
            || !TryGetMultipliedHash(binary.Left, out var multiplied)
            || !TryValidateHashInputsCore(multiplied, model, cancellationToken, ref count)
            || !TryValidateHashInputsCore(binary.Right, model, cancellationToken, ref count))
        {
            return false;
        }

        return count <= HashCodeCombineMaxInputs;
    }

    /// <summary>Gets the hash expression multiplied by a known hash-code multiplier.</summary>
    /// <param name="expression">The candidate multiply expression.</param>
    /// <param name="hashExpression">The expression being multiplied.</param>
    /// <returns><see langword="true"/> for supported multiplier shapes.</returns>
    private static bool TryGetMultipliedHash(ExpressionSyntax expression, out ExpressionSyntax hashExpression)
    {
        hashExpression = null!;
        if (ExpressionShapes.WalkDownParentheses(expression) is not BinaryExpressionSyntax binary
            || !binary.IsKind(SyntaxKind.MultiplyExpression))
        {
            return false;
        }

        if (IsHashMultiplier(binary.Right))
        {
            hashExpression = binary.Left;
            return true;
        }

        if (!IsHashMultiplier(binary.Left))
        {
            return false;
        }

        hashExpression = binary.Right;
        return true;
    }

    /// <summary>Returns whether an expression is a supported hash multiplier literal.</summary>
    /// <param name="expression">The expression.</param>
    /// <returns><see langword="true"/> for supported multiplier literals.</returns>
    private static bool IsHashMultiplier(ExpressionSyntax expression) =>
        ExpressionShapes.WalkDownParentheses(expression) is LiteralExpressionSyntax literal
        && literal.Token.Value is int value
        && value is HashMultiplier397 or HashMultiplier31;

    /// <summary>Extracts the receiver from a simple <c>GetHashCode()</c> invocation.</summary>
    /// <param name="expression">The candidate expression.</param>
    /// <param name="input">The hash input expression.</param>
    /// <returns><see langword="true"/> when an input was found.</returns>
    private static bool TryGetHashInput(ExpressionSyntax expression, out ExpressionSyntax input)
    {
        input = null!;
        if (expression is not InvocationExpressionSyntax
            {
                ArgumentList.Arguments.Count: 0,
                Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: nameof(GetHashCode), Expression: { } receiver }
            })
        {
            return false;
        }

        receiver = ExpressionShapes.WalkDownParentheses(receiver);
        if (receiver is not IdentifierNameSyntax and not MemberAccessExpressionSyntax)
        {
            return false;
        }

        input = receiver;
        return true;
    }

    /// <summary>Returns whether a hash receiver is value-typed, avoiding null-behaviour changes.</summary>
    /// <param name="expression">The hash-code receiver.</param>
    /// <param name="model">The semantic model.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <returns><see langword="true"/> when the receiver cannot be <see langword="null"/>.</returns>
    private static bool IsValueTypeHashReceiver(ExpressionSyntax expression, SemanticModel model, CancellationToken cancellationToken) =>
        model.GetTypeInfo(expression, cancellationToken).Type is { IsValueType: true };

    /// <summary>Describes a deconstruction rewrite candidate.</summary>
    /// <param name="TupleLocal">The temporary tuple declaration.</param>
    internal readonly record struct DeconstructionCandidate(LocalDeclarationStatementSyntax TupleLocal);

    /// <summary>Details of a tuple temporary declaration.</summary>
    /// <param name="Block">The containing block.</param>
    /// <param name="Variable">The tuple variable.</param>
    /// <param name="TupleElements">The tuple element fields.</param>
    /// <param name="StatementIndex">The declaration statement index.</param>
    private readonly record struct TupleTemporary(
        BlockSyntax Block,
        VariableDeclaratorSyntax Variable,
        ImmutableArray<IFieldSymbol> TupleElements,
        int StatementIndex);

    /// <summary>Details of a tuple-swap candidate.</summary>
    /// <param name="Block">The containing block.</param>
    /// <param name="TemporaryName">The temporary local name.</param>
    /// <param name="Left">The left local.</param>
    /// <param name="Right">The right local.</param>
    /// <param name="FirstAssignment">The first assignment statement.</param>
    /// <param name="SecondAssignment">The second assignment statement.</param>
    /// <param name="StatementIndex">The temporary declaration statement index.</param>
    private readonly record struct TupleSwapShape(
        BlockSyntax Block,
        string TemporaryName,
        IdentifierNameSyntax Left,
        IdentifierNameSyntax Right,
        ExpressionStatementSyntax FirstAssignment,
        ExpressionStatementSyntax SecondAssignment,
        int StatementIndex);

    /// <summary>The assignments that make up a local swap.</summary>
    /// <param name="First">The first assignment.</param>
    /// <param name="Second">The second assignment.</param>
    /// <param name="Right">The right local.</param>
    private readonly record struct TupleSwapAssignments(
        ExpressionStatementSyntax First,
        ExpressionStatementSyntax Second,
        IdentifierNameSyntax Right);
}
