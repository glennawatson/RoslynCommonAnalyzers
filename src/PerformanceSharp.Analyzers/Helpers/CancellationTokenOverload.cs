// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Decides whether a call could have carried a cancellation token, and which parameter slot it would
/// go in. Two shapes qualify: the called method already has a token parameter that the call left at
/// its default, or the called method has none and a sibling overload takes one.
/// </summary>
/// <remarks>
/// The overload is proved, never guessed. A candidate qualifies only when it is declared on the same
/// type, agrees on staticness, returns exactly the same type, and accepts the very arguments already
/// written — its parameters, minus the token slot, must lead with the called method's parameters and
/// add nothing that is not optional. That is what keeps the suggestion honest on a framework where the
/// cancellable overload may simply not exist. Resolutions are memoized per method symbol, so a file
/// that calls the same method a hundred times pays for the search once.
/// </remarks>
internal static class CancellationTokenOverload
{
    /// <summary>Finds the token a call should have passed, and the method that would receive it.</summary>
    /// <param name="model">The semantic model.</param>
    /// <param name="invocation">The call being inspected.</param>
    /// <param name="tokenType">The cancellation token type resolved for the compilation.</param>
    /// <param name="cache">The per-compilation resolution cache, or <see langword="null"/> to resolve without memoizing.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>The forwardable token, or <see langword="null"/> when the call already carries one or has no cancellable form.</returns>
    internal static ForwardableToken? TryFind(
        SemanticModel model,
        InvocationExpressionSyntax invocation,
        INamedTypeSymbol tokenType,
        ConcurrentDictionary<ISymbol, ImmutableArray<TokenTarget>>? cache,
        CancellationToken cancellationToken)
    {
        if (CancellationTokenScope.TryFindInScope(invocation) is not { } parameter
            || TryFindTarget(model, invocation, tokenType, cache, cancellationToken) is not { } target)
        {
            return null;
        }

        return CancellationTokenScope.TryResolveName(model, parameter, tokenType, cancellationToken) is { } name
            ? new ForwardableToken(target.Method, target.TokenIndex, name)
            : null;
    }

    /// <summary>Finds a usable token parameter independently of where the token comes from.</summary>
    /// <param name="model">The semantic model.</param>
    /// <param name="invocation">The call being inspected.</param>
    /// <param name="tokenType">The compilation's cancellation token type.</param>
    /// <param name="cache">The optional per-compilation overload cache.</param>
    /// <param name="cancellationToken">A token that cancels analysis.</param>
    /// <returns>A target that does not already receive a token, or null.</returns>
    internal static TokenTarget? TryFindTarget(
        SemanticModel model,
        InvocationExpressionSyntax invocation,
        INamedTypeSymbol tokenType,
        ConcurrentDictionary<ISymbol, ImmutableArray<TokenTarget>>? cache,
        CancellationToken cancellationToken) =>
        model.GetSymbolInfo(invocation, cancellationToken).Symbol is IMethodSymbol called
            ? TrySelectTarget(model, invocation, called, Resolve(called, tokenType, cache), cancellationToken)
            : null;

