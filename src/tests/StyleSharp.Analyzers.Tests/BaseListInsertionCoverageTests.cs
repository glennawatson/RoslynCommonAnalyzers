// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.CodeFixes;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the header token selection of <see cref="BaseListInsertion"/>.</summary>
public class BaseListInsertionCoverageTests
{
    /// <summary>Verifies the base type lands after the primary constructor, the type parameters, or the name.</summary>
    /// <param name="declaration">The type declaration text.</param>
    /// <param name="expected">The expected header of the rewritten declaration.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("class C(int x) { }", "class C(int x) : IFoo")]
    [Arguments("class C<T> { }", "class C<T> : IFoo")]
    [Arguments("class C { }", "class C : IFoo")]
    [Arguments("class C : IBar { }", "class C : IBar, IFoo")]
    public async Task BaseTypeIsInsertedAfterTheHeaderAsync(string declaration, string expected)
    {
        var type = (TypeDeclarationSyntax)SyntaxFactory.ParseMemberDeclaration(declaration)!;
        var baseType = SyntaxFactory.SimpleBaseType(SyntaxFactory.ParseTypeName("IFoo"));

        var rewritten = BaseListInsertion.AddBaseType(type, baseType);

        // The code fix leaves spacing to the formatter, so compare the normalised header.
        await Assert.That(rewritten.NormalizeWhitespace().ToString()).Contains(expected);
    }
}
