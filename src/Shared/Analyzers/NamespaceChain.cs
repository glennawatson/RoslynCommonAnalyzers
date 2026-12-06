// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace RoslynCommon.Analyzers;

/// <summary>Matches a namespace symbol against an exact chain of names rooted at the global namespace.</summary>
/// <remarks>
/// A namespace with a non-empty name is never the global namespace, so it always has a containing
/// namespace. Each step therefore only reads <see cref="ISymbol.ContainingNamespace"/> after the
/// current name has matched a non-empty name.
/// </remarks>
internal static class NamespaceChain
{
    /// <summary>Returns whether a namespace is the top-level namespace with the given name, such as <c>System</c>.</summary>
    /// <param name="namespaceSymbol">The namespace to test, or <see langword="null"/>.</param>
    /// <param name="name">The non-empty top-level namespace name.</param>
    /// <returns><see langword="true"/> when the namespace has that name and sits directly under the global namespace.</returns>
    internal static bool IsTopLevel(INamespaceSymbol? namespaceSymbol, string name) =>
        namespaceSymbol is not null
            && namespaceSymbol.Name == name
            && namespaceSymbol.ContainingNamespace.IsGlobalNamespace;

    /// <summary>Returns whether a namespace is exactly the given chain of names under the global namespace.</summary>
    /// <param name="namespaceSymbol">The namespace to test.</param>
    /// <param name="innermostFirst">The non-empty namespace names, innermost first, such as <c>["Generic", "Collections", "System"]</c>.</param>
    /// <returns><see langword="true"/> when every name matches and nothing encloses the outermost one.</returns>
    internal static bool Is(INamespaceSymbol namespaceSymbol, string[] innermostFirst)
    {
        var current = namespaceSymbol;
        for (var i = 0; i < innermostFirst.Length; i++)
        {
            if (current.Name != innermostFirst[i])
            {
                return false;
            }

            current = current.ContainingNamespace;
        }

        return current.IsGlobalNamespace;
    }
}