    /// <summary>Checks whether a token can be inserted without moving named arguments or filling skipped slots.</summary>
    /// <param name="arguments">The existing arguments.</param>
    /// <param name="index">The token slot.</param>
    /// <returns>Whether to insert positionally rather than by name.</returns>
    internal static bool CanPassPositionally(in SeparatedSyntaxList<ArgumentSyntax> arguments, int index)
    {
        if (index > arguments.Count)
        {
            return false;
        }

        foreach (var argument in arguments)
        {
            if (argument.NameColon is not null)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks that the call with a token chooses the intended method.</summary>
    /// <param name="model">The call's semantic model.</param>
    /// <param name="invocation">The original call and binding position.</param>
    /// <param name="arguments">The arguments including the token.</param>
    /// <param name="target">The intended method.</param>
    /// <returns>Whether the call resolves to the intended method.</returns>
    internal static bool BindsToTarget(SemanticModel model, InvocationExpressionSyntax invocation, ArgumentListSyntax arguments, IMethodSymbol target) =>
        model.GetSpeculativeSymbolInfo(
                    invocation.SpanStart,
                    invocation.Update(invocation.Expression.WithoutLeadingTrivia(), arguments.WithoutTrailingTrivia()),
                    SpeculativeBindingOption.BindAsExpression).Symbol
                is IMethodSymbol bound
            && SymbolEqualityComparer.Default.Equals(bound.OriginalDefinition, target.OriginalDefinition);

    /// <summary>Selects an accessible token target that does not introduce recursive forwarding.</summary>
    /// <param name="model">The semantic model.</param>
    /// <param name="invocation">The call being inspected.</param>
    /// <param name="called">The method the call resolves to.</param>
    /// <param name="targets">The cached token targets.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    /// <returns>A usable target, or null when none qualifies.</returns>
    private static TokenTarget? TrySelectTarget(
        SemanticModel model,
        InvocationExpressionSyntax invocation,
        IMethodSymbol called,
        ImmutableArray<TokenTarget> targets,
        CancellationToken cancellationToken)
    {
        ISymbol? enclosing = null;
        foreach (var target in targets)
        {
            var isSameMethod = SymbolEqualityComparer.Default.Equals(target.Method, called);
            if (isSameMethod)
            {
                return IsSupplied(invocation.ArgumentList.Arguments, target.Method.Parameters[target.TokenIndex].Name, target.TokenIndex) ? null : target;
            }

            enclosing ??= model.GetEnclosingSymbol(invocation.SpanStart, cancellationToken);
            if (!IsEnclosingMethod(target.Method, enclosing) && model.IsAccessible(invocation.SpanStart, target.Method))
            {
                return target;
            }
        }

        return null;
    }

    /// <summary>Returns whether selecting an overload would redirect a core call into its wrapper.</summary>
    /// <param name="target">The cancellation overload being considered.</param>
    /// <param name="enclosing">The symbol enclosing the call site.</param>
    /// <returns>True when the overload encloses the call, including calls inside nested functions.</returns>
    private static bool IsEnclosingMethod(IMethodSymbol target, ISymbol? enclosing)
    {
        for (var current = enclosing; current is not null; current = current.ContainingSymbol)
        {
            if (SymbolEqualityComparer.Default.Equals(target.OriginalDefinition, current.OriginalDefinition))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Resolves a call's token targets, reusing the per-compilation cache when one was supplied.</summary>
    /// <param name="called">The bound method.</param>
    /// <param name="tokenType">The cancellation token type resolved for the compilation.</param>
    /// <param name="cache">The per-compilation resolution cache, or <see langword="null"/> to resolve without memoizing.</param>
    /// <returns>The token targets, empty when the call has no cancellable form.</returns>
    private static ImmutableArray<TokenTarget> Resolve(IMethodSymbol called, INamedTypeSymbol tokenType, ConcurrentDictionary<ISymbol, ImmutableArray<TokenTarget>>? cache)
    {
        if (cache is null)
        {
            return TryResolveTarget(called, tokenType);
        }

        if (!cache.TryGetValue(called, out var cached))
        {
            cached = TryResolveTarget(called, tokenType);
            _ = cache.TryAdd(called, cached);
        }

        return cached;
    }

    /// <summary>Resolves the method that would receive the token: the called one, or a sibling overload.</summary>
    /// <param name="called">The bound method.</param>
    /// <param name="tokenType">The cancellation token type resolved for the compilation.</param>
    /// <returns>The token targets, empty when neither shape applies.</returns>
    private static ImmutableArray<TokenTarget> TryResolveTarget(IMethodSymbol called, INamedTypeSymbol tokenType)
    {
        var index = IndexOfSoleToken(called.Parameters, tokenType);
        if (index >= 0)
        {
            // A required token parameter was necessarily supplied, or the call would not have bound.
            return called.Parameters[index].IsOptional ? ImmutableArrays.Of(new TokenTarget(called, index)) : ImmutableArray<TokenTarget>.Empty;
        }

        // An overload search compares against the sibling's own parameter list, which only lines up with the
        // call's arguments for an ordinary, non-generic method: a reduced extension method hides its receiver,
        // and a generic method's type parameters belong to the method that declared them.
        return called.MethodKind == MethodKind.Ordinary && !called.IsGenericMethod
            ? TryResolveOverload(called, tokenType)
            : ImmutableArray<TokenTarget>.Empty;
    }

    /// <summary>Searches the called method's type for an overload that takes a token and accepts the same arguments.</summary>
    /// <param name="called">The bound method.</param>
    /// <param name="tokenType">The cancellation token type resolved for the compilation.</param>
    /// <returns>The overload targets, empty when the type has none that fits.</returns>
    private static ImmutableArray<TokenTarget> TryResolveOverload(IMethodSymbol called, INamedTypeSymbol tokenType)
    {
        var targets = ImmutableArray<TokenTarget>.Empty;
        var candidates = called.ContainingType.GetMembers(called.Name);
        for (var i = 0; i < candidates.Length; i++)
        {
            if (candidates[i] is not IMethodSymbol candidate || !IsSubstitutable(candidate, called))
            {
                continue;
            }

            var index = IndexOfSoleToken(candidate.Parameters, tokenType);
            if (index >= 0 && AcceptsSameArguments(called.Parameters, candidate.Parameters, index))
            {
                targets = targets.Add(new(candidate, index));
            }
        }

        return targets;
    }

    /// <summary>Returns whether a same-named sibling could stand in for the called method at all.</summary>
    /// <param name="candidate">The sibling being considered.</param>
    /// <param name="called">The bound method.</param>
    /// <returns><see langword="true"/> when the two agree on everything but their parameters.</returns>
    private static bool IsSubstitutable(IMethodSymbol candidate, IMethodSymbol called) =>
        !SymbolEqualityComparer.Default.Equals(candidate, called)
            && candidate.MethodKind == MethodKind.Ordinary
            && !candidate.IsGenericMethod
            && candidate.IsStatic == called.IsStatic
            && candidate.IsExtensionMethod == called.IsExtensionMethod
            && candidate.RefKind == called.RefKind
            && SymbolEqualityComparer.Default.Equals(candidate.ReturnType, called.ReturnType);

    /// <summary>Returns whether the arguments already written still bind to a candidate overload.</summary>
    /// <param name="called">The bound method's parameters.</param>
    /// <param name="candidate">The candidate overload's parameters.</param>
    /// <param name="tokenIndex">The candidate's token parameter index.</param>
    /// <returns><see langword="true"/> when the candidate leads with the same parameters and adds only optional ones.</returns>
    private static bool AcceptsSameArguments(ImmutableArray<IParameterSymbol> called, ImmutableArray<IParameterSymbol> candidate, int tokenIndex)
    {
        if (candidate.Length - 1 < called.Length)
        {
            return false;
        }

        var matched = 0;
        for (var i = 0; i < candidate.Length; i++)
        {
            if (i == tokenIndex)
            {
                continue;
            }

            if (matched == called.Length)
            {
                if (!candidate[i].IsOptional)
                {
                    return false;
                }

                continue;
            }

            var expected = called[matched];
            var actual = candidate[i];
            if (expected.RefKind != actual.RefKind
                || expected.IsParams != actual.IsParams
                || !SymbolEqualityComparer.Default.Equals(expected.Type, actual.Type))
            {
                return false;
            }

            matched++;
        }

        return matched == called.Length;
    }

    /// <summary>Finds the one parameter of the cancellation token type.</summary>
    /// <param name="parameters">The parameter list to scan.</param>
    /// <param name="tokenType">The cancellation token type resolved for the compilation.</param>
    /// <returns>The parameter's index, or <c>-1</c> when the list has no token parameter or more than one.</returns>
    private static int IndexOfSoleToken(ImmutableArray<IParameterSymbol> parameters, INamedTypeSymbol tokenType)
    {
        var index = -1;
        for (var i = 0; i < parameters.Length; i++)
        {
            if (!SymbolEqualityComparer.Default.Equals(parameters[i].Type, tokenType))
            {
                continue;
            }

            if (index >= 0)
            {
                return -1;
            }

            index = i;
        }

        return index;
    }

    /// <summary>Returns whether a call already fills a parameter slot, positionally or by name.</summary>
    /// <param name="arguments">The call's arguments.</param>
    /// <param name="name">The parameter's name.</param>
    /// <param name="index">The parameter's index.</param>
    /// <returns><see langword="true"/> when the slot is filled, so nothing is dropped.</returns>
    private static bool IsSupplied(SeparatedSyntaxList<ArgumentSyntax> arguments, string name, int index)
    {
        for (var i = 0; i < arguments.Count; i++)
        {
            var named = arguments[i].NameColon;
            if (named is null ? i == index : named.Name.Identifier.ValueText == name)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>The method that would receive a cancellation token, and the slot it goes in.</summary>
    /// <param name="Method">The method to call — the one already called, or the overload that takes a token.</param>
    /// <param name="TokenIndex">The index of that method's cancellation token parameter.</param>
    internal readonly record struct TokenTarget(IMethodSymbol Method, int TokenIndex);

    /// <summary>A token in scope at a call site, with the method and slot that would receive it.</summary>
    /// <param name="Method">The method to call — the one already called, or the overload that takes a token.</param>
    /// <param name="TokenIndex">The index of that method's cancellation token parameter.</param>
    /// <param name="TokenName">The name of the token parameter in scope.</param>
    internal readonly record struct ForwardableToken(IMethodSymbol Method, int TokenIndex, string TokenName);
}
