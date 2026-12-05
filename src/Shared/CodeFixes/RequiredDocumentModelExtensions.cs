// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace RoslynCommon.Analyzers.CodeFixes;

/// <summary>Reads the syntax root and semantic model of a C# document, which always has both.</summary>
/// <remarks>
/// <see cref="Document.GetSyntaxRootAsync(CancellationToken)"/> and
/// <see cref="Document.GetSemanticModelAsync(CancellationToken)"/> return <see langword="null"/> only for a
/// document whose language has no syntax trees. Every document a C# code fix receives has them, so a null check
/// after either call is a branch that never runs. Roslyn's own fixers use internal helpers of the same names.
/// </remarks>
internal static class RequiredDocumentModelExtensions
{
    /// <summary>Reads the models of a C# document without a null check.</summary>
    /// <param name="document">The C# document.</param>
    extension(Document document)
    {
        /// <summary>Gets the syntax root of the document.</summary>
        /// <param name="cancellationToken">A token that cancels the read.</param>
        /// <returns>The syntax root.</returns>
        internal Task<SyntaxNode> GetRequiredSyntaxRootAsync(CancellationToken cancellationToken) =>
            document.GetSyntaxRootAsync(cancellationToken)!;

        /// <summary>Gets the semantic model of the document.</summary>
        /// <param name="cancellationToken">A token that cancels the read.</param>
        /// <returns>The semantic model.</returns>
        internal Task<SemanticModel> GetRequiredSemanticModelAsync(CancellationToken cancellationToken) =>
            document.GetSemanticModelAsync(cancellationToken)!;
    }
}
