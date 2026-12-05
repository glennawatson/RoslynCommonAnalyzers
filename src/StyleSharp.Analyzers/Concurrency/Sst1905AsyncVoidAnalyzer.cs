// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers;

/// <summary>
/// Reports an <c>async void</c> method, lambda, or local function that is not a genuine event handler
/// (SST1905). An async void member hands control back at the first <c>await</c> with no task to wait
/// on, and any exception its body throws is raised on the resuming thread with no one to catch it —
/// which on the thread pool ends the process.
/// </summary>
/// <remarks>
/// <para>
/// The exemption is decided by shape, not by declaration kind. A member whose delegate is the standard
/// <c>(object sender, TEventArgs e)</c> event-handler shape has no return value to give a <c>Task</c>
/// back through and is left alone; a method that overrides or implements a <c>void</c> member cannot
/// change that signature and is left alone. Every other void-returning delegate — <c>Action</c>,
/// <c>Action&lt;T&gt;</c>, a custom void delegate — is the fire-and-forget lambda that crashes
/// processes, and is reported.
/// </para>
/// <para>
/// The clean path is a token test: a member declaration must carry the <c>async</c> modifier and a
/// <c>void</c> return, which rejects every non-async member for free. The semantic model is only
/// touched for a lambda's converted delegate type and the event-handler exemption, and only after the
/// tokens match.
/// </para>
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Sst1905AsyncVoidAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The descriptors this analyzer reports, built once rather than on every access.</summary>
    private static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnosticsValue = ImmutableArrays.Of(ConcurrencyRules.DoNotUseAsyncVoid);

    /// <summary>The properties marking a member used as a method group, built once.</summary>
    private static readonly ImmutableDictionary<string, string?> MethodGroupProperties =
        ImmutableDictionary<string, string?>.Empty.Add(UsedAsMethodGroupKey, null);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => SupportedDiagnosticsValue;

    /// <summary>Gets the property key the code fix reads to stay away from a member used as a method group.</summary>
    internal static string UsedAsMethodGroupKey => "SST1905.UsedAsMethodGroup";

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        CompilationStateRegistration.RegisterSyntaxNodeActions(
            context,
            static compilation => new AsyncVoidState(compilation),
            new(AnalyzeMethod, [SyntaxKind.MethodDeclaration]),
            new(AnalyzeLocalFunction, [SyntaxKind.LocalFunctionStatement]),
            new(AnalyzeLambda, [SyntaxKind.SimpleLambdaExpression, SyntaxKind.ParenthesizedLambdaExpression, SyntaxKind.AnonymousMethodExpression]));
    }

    /// <summary>Reports an <c>async void</c> method that is not an event handler or an inherited signature.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="state">The per-compilation state.</param>
    private static void AnalyzeMethod(in SyntaxNodeAnalysisContext context, AsyncVoidState state)
    {
        var method = (MethodDeclarationSyntax)context.Node;
        if (!AsyncVoidMethodGroupIndex.IsAsyncVoid(method))
        {
            return;
        }

        if (context.SemanticModel.GetDeclaredSymbol(method, context.CancellationToken) is not { } symbol
            || IsEventHandlerShape(symbol, state.EventArgs)
            || IsInheritedSignature(symbol))
        {
            return;
        }

        // A private method can only be named inside its type's declarations; any other can be named from any tree.
        var name = method.Identifier.ValueText;
        var usedAsValue = symbol.DeclaredAccessibility == Accessibility.Private
            ? state.MethodGroups.IsUsedAsValueWithin(name, symbol.ContainingType.DeclaringSyntaxReferences, context.CancellationToken)
            : state.MethodGroups.IsUsedAsValue(name, context.CancellationToken);
        Report(context, GetAsyncKeyword(method.Modifiers), "method", usedAsValue);
    }

    /// <summary>Reports an <c>async void</c> local function that is not an event handler.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="state">The per-compilation state.</param>
    private static void AnalyzeLocalFunction(in SyntaxNodeAnalysisContext context, AsyncVoidState state)
    {
        var localFunction = (LocalFunctionStatementSyntax)context.Node;
        if (!localFunction.Modifiers.Any(SyntaxKind.AsyncKeyword) || !IsVoid(localFunction.ReturnType))
        {
            return;
        }

        if (context.SemanticModel.GetDeclaredSymbol(localFunction, context.CancellationToken) is IMethodSymbol symbol
            && IsEventHandlerShape(symbol, state.EventArgs))
        {
            return;
        }

        // A local function can only be named inside the body that declares it.
        Report(
            context,
            GetAsyncKeyword(localFunction.Modifiers),
            "local function",
            MethodGroupUses.IsUsedAsValue(localFunction.Parent!, localFunction.Identifier.ValueText));
    }

    /// <summary>Reports an <c>async void</c> lambda or anonymous method whose converted delegate is not an event handler.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="state">The per-compilation state.</param>
    private static void AnalyzeLambda(in SyntaxNodeAnalysisContext context, AsyncVoidState state)
    {
        var function = (AnonymousFunctionExpressionSyntax)context.Node;
        if (function.AsyncKeyword.IsKind(SyntaxKind.None))
        {
            return;
        }

        // The converted delegate decides whether this is async void: an Action-shaped target returns
        // void, a Func<Task>-shaped target returns a Task and is correct.
        if (context.SemanticModel.GetSymbolInfo(function, context.CancellationToken).Symbol is not IMethodSymbol symbol
            || !symbol.ReturnsVoid
            || IsEventHandlerShape(symbol, state.EventArgs))
        {
            return;
        }

        Report(context, function.AsyncKeyword, "lambda", usedAsValue: false);
    }

    /// <summary>Returns whether a return type is spelled as <c>void</c>.</summary>
    /// <param name="returnType">The return type syntax.</param>
    /// <returns><see langword="true"/> when the return type is the <c>void</c> keyword.</returns>
    private static bool IsVoid(TypeSyntax returnType) =>
        returnType is PredefinedTypeSyntax { Keyword.RawKind: (int)SyntaxKind.VoidKeyword };

    /// <summary>Returns whether a symbol has the standard <c>(object, TEventArgs)</c> event-handler shape.</summary>
    /// <param name="method">The candidate method symbol.</param>
    /// <param name="eventArgs">The lazily resolved <c>System.EventArgs</c> type.</param>
    /// <returns><see langword="true"/> when the method is a genuine event handler.</returns>
    private static bool IsEventHandlerShape(IMethodSymbol method, LazyCompilationValue<INamedTypeSymbol?> eventArgs)
    {
        if (method.Parameters.Length != 2 || method.Parameters[0].Type.SpecialType != SpecialType.System_Object)
        {
            return false;
        }

        return eventArgs.Get() is { } resolvedEventArgs
            && TypeRelations.IsOrDerivesFrom(method.Parameters[1].Type, resolvedEventArgs);
    }

    /// <summary>Returns whether a method overrides or implements a signature its author cannot change.</summary>
    /// <param name="method">The method symbol.</param>
    /// <returns><see langword="true"/> when the void return is dictated by a base or an interface.</returns>
    private static bool IsInheritedSignature(IMethodSymbol method) =>
        method.IsOverride
            || !method.ExplicitInterfaceImplementations.IsEmpty
            || InterfaceImplementationLookup.FindImplementedInterfaceMember(method) is not null;

    /// <summary>Gets the <c>async</c> modifier token from a modifier list.</summary>
    /// <param name="modifiers">The modifier list, already known to contain <c>async</c>.</param>
    /// <returns>The <c>async</c> token.</returns>
    private static SyntaxToken GetAsyncKeyword(in SyntaxTokenList modifiers)
    {
        for (var i = 0; i < modifiers.Count; i++)
        {
            if (modifiers[i].IsKind(SyntaxKind.AsyncKeyword))
            {
                return modifiers[i];
            }
        }

        return modifiers[0];
    }

    /// <summary>Reports SST1905 at the <c>async</c> keyword.</summary>
    /// <param name="context">The syntax node analysis context.</param>
    /// <param name="asyncKeyword">The <c>async</c> token to point at.</param>
    /// <param name="kind">The member kind, for the message.</param>
    /// <param name="usedAsValue">Whether the member is used as a method group, so its return type must not change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Report(in SyntaxNodeAnalysisContext context, SyntaxToken asyncKeyword, string kind, bool usedAsValue) =>
        context.ReportDiagnostic(Diagnostic.Create(
            ConcurrencyRules.DoNotUseAsyncVoid,
            asyncKeyword.GetLocation(),
            usedAsValue ? MethodGroupProperties : null,
            kind));

    /// <summary>The per-compilation state: the <c>EventArgs</c> lookup and the method group index, each built on first use.</summary>
    /// <param name="compilation">The compilation being analyzed.</param>
    private sealed class AsyncVoidState(Compilation compilation)
    {
        /// <summary>Gets the lazily resolved <c>System.EventArgs</c> type.</summary>
        public LazyCompilationValue<INamedTypeSymbol?> EventArgs { get; } = new(
            compilation,
            static target => target.GetTypeByMetadataName("System.EventArgs"),
            runOnce: true);

        /// <summary>Gets where <c>async void</c> method names are used as values.</summary>
        public AsyncVoidMethodGroupIndex MethodGroups { get; } = new(compilation);
    }
}
