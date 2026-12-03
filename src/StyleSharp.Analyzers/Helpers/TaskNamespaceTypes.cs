// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers;

/// <summary>Identifies types in the System.Threading.Tasks namespace.</summary>
internal static class TaskNamespaceTypes
{
    /// <summary>Matches a top-level task type by its simple name.</summary>
    /// <param name="type">The type to test.</param>
    /// <param name="name">The simple name, without a generic arity suffix.</param>
    /// <returns>True when the type has the supplied name in the tasks namespace.</returns>
    internal static bool IsNamed(ITypeSymbol type, string name) => type.Name == name
        && type is
        {
            ContainingType: null,
            ContainingNamespace:
            {
                Name: "Tasks",
                ContainingNamespace:
                {
                    Name: "Threading",
                    ContainingNamespace: { Name: nameof(System), ContainingNamespace.IsGlobalNamespace: true },
                },
            },
        };
}
