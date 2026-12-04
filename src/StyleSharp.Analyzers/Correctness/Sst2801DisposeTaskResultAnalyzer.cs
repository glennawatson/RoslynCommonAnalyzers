// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Await the disposable result before using it (SST2801).</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2801DisposeTaskResultAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The diagnostic for this rule.</summary>
    private static readonly DiagnosticDescriptor Rule = DescriptorFactory.Create(
        "SST2801",
        "Await the disposable result before using it",
        "This using disposes the task, not its disposable result",
        "Correctness",
        "Using a Task<T> directly disposes the task rather than the resource returned as its result.");

    /// <summary>The descriptors the analyzer can report.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(Rule);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.UsingStatement, SyntaxKind.LocalDeclarationStatement);
    }

    /// <summary>Checks the expressions that a synchronous using will dispose.</summary>
    /// <param name="context">The using statement or local declaration.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is UsingStatementSyntax { AwaitKeyword.RawKind: 0, Expression: { } resource })
        {
            AnalyzeResource(context, resource);
            return;
        }

        var declaration = context.Node switch
        {
            UsingStatementSyntax { AwaitKeyword.RawKind: 0 } statement => statement.Declaration,
            LocalDeclarationStatementSyntax { UsingKeyword.RawKind: not 0, AwaitKeyword.RawKind: 0 } local => local.Declaration,
            _ => null,
        };
        if (declaration is null)
        {
            return;
        }

        foreach (var variable in declaration.Variables)
        {
            if (variable.Initializer is { Value: var value })
            {
                AnalyzeResource(context, value);
            }
        }
    }

    /// <summary>Reports a task whose result owns a disposable resource.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="resource">The resource expression as written.</param>
    private static void AnalyzeResource(in SyntaxNodeAnalysisContext context, ExpressionSyntax resource)
    {
        if (ExpressionShapes.WalkDownParentheses(resource) is AwaitExpressionSyntax
            || context.SemanticModel.GetTypeInfo(resource, context.CancellationToken).Type is not INamedTypeSymbol { TypeArguments: [var result] } task
            || !TaskNamespaceTypes.IsNamed(task, nameof(Task))
            || !HasDisposalContract(result))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule, resource.GetLocation()));
    }

    /// <summary>Checks whether a resource can be disposed through either disposal interface.</summary>
    /// <param name="type">The resource type.</param>
    /// <returns>True when the resource has a framework disposal contract.</returns>
    private static bool HasDisposalContract(ITypeSymbol type)
    {
        if (IsDisposable(type))
        {
            return true;
        }

        foreach (var contract in type.AllInterfaces)
        {
            if (IsDisposable(contract))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Matches either framework disposal interface.</summary>
    /// <param name="type">The resource type or implemented interface.</param>
    /// <returns>True when the type is a disposal interface.</returns>
    private static bool IsDisposable(ITypeSymbol type) =>
        type.SpecialType == SpecialType.System_IDisposable
        || type is
        {
            Name: "IAsyncDisposable",
            TypeKind: TypeKind.Interface,
            ContainingType: null,
            ContainingNamespace: { Name: nameof(System), ContainingNamespace.IsGlobalNamespace: true },
        };
}
