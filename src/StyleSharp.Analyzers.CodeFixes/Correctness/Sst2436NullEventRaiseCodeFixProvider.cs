// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>
/// Replaces the null argument of an event raise with the value subscribers expect (SST2436): a null sender
/// becomes the object that owns the event (<c>this</c>, or the receiver it was raised through), and a null args
/// becomes <c>EventArgs.Empty</c>.
/// </summary>
/// <remarks>
/// The args fix is only offered when the delegate's event-args parameter is exactly <see cref="EventArgs"/>:
/// a custom args type may have no parameterless construction, and a fix that produced code which did not
/// compile would be worse than none. The reported null keeps its trivia when it is swapped.
/// </remarks>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sst2436NullEventRaiseCodeFixProvider))]
[Shared]
public sealed class Sst2436NullEventRaiseCodeFixProvider : CodeFixProvider
{
    /// <summary>The parameter count of the <c>(object sender, EventArgs args)</c> event-handler shape.</summary>
    private const int EventHandlerParameterCount = 2;

    /// <summary>Batches this fix's edits across a document.</summary>
    private static readonly BatchEditFixAllProvider FixAll = new(TryRewrite);

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArrays.Of(CorrectnessRules.NullEventRaise.Id);

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => FixAll;

    /// <inheritdoc/>
    public override Task RegisterCodeFixesAsync(CodeFixContext context) =>
        ReplaceNodeCodeFix.RegisterAsync(
            context,
            static (root, model, diagnostic) => TryRewrite(root, model, diagnostic) is null ? null : TitleFor(root, diagnostic),
            static _ => nameof(Sst2436NullEventRaiseCodeFixProvider),
            TryRewrite);

    /// <summary>Resolves the reported null argument and replaces it with <c>this</c> or <c>EventArgs.Empty</c>.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="model">The semantic model for the document.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>The node to replace, or <see langword="null"/> when the fix is unsafe or the shape no longer matches.</returns>
    private static NodeReplacement? TryRewrite(SyntaxNode root, SemanticModel model, Diagnostic diagnostic)
    {
        var (argument, index) = FindArgument(root, diagnostic);
        if (argument is null)
        {
            return null;
        }

        ExpressionSyntax replacement;
        if (index == 0)
        {
            if (SenderFor(argument) is not { } sender)
            {
                return null;
            }

            replacement = sender;
        }
        else if (index == 1 && ArgsParameterIsExactlyEventArgs(argument, model))
        {
            replacement = SyntaxFactory.MemberAccessExpression(
                SyntaxKind.SimpleMemberAccessExpression,
                SyntaxFactory.IdentifierName(nameof(EventArgs)),
                SyntaxFactory.IdentifierName("Empty"));
        }
        else
        {
            return null;
        }

        var original = argument.Expression;
        return new NodeReplacement(original, replacement.WithTriviaFrom(original));
    }

    /// <summary>Builds the code-action title for the reported argument.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>The title.</returns>
    private static string TitleFor(SyntaxNode root, Diagnostic diagnostic)
    {
        var (argument, index) = FindArgument(root, diagnostic);
        return index == 0 && argument is not null && SenderFor(argument) is { } sender
            ? $"Pass '{sender}' as the sender"
            : "Pass 'EventArgs.Empty' as the event args";
    }

    /// <summary>Builds the sender for a raise: the object that owns the raised event.</summary>
    /// <param name="argument">The reported sender argument.</param>
    /// <returns>
    /// <c>this</c> for an event read without a receiver or through <c>this</c>, a copy of a simple receiver such as
    /// <c>target</c> or <c>owner.Child</c>, or <see langword="null"/> when the receiver has side effects.
    /// </returns>
    /// <remarks>
    /// <c>this</c> is only right when the event belongs to the current instance: an event raised through another
    /// object belongs to that object, and a static method has no <c>this</c> at all.
    /// </remarks>
    private static ExpressionSyntax? SenderFor(ArgumentSyntax argument)
    {
        // FindArgument only returns an argument whose parent is an argument list.
        if (argument.Parent!.Parent is not InvocationExpressionSyntax invocation)
        {
            return null;
        }

        var eventExpression = invocation.Expression switch
        {
            MemberAccessExpressionSyntax access => access.Expression,
            MemberBindingExpressionSyntax when invocation.Parent is ConditionalAccessExpressionSyntax conditional => conditional.Expression,
            _ => null,
        };

        return eventExpression switch
        {
            IdentifierNameSyntax => SyntaxFactory.ThisExpression(),
            MemberAccessExpressionSyntax { Expression: var owner } when IsSimpleReceiver(owner) => owner.WithoutTrivia(),
            _ => null,
        };
    }

    /// <summary>Returns whether a receiver can be repeated without changing what the code does.</summary>
    /// <param name="expression">The receiver.</param>
    /// <returns><see langword="true"/> for <c>this</c>, a name, or a chain of member accesses on one.</returns>
    private static bool IsSimpleReceiver(ExpressionSyntax expression) => expression switch
    {
        ThisExpressionSyntax or IdentifierNameSyntax => true,
        MemberAccessExpressionSyntax { RawKind: (int)SyntaxKind.SimpleMemberAccessExpression } access => IsSimpleReceiver(access.Expression),
        _ => false,
    };

    /// <summary>Resolves the reported null to its argument and position in the call.</summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="diagnostic">The diagnostic to resolve.</param>
    /// <returns>The argument and its index, or a null argument when the shape no longer matches.</returns>
    private static PositionedArgument FindArgument(SyntaxNode root, Diagnostic diagnostic) =>
        root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<ArgumentSyntax>() is not { } argument
            || argument.Parent is not ArgumentListSyntax list
            ? new(null, -1)
            : new(argument, list.Arguments.IndexOf(argument));

    /// <summary>Returns whether the delegate's event-args parameter is exactly <see cref="EventArgs"/>.</summary>
    /// <param name="argument">The reported args argument.</param>
    /// <param name="model">The semantic model for the document.</param>
    /// <returns><see langword="true"/> when <c>EventArgs.Empty</c> is a compiling replacement.</returns>
    /// <remarks><see cref="FindArgument"/> only returns an argument whose parent is an argument list.</remarks>
    private static bool ArgsParameterIsExactlyEventArgs(ArgumentSyntax argument, SemanticModel model) =>
        argument.Parent!.Parent is InvocationExpressionSyntax invocation
            && model.GetSymbolInfo(invocation).Symbol is IMethodSymbol { Parameters.Length: EventHandlerParameterCount } invoke
            && SymbolEqualityComparer.Default.Equals(invoke.Parameters[1].Type, model.Compilation.GetTypeByMetadataName("System.EventArgs"));
}
