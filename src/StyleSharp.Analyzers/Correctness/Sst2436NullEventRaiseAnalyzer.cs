// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers;

/// <summary>
/// Reports an instance event raised with a null sender or null event args (SST2436):
/// <c>Changed?.Invoke(null, e)</c> or <c>Changed?.Invoke(this, null)</c>. Every subscriber that reads the
/// value it was handed throws a <see cref="NullReferenceException"/>, and the stack trace lands in the
/// subscriber rather than the code that raised the event.
/// </summary>
/// <remarks>
/// The prepass ends analysis for almost every call before the semantic model is touched: the invocation must
/// have exactly two arguments, name <c>Invoke</c>, and pass a syntactic null literal (<c>null</c> or
/// <c>null!</c>). Only then does the rule bind, confirm the target is a delegate <c>Invoke</c> of the
/// <c>(object sender, EventArgs args)</c> shape whose receiver is an event, and check the exemptions: a static
/// event may take a null sender, and <c>EventArgs.Empty</c> is the fix rather than the bug. <c>System.EventArgs</c>
/// is resolved only after an invocation passes the syntax checks.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst2436NullEventRaiseAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The name a delegate invocation must carry to be an event raise.</summary>
    private const string InvokeName = "Invoke";

    /// <summary>The message clause for the sender role.</summary>
    private const string SenderRole = "sender";

    /// <summary>The message clause for the event-args role.</summary>
    private const string EventArgsRole = "event args";

    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(CorrectnessRules.NullEventRaise);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        CompilationStateRegistration.RegisterSyntaxNodeAction(
            context,
            static compilation => new LazyMetadataType(compilation, "System.EventArgs"),
            Analyze,
            SyntaxKind.InvocationExpression);
    }

    /// <summary>Analyzes one invocation for a null-sender or null-args event raise.</summary>
    /// <param name="context">The syntax node context.</param>
    /// <param name="eventTypes">The event-args type cache for this compilation.</param>
    private static void Analyze(in SyntaxNodeAnalysisContext context, LazyMetadataType eventTypes)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;
        var arguments = invocation.ArgumentList.Arguments;
        if (arguments.Count != 2 || InvokedName(invocation) != InvokeName)
        {
            return;
        }

        var senderIsNull = IsNullLiteral(arguments[0].Expression);
        var argsIsNull = IsNullLiteral(arguments[1].Expression);
        if (!senderIsNull && !argsIsNull)
        {
            return;
        }

        if (eventTypes.Get() is not { } eventArgsType
            || !TryGetRaisedEvent(context, invocation, eventArgsType, out var raisedEvent, out var invoke))
        {
            return;
        }

        ReportNullArguments(context, invocation, arguments, raisedEvent, invoke, eventArgsType);
    }

    /// <summary>Reports null sender and event-args values after the event has been bound.</summary>
    /// <param name="context">The syntax node context.</param>
    /// <param name="invocation">The raising invocation.</param>
    /// <param name="arguments">The two event invocation arguments.</param>
    /// <param name="raisedEvent">The event being raised.</param>
    /// <param name="invoke">The bound delegate invocation.</param>
    /// <param name="eventArgsType">The resolved System.EventArgs type.</param>
    private static void ReportNullArguments(
        in SyntaxNodeAnalysisContext context,
        InvocationExpressionSyntax invocation,
        SeparatedSyntaxList<ArgumentSyntax> arguments,
        IEventSymbol raisedEvent,
        IMethodSymbol invoke,
        INamedTypeSymbol eventArgsType)
    {
        if (IsNullLiteral(arguments[0].Expression) && !raisedEvent.IsStatic)
        {
            context.ReportDiagnostic(DiagnosticHelper.Create(
                CorrectnessRules.NullEventRaise,
                arguments[0].Expression.GetLocation(),
                raisedEvent.Name,
                SenderRole,
                IsRaisedOnThis(invocation) ? "this" : "the object that owns the event"));
        }

        if (!IsNullLiteral(arguments[1].Expression))
        {
            return;
        }

        var suggestion = SymbolEqualityComparer.Default.Equals(invoke.Parameters[1].Type, eventArgsType)
            ? "EventArgs.Empty"
            : "a real event-args instance";
        context.ReportDiagnostic(DiagnosticHelper.Create(
            CorrectnessRules.NullEventRaise,
            arguments[1].Expression.GetLocation(),
            raisedEvent.Name,
            EventArgsRole,
            suggestion));
    }

    /// <summary>Binds an invocation to the event it raises when it is a well-formed event-handler <c>Invoke</c>.</summary>
    /// <param name="context">The syntax node context.</param>
    /// <param name="invocation">The invocation.</param>
    /// <param name="eventArgsType">The resolved <c>System.EventArgs</c> symbol.</param>
    /// <param name="raisedEvent">The event being raised, when the call is an event raise.</param>
    /// <param name="invoke">The bound delegate <c>Invoke</c>, when the call is an event raise.</param>
    /// <returns><see langword="true"/> when the invocation raises an instance-or-static event.</returns>
    private static bool TryGetRaisedEvent(
        in SyntaxNodeAnalysisContext context,
        InvocationExpressionSyntax invocation,
        INamedTypeSymbol eventArgsType,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out IEventSymbol? raisedEvent,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out IMethodSymbol? invoke)
    {
        raisedEvent = null;
        invoke = null;

        if (context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol is not IMethodSymbol { MethodKind: MethodKind.DelegateInvoke } bound
            || !IsEventArgsShape(bound, eventArgsType))
        {
            return false;
        }

        if (context.SemanticModel.GetSymbolInfo(GetReceiver(invocation), context.CancellationToken).Symbol is not IEventSymbol boundEvent)
        {
            return false;
        }

        raisedEvent = boundEvent;
        invoke = bound;
        return true;
    }

    /// <summary>Returns whether a delegate <c>Invoke</c> has the <c>(object sender, EventArgs args)</c> shape.</summary>
    /// <param name="invoke">The bound delegate invoke method.</param>
    /// <param name="eventArgsType">The resolved <c>System.EventArgs</c> symbol.</param>
    /// <returns><see langword="true"/> when the delegate is an event handler shape.</returns>
    private static bool IsEventArgsShape(IMethodSymbol invoke, INamedTypeSymbol eventArgsType)
    {
        var parameters = invoke.Parameters;
        return parameters.Length == 2
            && parameters[0].Type.SpecialType == SpecialType.System_Object
            && TypeRelations.IsOrDerivesFrom(parameters[1].Type, eventArgsType);
    }

    /// <summary>Reads the invoked member's simple name without binding.</summary>
    /// <param name="invocation">The invocation.</param>
    /// <returns>The member name, or <see langword="null"/> when the call is not a member access.</returns>
    private static string? InvokedName(InvocationExpressionSyntax invocation) => invocation.Expression switch
    {
        MemberAccessExpressionSyntax memberAccess => memberAccess.Name.Identifier.ValueText,
        MemberBindingExpressionSyntax memberBinding => memberBinding.Name.Identifier.ValueText,
        _ => null,
    };

    /// <summary>Returns whether the raised event is read from the current instance, so <c>this</c> is its sender.</summary>
    /// <param name="invocation">The raising invocation.</param>
    /// <returns><see langword="true"/> for <c>Changed?.Invoke</c> and <c>this.Changed?.Invoke</c>.</returns>
    /// <remarks>Runs only on the report path, to word the suggestion.</remarks>
    private static bool IsRaisedOnThis(InvocationExpressionSyntax invocation) =>
        GetReceiver(invocation) is IdentifierNameSyntax or MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax };

    /// <summary>Finds the expression the event delegate is read from.</summary>
    /// <param name="invocation">The invocation.</param>
    /// <returns>The receiver expression.</returns>
    /// <remarks>
    /// Only reached once <see cref="InvokedName"/> has matched, so the call is a member access or a member
    /// binding, and a member binding only parses inside a conditional access.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ExpressionSyntax GetReceiver(InvocationExpressionSyntax invocation) =>
        invocation.Expression is MemberAccessExpressionSyntax memberAccess
            ? memberAccess.Expression
            : invocation.FirstAncestorOrSelf<ConditionalAccessExpressionSyntax>()!.Expression;

    /// <summary>Returns whether an expression is a syntactic null literal, seeing through <c>null!</c> and parentheses.</summary>
    /// <param name="expression">The expression to test.</param>
    /// <returns><see langword="true"/> when the expression is written as null.</returns>
    private static bool IsNullLiteral(ExpressionSyntax expression) => expression switch
    {
        LiteralExpressionSyntax { RawKind: (int)SyntaxKind.NullLiteralExpression } => true,
        ParenthesizedExpressionSyntax parenthesized => IsNullLiteral(parenthesized.Expression),
        PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression } suppressed => IsNullLiteral(suppressed.Operand),
        _ => false,
    };
}
