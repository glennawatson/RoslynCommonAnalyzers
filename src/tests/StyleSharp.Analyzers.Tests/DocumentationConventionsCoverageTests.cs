// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the standard constructor and destructor summary references.</summary>
public class DocumentationConventionsCoverageTests
{
    /// <summary>Verifies the reference names a struct for struct-like declarations and a class otherwise.</summary>
    /// <param name="declaration">The type declaration.</param>
    /// <param name="expectedSuffix">The expected reference text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("class Widget { }", "<see cref=\"Widget\"/> class.")]
    [Arguments("struct Widget { }", "<see cref=\"Widget\"/> struct.")]
    [Arguments("record Widget;", "<see cref=\"Widget\"/> class.")]
    [Arguments("record class Widget;", "<see cref=\"Widget\"/> class.")]
    [Arguments("record struct Widget;", "<see cref=\"Widget\"/> struct.")]
    public async Task StandardSummariesReferenceTheTypeKindAsync(string declaration, string expectedSuffix)
    {
        var type = (TypeDeclarationSyntax)SyntaxFactory.ParseCompilationUnit(declaration).Members[0];

        await Assert.That(DocumentationConventions.ConstructorStandardSummary(type)).EndsWith(expectedSuffix);
        await Assert.That(DocumentationConventions.DestructorStandardSummary(type)).EndsWith(expectedSuffix);
    }
}
