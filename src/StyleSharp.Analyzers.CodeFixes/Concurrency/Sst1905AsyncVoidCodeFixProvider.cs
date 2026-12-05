// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Formatting;
using Microsoft.CodeAnalysis.Simplification;

namespace StyleSharp.Analyzers;

/// <summary>
/// Changes an <c>async void</c> method or local function to return <c>Task</c> (SST1905), so callers can
/// await it and its exceptions become observable. The lambda form is not fixed — the delegate type is the
/// caller's to change, not this rewrite's.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sst1905AsyncVoidCodeFixProvider))]
[Shared]
public sealed class Sst1905AsyncVoidCodeFixProvider : CodeFixProvider
{
    /// <summary>Batches this fix's edits across a document.</summary>
    private static readonly BatchEditFixAllProvider FixAll = new(TryRewrite);

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArrays.Of(ConcurrencyRules.DoNotUseAsyncVoid.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => FixAll;

    /// <inheritdoc/>
    public override Task RegisterCodeFixesAsync(CodeFixContext context) =>
        ReplaceNodeCodeFix.RegisterAsync(context, "Return Task instead of void", nameof(Sst1905AsyncVoidCodeFixProvider), CanRewrite, TryRewrite);

    /// <summary>Checks applicability without constructing replacement syntax.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>Whether the reported shape can be rewritten.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool CanRewrite(SyntaxNode root, Diagnostic diagnostic) =>
        FindVoidReturnType(root, diagnostic) is not null;

    /// <summary>Resolves the reported member's <c>void</c> return type and builds its <c>Task</c> replacement.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>The nodes to swap, or <see langword="null"/> for the lambda form.</returns>
    private static NodeReplacement? TryRewrite(SyntaxNode root, Diagnostic diagnostic)
    {
        if (FindVoidReturnType(root, diagnostic) is not { } returnType)
        {
            return null;
        }

        var task = SyntaxFactory.ParseTypeName("global::System.Threading.Tasks.Task")
            .WithTriviaFrom(returnType)
            .WithAdditionalAnnotations(Simplifier.Annotation, Formatter.Annotation);
        return new NodeReplacement(returnType, task);
    }

    /// <summary>Finds the <c>void</c> return type of a reported method or local function that may change.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>The return type, or <see langword="null"/> when there is nothing the fix may rewrite.</returns>
    private static TypeSyntax? FindVoidReturnType(SyntaxNode root, Diagnostic diagnostic)
    {
        // A member used as a method group may be converted to a void-returning delegate, which a Task return breaks.
        if (diagnostic.Properties.ContainsKey(Sst1905AsyncVoidAnalyzer.UsedAsMethodGroupKey))
        {
            return null;
        }

        var returnType = root.FindNode(diagnostic.Location.SourceSpan) switch
        {
            MethodDeclarationSyntax method => method.ReturnType,
            LocalFunctionStatementSyntax localFunction => localFunction.ReturnType,
            _ => null,
        };
        return returnType is PredefinedTypeSyntax { Keyword.RawKind: (int)SyntaxKind.VoidKeyword } ? returnType : null;
    }
}
