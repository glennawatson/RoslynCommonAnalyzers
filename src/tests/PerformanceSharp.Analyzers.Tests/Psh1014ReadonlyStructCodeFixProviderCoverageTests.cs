// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1014ReadonlyStructCodeFixProvider"/> modifier insertion.</summary>
public class Psh1014ReadonlyStructCodeFixProviderCoverageTests
{
    /// <summary>Verifies a class declaration without modifiers receives the readonly modifier through the generic arm.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ClassWithoutModifiersGainsReadonlyAsync()
    {
        var declaration = (TypeDeclarationSyntax)SyntaxFactory.ParseCompilationUnit("class C { }").Members[0];
        var result = Psh1014ReadonlyStructCodeFixProvider.AddReadonlyModifier(declaration);
        await Assert.That(result.ToFullString()).Contains("readonly class C");
    }

    /// <summary>Verifies a diagnostic outside a struct registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetThatIsNotAStructIsIgnoredAsync()
    {
        const string Source = "class C { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1014ReadonlyStructCodeFixProvider>(Source, Source);
    }

    /// <summary>Verifies a struct that is already readonly registers nothing and edits nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AlreadyReadonlyStructIsIgnoredAsync()
    {
        const string Source = "readonly struct S { }";
        await StaleDiagnosticCodeFixRunner.AssertIgnoredAsync<Psh1014ReadonlyStructCodeFixProvider>(Source, Source);
    }
}
