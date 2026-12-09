// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.Text;

namespace SecuritySharp.Analyzers;

/// <summary>
/// Flags a regular expression that is compiled or run with no match timeout. The rule inspects
/// <c>new System.Text.RegularExpressions.Regex(pattern, ...)</c> (explicit or target-typed <c>new(...)</c>), the static
/// <c>Regex.IsMatch</c>, <c>Regex.Match</c>, <c>Regex.Matches</c>, <c>Regex.Replace</c>, <c>Regex.Split</c>,
/// <c>Regex.Count</c>, <c>Regex.EnumerateMatches</c>, and <c>Regex.EnumerateSplits(input, pattern, ...)</c> overloads, and a
/// <c>[GeneratedRegex(pattern, ...)]</c> attribute. A site is a candidate when no match timeout is supplied (a
/// <c>System.TimeSpan</c> argument on the call, or <c>matchTimeoutMilliseconds</c> on the attribute) and the options
/// are absent or a constant without <c>RegexOptions.NonBacktracking</c>. Each candidate gets exactly one id:
/// <list type="bullet">
/// <item><description>SES1509 when the pattern is a constant string that nests or overlaps unbounded quantifiers,
/// as in <c>(a+)+</c> or <c>(a|aa)+</c>. It reports the pattern argument.</description></item>
/// <item><description>SES1516 for every other candidate, constant or not, when the bound type also declares an overload
/// that takes a timeout. It reports the call name.</description></item>
/// </list>
/// Both ids share one analyzer so each candidate binds once. There is no code fix: the right timeout value, or a
/// switch to the non-backtracking engine, is a choice the author has to make.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RegexMatchTimeoutAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The name of the pattern parameter on every guarded constructor, overload, and attribute.</summary>
    private const string PatternParameterName = "pattern";

    /// <summary>The name of the options parameter on the guarded members.</summary>
    private const string OptionsParameterName = "options";

    /// <summary>The name of the attribute parameter that supplies a match timeout in milliseconds.</summary>
    private const string TimeoutMillisecondsParameterName = "matchTimeoutMilliseconds";

    /// <summary>The short attribute-name spelling used by the syntactic prefilter.</summary>
    private const string GeneratedRegexShortName = "GeneratedRegex";

    /// <summary>The long attribute-name spelling used by the syntactic prefilter.</summary>
    private const string GeneratedRegexLongName = "GeneratedRegexAttribute";

    /// <summary>The message label used for a constructor call.</summary>
    private const string ConstructorSink = "new Regex";

    /// <summary>The message label used for a <c>[GeneratedRegex]</c> application.</summary>
    private const string GeneratedRegexSink = "[GeneratedRegex]";

    /// <summary>The numeric value of <c>RegexOptions.NonBacktracking</c>, which selects the linear-time engine.</summary>
    private const int NonBacktrackingOption = 1024;

    /// <summary>The member name of <c>RegexOptions.NonBacktracking</c>, matched before binding.</summary>
    private const string NonBacktrackingName = "NonBacktracking";

    /// <summary>The simple name a target-typed creation's written type must have to stay a candidate.</summary>
    private const string RegexTypeName = "Regex";

    /// <summary>The ordinal of <c>matchTimeoutMilliseconds</c> in <c>GeneratedRegex(pattern, options, matchTimeoutMilliseconds, ...)</c>.</summary>
    private const int TimedAttributeTimeoutOrdinal = 2;

    /// <summary>The ordinal of <c>cultureName</c> in the timed attribute constructor, the only one with four parameters.</summary>
    private const int TimedAttributeCultureOrdinal = 3;

    /// <summary>
    /// The most arguments a <c>Regex</c> constructor takes without a timeout: <c>(pattern, options)</c>. The only
    /// longer public constructor is <c>(pattern, options, matchTimeout)</c>, so a longer target-typed <c>new(...)</c>
    /// is never a candidate and skips binding.
    /// </summary>
    private const int MaxUntimedConstructorArguments = 2;

    /// <summary>The metadata name of the regular-expression type whose members are guarded.</summary>
    private const string RegexMetadataName = "System.Text.RegularExpressions.Regex";

    /// <summary>The metadata name of the options enum whose <c>NonBacktracking</c> flag disables backtracking.</summary>
    private const string RegexOptionsMetadataName = "System.Text.RegularExpressions.RegexOptions";

    /// <summary>The metadata name of the source-generator attribute whose pattern argument is guarded.</summary>
    private const string GeneratedRegexAttributeMetadataName = "System.Text.RegularExpressions.GeneratedRegexAttribute";

    /// <summary>The metadata name of the type whose argument on a call supplies a match timeout.</summary>
    private const string TimeSpanMetadataName = "System.TimeSpan";

    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(
        SecurityRules.BacktrackingRegexWithoutTimeout,
        SecurityRules.RegexWithoutMatchTimeout);

    /// <summary>The metadata names the per-compilation type holder resolves, in slot order.</summary>
    private static readonly string[] RegexTypesMetadataNames =
    [
        RegexMetadataName,
        RegexOptionsMetadataName,
        TimeSpanMetadataName,
        GeneratedRegexAttributeMetadataName
    ];

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        CompilationStateRegistration.RegisterSyntaxNodeActions(
            context,
            static compilation => new LazyMetadataTypes(compilation, RegexTypesMetadataNames),
            new(AnalyzeObjectCreation, [SyntaxKind.ObjectCreationExpression, SyntaxKind.ImplicitObjectCreationExpression]),
            new(AnalyzeInvocation, [SyntaxKind.InvocationExpression]),
            new(AnalyzeAttribute, [SyntaxKind.Attribute]));
    }

    /// <summary>Analyzes a <c>new Regex(pattern, ...)</c> or a target-typed <c>new(pattern, ...)</c> that binds to <c>Regex</c>.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="types">The types resolved on the first syntactic candidate.</param>
    private static void AnalyzeObjectCreation(in SyntaxNodeAnalysisContext context, LazyMetadataTypes types)
    {
        if (!TryGetUntimedCreationCandidate(context.Node, out var arguments, out var callSpan)
            || types.Get() is not [{ } regexType, { } optionsType, { } timeSpanType, _]
            || context.SemanticModel.GetSymbolInfo(context.Node, context.CancellationToken).Symbol is not IMethodSymbol { MethodKind: MethodKind.Constructor } constructor
            || !SymbolEqualityComparer.Default.Equals(constructor.ContainingType, regexType))
        {
            return;
        }

        ReportWhenUntimed(
            context,
            constructor,
            timeSpanType,
            ArgumentLookup.FindForParameter(arguments, constructor, PatternParameterName)?.Expression,
            ArgumentLookup.Find(arguments, OptionsParameterName, GetOptionsOrdinal(constructor, optionsType))?.Expression,
            callSpan);
    }

    /// <summary>
    /// Applies the syntax-only checks to a creation: <c>new &lt;...&gt;.Regex(...)</c> with arguments, or a target-typed
    /// <c>new(...)</c> whose shape could still be an untimed <c>Regex</c> constructor. Only binding can prove the
    /// target-typed form is a <c>Regex</c>, so these checks reject what syntax alone can rule out.
    /// </summary>
    /// <param name="node">The explicit or target-typed object creation.</param>
    /// <param name="arguments">The creation's arguments, when it stays a candidate.</param>
    /// <param name="callSpan">The span SES1516 would report, when it stays a candidate.</param>
    /// <returns><see langword="true"/> when the creation must be bound.</returns>
    private static bool TryGetUntimedCreationCandidate(SyntaxNode node, out SeparatedSyntaxList<ArgumentSyntax> arguments, out TextSpan callSpan)
    {
        arguments = default;
        callSpan = default;
        if (node is ObjectCreationExpressionSyntax creation)
        {
            if (!RegexCallSyntax.TryGetCreationArguments(creation, out var argumentList))
            {
                return false;
            }

            arguments = argumentList.Arguments;
            callSpan = TextSpan.FromBounds(creation.NewKeyword.SpanStart, creation.Type.Span.End);
        }
        else
        {
            var implicitCreation = (ImplicitObjectCreationExpressionSyntax)node;
            arguments = implicitCreation.ArgumentList.Arguments;
            if (arguments.Count == 0
                || CannotBeRegexPattern(arguments[0].Expression)
                || TargetIsNamedNonRegexType(implicitCreation))
            {
                return false;
            }

            callSpan = implicitCreation.NewKeyword.Span;
        }

        return arguments.Count <= MaxUntimedConstructorArguments
            && !SelectsNonBacktrackingSyntactically(arguments);
    }

    /// <summary>Analyzes a static <c>Regex</c> call that takes <c>(input, pattern, ...)</c>.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="types">The types resolved on the first syntactic candidate.</param>
    private static void AnalyzeInvocation(in SyntaxNodeAnalysisContext context, LazyMetadataTypes types)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;

        // Syntactic prefilter: a member call to one of the guarded static methods carrying at least the
        // input and pattern arguments.
        var arguments = invocation.ArgumentList.Arguments;
        if (!RegexCallSyntax.TryGetStaticCallName(invocation, out var methodName)
            || !IsGuardedStaticMethodName(methodName)
            || SelectsNonBacktrackingSyntactically(arguments))
        {
            return;
        }

        if (types.Get() is not [{ } regexType, { } optionsType, { } timeSpanType, _]
            || !RegexCallSyntax.TryBindStaticMethod(context.SemanticModel, invocation, regexType, context.CancellationToken, out var method)
            || !IsGuardedStaticMethodName(method.Name))
        {
            return;
        }

        // Every guarded static overload has a required 'pattern' parameter, so a bound call supplies it.
        ReportWhenUntimed(
            context,
            method,
            timeSpanType,
            ArgumentLookup.FindForParameter(arguments, method, PatternParameterName)!.Expression,
            ArgumentLookup.Find(arguments, OptionsParameterName, GetOptionsOrdinal(method, optionsType))?.Expression,
            ((MemberAccessExpressionSyntax)invocation.Expression).Name.Span);
    }

    /// <summary>Analyzes a <c>[GeneratedRegex(pattern, ...)]</c> application.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="types">The types resolved on the first syntactic candidate.</param>
    private static void AnalyzeAttribute(in SyntaxNodeAnalysisContext context, LazyMetadataTypes types)
    {
        var attribute = (AttributeSyntax)context.Node;

        // Syntactic prefilter: the attribute is spelled 'GeneratedRegex' or 'GeneratedRegexAttribute', carries arguments,
        // and is not visibly timed or non-backtracking already.
        if (attribute.ArgumentList is not { Arguments.Count: > 0 } argumentList
            || SyntaxNames.GetSimpleName(attribute.Name) is not (GeneratedRegexShortName or GeneratedRegexLongName)
            || SuppliesAttributeTimeoutSyntactically(argumentList.Arguments))
        {
            return;
        }

        if (types.Get() is not [{ }, { } optionsType, { } timeSpanType, { } attributeType]
            || context.SemanticModel.GetSymbolInfo(attribute, context.CancellationToken).Symbol is not IMethodSymbol { MethodKind: MethodKind.Constructor } constructor
            || !SymbolEqualityComparer.Default.Equals(constructor.ContainingType, attributeType))
        {
            return;
        }

        var arguments = argumentList.Arguments;
        ReportWhenUntimed(
            context,
            constructor,
            timeSpanType,
            ArgumentLookup.Find(arguments, PatternParameterName, ArgumentLookup.IndexOfParameter(constructor, PatternParameterName))?.Expression,
            ArgumentLookup.Find(arguments, OptionsParameterName, GetOptionsOrdinal(constructor, optionsType))?.Expression,
            attribute.Name.Span);
    }

    /// <summary>Reports SES1509 or SES1516 when a bound regex member runs the backtracking engine with no match timeout.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="method">The bound constructor or static method.</param>
    /// <param name="timeSpanType">The <c>TimeSpan</c> type used to detect a match-timeout parameter.</param>
    /// <param name="patternExpression">The pattern argument expression, or <see langword="null"/> when absent.</param>
    /// <param name="optionsExpression">The options argument expression, or <see langword="null"/> when absent.</param>
    /// <param name="callSpan">The span SES1516 reports: the constructor, method, or attribute name.</param>
    private static void ReportWhenUntimed(
        in SyntaxNodeAnalysisContext context,
        IMethodSymbol method,
        INamedTypeSymbol timeSpanType,
        ExpressionSyntax? patternExpression,
        ExpressionSyntax? optionsExpression,
        TextSpan callSpan)
    {
        // A supplied timeout or the non-backtracking engine bounds the cost.
        if (patternExpression is null
            || HasTimeoutParameter(method, timeSpanType)
            || !OptionsAllowBacktracking(context.SemanticModel, optionsExpression, context.CancellationToken))
        {
            return;
        }

        var tree = patternExpression.SyntaxTree;
        if (context.SemanticModel.GetConstantValue(patternExpression, context.CancellationToken) is { HasValue: true, Value: string pattern }
            && RegexNestedQuantifierScan.Contains(pattern))
        {
            context.ReportDiagnostic(DiagnosticHelper.Create(SecurityRules.BacktrackingRegexWithoutTimeout, tree, patternExpression.Span, GetSinkLabel(method)));
            return;
        }

        // SES1516 tells the author to pass a timeout, so the bound type must offer an overload that takes one.
        if (!HasTimedOverload(method, timeSpanType))
        {
            return;
        }

        context.ReportDiagnostic(DiagnosticHelper.Create(SecurityRules.RegexWithoutMatchTimeout, tree, callSpan, GetSinkLabel(method)));
    }

    /// <summary>Returns the message label for a reported member, built only once a diagnostic is certain.</summary>
    /// <param name="method">The bound constructor or static method.</param>
    /// <returns><c>new Regex</c>, <c>[GeneratedRegex]</c>, or <c>Regex.Name</c>.</returns>
    private static string GetSinkLabel(IMethodSymbol method)
    {
        if (method.MethodKind != MethodKind.Constructor)
        {
            return $"Regex.{method.Name}";
        }

        return method.ContainingType.Name == GeneratedRegexLongName ? GeneratedRegexSink : ConstructorSink;
    }

    /// <summary>Returns whether an argument list visibly selects <c>RegexOptions.NonBacktracking</c>, so binding can be skipped.</summary>
    /// <param name="arguments">The call's arguments.</param>
    /// <returns><see langword="true"/> when an argument is <c>X.NonBacktracking</c> or a <c>|</c> combination that contains it.</returns>
    private static bool SelectsNonBacktrackingSyntactically(SeparatedSyntaxList<ArgumentSyntax> arguments)
    {
        foreach (var argument in arguments)
        {
            if (ContainsNonBacktrackingFlag(argument.Expression))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether an expression is <c>X.NonBacktracking</c>, or a <c>|</c> combination that includes it.</summary>
    /// <param name="expression">The argument expression.</param>
    /// <returns><see langword="true"/> when the expression sets the flag.</returns>
    private static bool ContainsNonBacktrackingFlag(ExpressionSyntax expression) =>
        expression switch
        {
            MemberAccessExpressionSyntax { Name.Identifier.ValueText: NonBacktrackingName } => true,
            BinaryExpressionSyntax { RawKind: (int)SyntaxKind.BitwiseOrExpression } binary =>
                ContainsNonBacktrackingFlag(binary.Left) || ContainsNonBacktrackingFlag(binary.Right),
            ParenthesizedExpressionSyntax parenthesized => ContainsNonBacktrackingFlag(parenthesized.Expression),
            _ => false,
        };

    /// <summary>
    /// Returns whether a <c>[GeneratedRegex]</c> argument list visibly supplies a timeout or the non-backtracking engine,
    /// so binding can be skipped. A timeout is a <c>matchTimeoutMilliseconds:</c> argument, a numeric third positional
    /// argument (the only <c>int</c> in that slot), or a fourth positional argument (only the timed overload has one).
    /// </summary>
    /// <param name="arguments">The attribute's arguments.</param>
    /// <returns><see langword="true"/> when the attribute is already bounded.</returns>
    private static bool SuppliesAttributeTimeoutSyntactically(SeparatedSyntaxList<AttributeArgumentSyntax> arguments)
    {
        for (var i = 0; i < arguments.Count; i++)
        {
            var argument = arguments[i];
            if (argument.NameColon is { } nameColon)
            {
                if (nameColon.Name.Identifier.ValueText == TimeoutMillisecondsParameterName)
                {
                    return true;
                }
            }
            else if (argument.NameEquals is null
                && (i >= TimedAttributeCultureOrdinal
                    || (i == TimedAttributeTimeoutOrdinal && argument.Expression is LiteralExpressionSyntax { RawKind: (int)SyntaxKind.NumericLiteralExpression })))
            {
                return true;
            }

            if (ContainsNonBacktrackingFlag(argument.Expression))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether a target-typed <c>new(...)</c> first argument can never convert to the <c>string</c> pattern.</summary>
    /// <param name="expression">The first argument expression.</param>
    /// <returns><see langword="true"/> for a numeric, character, or Boolean literal.</returns>
    private static bool CannotBeRegexPattern(ExpressionSyntax expression) =>
        expression.RawKind is (int)SyntaxKind.NumericLiteralExpression
            or (int)SyntaxKind.CharacterLiteralExpression
            or (int)SyntaxKind.TrueLiteralExpression
            or (int)SyntaxKind.FalseLiteralExpression;

    /// <summary>
    /// Returns whether a target-typed <c>new(...)</c> initializes a declaration or arrow body whose written type cannot be
    /// <c>Regex</c>: a generic, predefined, array, or tuple type, or a qualified name ending in another identifier. A bare
    /// identifier other than <c>Regex</c> is still bound, because a using alias can name <c>Regex</c> differently.
    /// </summary>
    /// <param name="creation">The target-typed creation.</param>
    /// <returns><see langword="true"/> when the written target type rules out <c>Regex</c>.</returns>
    private static bool TargetIsNamedNonRegexType(ImplicitObjectCreationExpressionSyntax creation)
    {
        var type = creation.Parent switch
        {
            EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax declaration } } => declaration.Type,
            EqualsValueClauseSyntax { Parent: PropertyDeclarationSyntax property } => property.Type,
            ArrowExpressionClauseSyntax { Parent: MethodDeclarationSyntax method } => method.ReturnType,
            ArrowExpressionClauseSyntax { Parent: PropertyDeclarationSyntax property } => property.Type,
            _ => null,
        };

        if (type is NullableTypeSyntax nullable)
        {
            type = nullable.ElementType;
        }

        return type switch
        {
            null or IdentifierNameSyntax => false,
            QualifiedNameSyntax qualified => qualified.Right is not IdentifierNameSyntax { Identifier.ValueText: RegexTypeName },
            AliasQualifiedNameSyntax aliasQualified => aliasQualified.Name is not IdentifierNameSyntax { Identifier.ValueText: RegexTypeName },
            _ => true,
        };
    }

    /// <summary>Returns whether the bound member's containing type declares a same-named overload that takes a match timeout.</summary>
    /// <param name="method">The bound constructor or static method.</param>
    /// <param name="timeSpanType">The <c>TimeSpan</c> type resolved for the compilation.</param>
    /// <returns><see langword="true"/> when a timed overload exists.</returns>
    private static bool HasTimedOverload(IMethodSymbol method, INamedTypeSymbol timeSpanType)
    {
        foreach (var member in method.ContainingType.GetMembers(method.Name))
        {
            if (member is IMethodSymbol { DeclaredAccessibility: Accessibility.Public } overload
                && overload.IsStatic == method.IsStatic
                && HasTimeoutParameter(overload, timeSpanType))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether a member takes a match timeout, as a <c>TimeSpan</c> or as <c>matchTimeoutMilliseconds</c>.</summary>
    /// <param name="method">The constructor or static method.</param>
    /// <param name="timeSpanType">The <c>TimeSpan</c> type resolved for the compilation.</param>
    /// <returns><see langword="true"/> when a timeout parameter is present.</returns>
    private static bool HasTimeoutParameter(IMethodSymbol method, INamedTypeSymbol timeSpanType)
    {
        var parameters = method.Parameters;
        for (var i = 0; i < parameters.Length; i++)
        {
            if (parameters[i].Name == TimeoutMillisecondsParameterName
                || SymbolEqualityComparer.Default.Equals(parameters[i].Type, timeSpanType))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether the options provably leave the backtracking engine in use.</summary>
    /// <param name="model">The semantic model.</param>
    /// <param name="optionsExpression">The options argument expression, or <see langword="null"/> when absent.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns><see langword="true"/> when no options are supplied, or a constant options value lacks <c>NonBacktracking</c>.</returns>
    private static bool OptionsAllowBacktracking(SemanticModel model, ExpressionSyntax? optionsExpression, CancellationToken cancellationToken)
    {
        if (optionsExpression is null)
        {
            return true;
        }

        // A non-constant options value cannot be proven free of NonBacktracking, so stay silent to avoid a false positive.
        return model.GetConstantValue(optionsExpression, cancellationToken) is { HasValue: true, Value: int options }
            && (options & NonBacktrackingOption) == 0;
    }

    /// <summary>Returns the ordinal of a method's <c>RegexOptions</c> parameter.</summary>
    /// <param name="method">The bound constructor or static method.</param>
    /// <param name="optionsType">The <c>RegexOptions</c> type resolved for the compilation.</param>
    /// <returns>The zero-based ordinal, or -1 when there is no options parameter.</returns>
    private static int GetOptionsOrdinal(IMethodSymbol method, INamedTypeSymbol optionsType)
    {
        var parameters = method.Parameters;
        for (var i = 0; i < parameters.Length; i++)
        {
            if (SymbolEqualityComparer.Default.Equals(parameters[i].Type, optionsType))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>Returns whether a name is one of the guarded static <c>Regex</c> methods.</summary>
    /// <param name="name">The candidate method name.</param>
    /// <returns><see langword="true"/> for the pattern methods, <c>Count</c>, <c>EnumerateMatches</c>, or <c>EnumerateSplits</c>.</returns>
    private static bool IsGuardedStaticMethodName(string name) =>
        RegexCallSyntax.IsPatternMethodName(name) || name is "Count" or "EnumerateMatches" or "EnumerateSplits";
}
