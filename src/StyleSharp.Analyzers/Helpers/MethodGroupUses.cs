// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>
/// Finds a method name used as a value rather than called: a method group converted to a delegate, an event
/// subscription, or a <c>nameof</c>. Changing such a method's return type can break the conversion, so a code fix
/// that does so must not be offered.
/// </summary>
/// <remarks>The match is by name, so a same-named member elsewhere also counts; the caller treats that as a use.</remarks>
internal static class MethodGroupUses
{
    /// <summary>Returns whether a name is used anywhere under a root other than as the callee of a call.</summary>
    /// <param name="root">The syntax to search.</param>
    /// <param name="name">The method name.</param>
    /// <returns><see langword="true"/> when the name appears as a value.</returns>
    internal static bool IsUsedAsValue(SyntaxNode root, string name)
    {
        var target = name;
        return !DescendantTraversalHelper.VisitDescendants<SimpleNameSyntax, string>(root, ref target, VisitName);
    }

    /// <summary>Returns whether a simple name is the method expression of an invocation.</summary>
    /// <param name="name">The simple name.</param>
    /// <returns><see langword="true"/> for <c>M()</c>, <c>x.M()</c> and <c>x?.M()</c>.</returns>
    internal static bool IsCallee(SimpleNameSyntax name)
    {
        SyntaxNode expression = name.Parent switch
        {
            MemberAccessExpressionSyntax access when access.Name == name => access,
            MemberBindingExpressionSyntax binding when binding.Name == name => binding,
            _ => name,
        };

        return expression.Parent is InvocationExpressionSyntax invocation && invocation.Expression == expression;
    }

    /// <summary>Stops the walk at the first value use of the name.</summary>
    /// <param name="name">The visited simple name.</param>
    /// <param name="target">The method name.</param>
    /// <returns><see langword="false"/> to stop at a value use.</returns>
    private static bool VisitName(SimpleNameSyntax name, ref string target) =>
        name.Identifier.ValueText != target || IsCallee(name);
}
