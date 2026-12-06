// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers;

/// <summary>
/// Moves an exception passed as a message value into the exception argument (SST2439), dropping the value and
/// the placeholder it filled so the exception's full detail reaches the sink.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sst2439ExceptionAsTemplateArgumentCodeFixProvider))]
[Shared]
public sealed class Sst2439ExceptionAsTemplateArgumentCodeFixProvider : CodeFixProvider
{
    /// <summary>Batches this fix's edits across a document.</summary>
    private static readonly BatchEditFixAllProvider FixAll = new(TryRewrite);

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArrays.Of(CorrectnessRules.ExceptionAsTemplateArgument.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => FixAll;

    /// <inheritdoc/>
    public override Task RegisterCodeFixesAsync(CodeFixContext context) =>
        ReplaceNodeCodeFix.RegisterAsync(
            context,
            "Pass the exception as the exception argument",
            nameof(Sst2439ExceptionAsTemplateArgumentCodeFixProvider),
            CanRewrite,
            TryRewrite);

    /// <summary>Checks applicability without constructing replacement syntax.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>Whether the reported shape can be rewritten.</returns>
    private static bool CanRewrite(SyntaxNode root, Diagnostic diagnostic) =>
        root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<ArgumentSyntax>()is { Parent: ArgumentListSyntax { Parent: InvocationExpressionSyntax } list } argument
            && DiagnosticPropertyReader.TryGetInt32(diagnostic, LoggerCallAnalyzer.InsertIndexKey, out var insertIndex)
            && DiagnosticPropertyReader.TryGetInt32(diagnostic, LoggerCallAnalyzer.TailStartKey, out _)
            && insertIndex >= 0
            && insertIndex < list.Arguments.Count;

    /// <summary>Resolves the reported exception value and hoists it into the exception argument.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>The node replacement, or <see langword="null"/> when the reported shape no longer matches.</returns>
    private static NodeReplacement? TryRewrite(SyntaxNode root, Diagnostic diagnostic)
    {
        if (root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<ArgumentSyntax>() is not { } argument
            || argument.Parent is not ArgumentListSyntax { Parent: InvocationExpressionSyntax invocation } list
            || !DiagnosticPropertyReader.TryGetInt32(diagnostic, LoggerCallAnalyzer.InsertIndexKey, out var insertIndex)
            || !DiagnosticPropertyReader.TryGetInt32(diagnostic, LoggerCallAnalyzer.TailStartKey, out var tailStart))
        {
            return null;
        }

        // A batch edit nested in the arguments leaves the call's argument count unchanged, so a rewrite that
        // fitted the original call fits the updated one too.
        var removeIndex = list.Arguments.IndexOf(argument);
        return Apply(invocation, insertIndex, removeIndex, tailStart) is { } rewritten
            ? new NodeReplacement(
                invocation,
                rewritten,
                current => Apply((InvocationExpressionSyntax)current, insertIndex, removeIndex, tailStart)!)
            : null;
    }

    /// <summary>Hoists the value at a position into the exception argument.</summary>
    /// <param name="invocation">The logging call.</param>
    /// <param name="insertIndex">The position the exception argument is inserted at.</param>
    /// <param name="removeIndex">The exception value's position, which is in the call's own argument list.</param>
    /// <param name="tailStart">The first value argument's position.</param>
    /// <returns>The rewritten call, or <see langword="null"/> when the insert position is out of range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static InvocationExpressionSyntax? Apply(InvocationExpressionSyntax invocation, int insertIndex, int removeIndex, int tailStart) =>
        LoggerExceptionHoist.Rewrite(invocation, invocation.ArgumentList.Arguments[removeIndex].Expression, insertIndex, removeIndex, tailStart);
}
