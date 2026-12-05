// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers;

/// <summary>
/// Compares a bound method with the other overloads in its method group, shared by the rules that
/// suggest passing a value to a sibling overload directly instead of converting it first (PSH1211,
/// PSH1212, PSH1217).
/// </summary>
/// <remarks>
/// <see cref="IMethodSymbol.Parameters"/> builds a new array on every read, so callers read it once per method
/// and pass the array in.
/// </remarks>
internal static class SiblingOverloads
{
    /// <summary>Returns whether a member is another non-generic overload with the same staticness and parameter count as a method.</summary>
    /// <param name="member">A member of the method's containing type sharing its name.</param>
    /// <param name="method">The bound method.</param>
    /// <param name="parameterCount">The bound method's parameter count.</param>
    /// <param name="sibling">The member as a method, when it is such an overload.</param>
    /// <param name="siblingParameters">The sibling's parameters, when it is such an overload.</param>
    /// <returns><see langword="true"/> when the member is a same-shape sibling overload.</returns>
    internal static bool IsSameShapeSibling(
        ISymbol member,
        IMethodSymbol method,
        int parameterCount,
        [NotNullWhen(true)] out IMethodSymbol? sibling,
        out ImmutableArray<IParameterSymbol> siblingParameters)
    {
        if (member is IMethodSymbol candidate
            && !SymbolEqualityComparer.Default.Equals(candidate, method)
            && !candidate.IsGenericMethod
            && candidate.IsStatic == method.IsStatic
            && candidate.Parameters is var parameters
            && parameters.Length == parameterCount)
        {
            sibling = candidate;
            siblingParameters = parameters;
            return true;
        }

        sibling = null;
        siblingParameters = default;
        return false;
    }

    /// <summary>Returns whether two parameter lists of the same length agree on every type except one position.</summary>
    /// <param name="candidate">The overload's parameters; the count must equal the method's.</param>
    /// <param name="method">The bound method's parameters.</param>
    /// <param name="index">The position whose type may differ.</param>
    /// <returns><see langword="true"/> when every other parameter type is identical.</returns>
    internal static bool ParameterTypesMatchExcept(in ImmutableArray<IParameterSymbol> candidate, in ImmutableArray<IParameterSymbol> method, int index)
    {
        for (var i = 0; i < candidate.Length; i++)
        {
            if (i != index && !SymbolEqualityComparer.Default.Equals(candidate[i].Type, method[i].Type))
            {
                return false;
            }
        }

        return true;
    }
}
