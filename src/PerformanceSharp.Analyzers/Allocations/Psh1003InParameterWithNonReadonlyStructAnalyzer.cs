// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Reports <c>in</c> and <c>ref readonly</c> parameters of structs that are not readonly (PSH1003).
/// The rule checks the declaration, not whether a member call in the body makes a defensive copy.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Psh1003InParameterWithNonReadonlyStructAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(AllocationRules.InParameterWithNonReadonlyStruct);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterSyntaxNodeAction(AnalyzeParameter, SyntaxKind.Parameter);
    }

    /// <summary>Reports PSH1003 for a readonly-reference parameter whose struct type is not readonly.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    private static void AnalyzeParameter(SyntaxNodeAnalysisContext context)
    {
        var parameter = (ParameterSyntax)context.Node;
        if (!IsReadonlyReferenceParameter(parameter.Modifiers))
        {
            return;
        }

        if (context.SemanticModel.GetDeclaredSymbol(parameter, context.CancellationToken) is not
            { Type: INamedTypeSymbol { TypeKind: TypeKind.Struct, SpecialType: SpecialType.None, IsReadOnly: false } type })
        {
            return;
        }

        context.ReportDiagnostic(DiagnosticHelper.Create(
            AllocationRules.InParameterWithNonReadonlyStruct,
            parameter.Identifier.GetLocation(),
            parameter.Identifier.ValueText,
            type.ToMinimalDisplayString(context.SemanticModel, parameter.SpanStart)));
    }

    /// <summary>Returns whether a parameter modifier list contains <c>in</c> or the <c>ref readonly</c> pair.</summary>
    /// <param name="modifiers">The parameter modifier list.</param>
    /// <returns><see langword="true"/> when the parameter is passed by readonly reference.</returns>
    private static bool IsReadonlyReferenceParameter(in SyntaxTokenList modifiers)
    {
        var hasRef = false;
        var hasReadonly = false;
        for (var i = 0; i < modifiers.Count; i++)
        {
            switch (modifiers[i].Kind())
            {
                case SyntaxKind.InKeyword:
                    return true;

                case SyntaxKind.RefKeyword:
                    {
                        hasRef = true;
                        break;
                    }

                case SyntaxKind.ReadOnlyKeyword:
                    {
                        hasReadonly = true;
                        break;
                    }

                default:
                    break;
            }
        }

        return hasRef && hasReadonly;
    }
}
