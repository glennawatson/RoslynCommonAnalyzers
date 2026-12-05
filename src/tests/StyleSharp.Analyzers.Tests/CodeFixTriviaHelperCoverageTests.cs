// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests the annotated property lookup when the annotation is missing or repeated.</summary>
public class CodeFixTriviaHelperCoverageTests
{
    /// <summary>The class that holds two properties.</summary>
    private const string TwoPropertySource = "class C { int A { get; } int B { get; } }";

    /// <summary>Verifies the lookup throws when no node carries the annotation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingAnnotationThrowsAsync()
    {
        var root = SyntaxFactory.ParseCompilationUnit(TwoPropertySource);
        var annotation = new SyntaxAnnotation();
        await Assert.That(() => CodeFixTriviaHelper.GetSingleAnnotatedProperty(root, annotation)).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies the lookup throws when more than one property carries the annotation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RepeatedAnnotationThrowsAsync()
    {
        var annotation = new SyntaxAnnotation();
        var root = SyntaxFactory.ParseCompilationUnit(TwoPropertySource);
        var type = (ClassDeclarationSyntax)root.Members[0];
        var members = type.Members.Replace(type.Members[0], type.Members[0].WithAdditionalAnnotations(annotation));
        members = members.Replace(members[1], members[1].WithAdditionalAnnotations(annotation));
        var annotated = type.WithMembers(members);
        await Assert.That(() => CodeFixTriviaHelper.GetSingleAnnotatedProperty(annotated, annotation)).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies the lookup returns the one property that carries the annotation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SingleAnnotationIsReturnedAsync()
    {
        var annotation = new SyntaxAnnotation();
        var root = SyntaxFactory.ParseCompilationUnit(TwoPropertySource);
        var type = (ClassDeclarationSyntax)root.Members[0];
        var annotated = type.WithMembers(type.Members.Replace(type.Members[1], type.Members[1].WithAdditionalAnnotations(annotation)));
        var property = CodeFixTriviaHelper.GetSingleAnnotatedProperty(annotated, annotation);
        await Assert.That(property.Identifier.ValueText).IsEqualTo("B");
    }
}
