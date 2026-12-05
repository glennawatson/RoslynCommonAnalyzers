// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for constraint clauses that name an unknown type parameter in <see cref="Sst1221ConstraintClauseOrderAnalyzer"/>.</summary>
public class Sst1221ConstraintClauseOrderAnalyzerCoverageTests
{
    /// <summary>Verifies a clause for a type parameter that is not declared stops the search.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnknownTypeParameterStopsTheSearchAsync()
    {
        var method = ParseMethod("void M<T1, T2>() where Unknown : class where T1 : class { }");

        var result = Sst1221ConstraintClauseOrderAnalyzer.FindFirstOutOfOrderClause(method.TypeParameterList!, method.ConstraintClauses);

        await Assert.That(result).IsNull();
    }

    /// <summary>Verifies a clause that sorts before an earlier one is returned.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OutOfOrderClauseIsReturnedAsync()
    {
        var method = ParseMethod("void M<T1, T2>() where T2 : class where T1 : class { }");

        var result = Sst1221ConstraintClauseOrderAnalyzer.FindFirstOutOfOrderClause(method.TypeParameterList!, method.ConstraintClauses);

        await Assert.That(result).IsNotNull();
        await Assert.That(result!.Name.Identifier.ValueText).IsEqualTo("T1");
    }

    /// <summary>Parses a single method declaration.</summary>
    /// <param name="source">The method source text.</param>
    /// <returns>The parsed method declaration.</returns>
    private static MethodDeclarationSyntax ParseMethod(string source) =>
        (MethodDeclarationSyntax)((ClassDeclarationSyntax)SyntaxFactory.ParseCompilationUnit($"class C {{ {source} }}").Members[0]).Members[0];
}
