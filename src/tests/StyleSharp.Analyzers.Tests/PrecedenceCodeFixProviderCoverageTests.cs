// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the precedence parentheses code fix.</summary>
public class PrecedenceCodeFixProviderCoverageTests
{
    /// <summary>The length of the product expression text.</summary>
    private const int ProductLength = 5;

    /// <summary>Verifies the fix declines a diagnostic that is not on an expression.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DiagnosticOnDeclarationIsDeclinedAsync() => Batch05StaleDiagnosticHarness.VerifyNoFixAsync<PrecedenceCodeFixProvider>("SST1407", "class C { }", "class C");

    /// <summary>Verifies the cancellable overload reads the root itself and wraps the expression.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AddParenthesesReadsTheRootWhenNoneIsSuppliedAsync()
    {
        using var workspace = new AdhocWorkspace();
        var document = workspace.AddProject("Precedence", LanguageNames.CSharp)
            .AddDocument("Test.cs", "class C { int M(int a, int b, int c) => a + b * c; }");
        var root = (await document.GetSyntaxRootAsync())!;
        var expression = (ExpressionSyntax)root.FindNode(new(root.ToFullString().IndexOf("b * c", StringComparison.Ordinal), ProductLength));

        var changed = await PrecedenceCodeFixProvider.AddParenthesesAsync(document, expression, CancellationToken.None);

        var text = (await changed.GetSyntaxRootAsync())!.ToFullString();
        await Assert.That(text).Contains("a + (b * c)");
    }
}
