// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Suggests <c>[]</c> for empty standard collection creations (SST2100).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2100EmptyCollectionExpressionAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(CollectionExpressionRules.UseEmptyCollectionExpression);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        CompilationStateRegistration.RegisterSyntaxNodeAction(
            context,
            static compilation => new LazyCompilationValue<INamedTypeSymbol[]>(compilation, CollectionExpressionHelper.ResolveTargets),
            Analyze,
            SyntaxKind.InvocationExpression,
            SyntaxKind.ObjectCreationExpression,
            SyntaxKind.ArrayCreationExpression);
    }

    /// <summary>Reports an accepted empty collection creation.</summary>
    /// <param name="context">The syntax context.</param>
    /// <param name="targets">The accepted target definitions resolved on first demand.</param>
    private static void Analyze(in SyntaxNodeAnalysisContext context, LazyCompilationValue<INamedTypeSymbol[]> targets)
    {
        var expression = (ExpressionSyntax)context.Node;
        if (!CollectionExpressionHelper.IsLanguageSupported(expression)
            || !IsEmptyCandidate(expression)
            || !HasAcceptedTarget(context, expression, targets))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(CollectionExpressionRules.UseEmptyCollectionExpression, expression.GetLocation()));
    }

    /// <summary>Checks the target context before resolving any named collection definitions.</summary>
    /// <param name="context">The syntax context.</param>
    /// <param name="expression">The empty collection candidate.</param>
    /// <param name="targets">The collection definitions resolved on first demand.</param>
    /// <returns>Whether the candidate has an accepted explicit target type.</returns>
    private static bool HasAcceptedTarget(in SyntaxNodeAnalysisContext context, ExpressionSyntax expression, LazyCompilationValue<INamedTypeSymbol[]> targets)
    {
        if (!CollectionExpressionHelper.TryGetConvertedTypeWithExplicitTarget(context, expression, out var converted))
        {
            return false;
        }

        if (converted is IArrayTypeSymbol { Rank: 1 })
        {
            return true;
        }

        if (converted is not INamedTypeSymbol named)
        {
            return false;
        }

        foreach (var target in targets.Get())
        {
            if (SymbolEqualityComparer.Default.Equals(target, named.OriginalDefinition))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether an expression is syntactically an empty collection creation.</summary>
    /// <param name="expression">The expression.</param>
    /// <returns><see langword="true"/> for an empty candidate.</returns>
    private static bool IsEmptyCandidate(ExpressionSyntax expression) => expression switch
    {
        // Only InvocationExpression, ObjectCreationExpression and ArrayCreationExpression are registered.
        InvocationExpressionSyntax invocation => IsEmptyInvocation(invocation),
        ObjectCreationExpressionSyntax creation => creation is { ArgumentList.Arguments.Count: 0, Initializer: null },
        _ => IsEmptyArray((ArrayCreationExpressionSyntax)expression)
    };

    /// <summary>Returns whether an invocation is <c>Array.Empty</c> or <c>Enumerable.Empty</c>.</summary>
    /// <param name="invocation">The invocation.</param>
    /// <returns><see langword="true"/> for a supported empty factory.</returns>
    private static bool IsEmptyInvocation(InvocationExpressionSyntax invocation)
    {
        if (invocation.ArgumentList.Arguments.Count != 0
            || invocation.Expression is not MemberAccessExpressionSyntax { Name: GenericNameSyntax { Identifier.Text: "Empty", TypeArgumentList.Arguments.Count: 1 } } access)
        {
            return false;
        }

        return access.Expression is IdentifierNameSyntax { Identifier.Text: "Array" or "Enumerable" }
            or MemberAccessExpressionSyntax { Name.Identifier.Text: "Array" or "Enumerable" };
    }

    /// <summary>Returns whether an array creation is empty.</summary>
    /// <param name="array">The array creation.</param>
    /// <returns><see langword="true"/> for an empty initializer or zero length.</returns>
    private static bool IsEmptyArray(ArrayCreationExpressionSyntax array) =>
        array.Initializer is { Expressions.Count: 0 }
            || (array.Type.RankSpecifiers is [{ Rank: 1, Sizes: [LiteralExpressionSyntax literal] }]
              && literal.Token.ValueText.AsSpan().SequenceEqual("0".AsSpan()));
}
