// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RoslynCommon.Analyzers.CodeFixes;

/// <summary>Builds the <c>_</c> name a code fix writes as a discard.</summary>
/// <remarks>
/// The compiler treats <c>_</c> as a discard only when the token's contextual kind is
/// <see cref="SyntaxKind.UnderscoreToken"/>, which the parser sets and <c>SyntaxFactory.Identifier("_")</c>
/// does not. A fix that builds the token the short way produces text that reads correctly but binds as an
/// undeclared name (CS0103) in the compilation the fix hands back.
/// </remarks>
internal static class DiscardName
{
    /// <summary>The source text of a discard.</summary>
    internal const string Text = "_";

    /// <summary>Creates a discard name carrying the given trivia.</summary>
    /// <param name="leading">The leading trivia.</param>
    /// <param name="trailing">The trailing trivia.</param>
    /// <returns>An identifier name the compiler binds as a discard.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IdentifierNameSyntax Create(in SyntaxTriviaList leading, in SyntaxTriviaList trailing) =>
        SyntaxFactory.IdentifierName(SyntaxFactory.Identifier(leading, SyntaxKind.UnderscoreToken, Text, Text, trailing));
}
