// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests that code fixes writing <c>_</c> produce a discard the compiler accepts without re-parsing.</summary>
/// <remarks>
/// The code fix verifier re-parses the fixed text, which hides a <c>_</c> token built without its discard kind.
/// These tests compile the fixed syntax tree as the fix returns it, the way the IDE does.
/// </remarks>
public class DiscardNameTests
{
    /// <summary>The StyleSharp analyzers and code fixes.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.Discover(
        typeof(Sst1400AccessModifierAnalyzer).Assembly,
        typeof(Sst1400AccessModifierCodeFixProvider).Assembly);

    /// <summary>Verifies the created name binds as a discard in an assignment.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CreatedNameBindsAsDiscardAsync()
    {
        var assignment = SyntaxFactory.ExpressionStatement(SyntaxFactory.AssignmentExpression(
            SyntaxKind.SimpleAssignmentExpression,
            DiscardName.Create(default, SyntaxFactory.TriviaList(SyntaxFactory.Space)),
            SyntaxFactory.Token(default, SyntaxKind.EqualsToken, SyntaxFactory.TriviaList(SyntaxFactory.Space)),
            SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal(1))));
        var method = SyntaxFactory.MethodDeclaration(SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.VoidKeyword)), "M")
            .WithBody(SyntaxFactory.Block(assignment));
        var root = SyntaxFactory.CompilationUnit().AddMembers(SyntaxFactory.ClassDeclaration("C").AddMembers(method));
        var compilation = CSharpCompilation.Create(
            "Discard",
            [CSharpSyntaxTree.Create(root)],
            [RuntimeMetadataReferences.CoreLibrary],
            new(OutputKind.DynamicallyLinkedLibrary));

        await Assert.That(compilation.GetDiagnostics()).IsEmpty();
    }

    /// <summary>Verifies the SST2221 and SST1497 fixes leave a program that compiles as returned.</summary>
    /// <param name="statements">A method body that draws the discard fixes.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("var builder = new System.Text.StringBuilder(); builder.Append(s).Append(a);")]
    [Arguments("int.TryParse(s, out var unused); a++;")]
    [Arguments("var unused = s.Trim(); a++;")]
    public Task DiscardFixesCompileWithoutReparsingAsync(string statements) =>
        AnalyzerFuzzHarness.VerifyAsync(
            $$"""
            namespace Fuzz;

            /// <summary>A type.</summary>
            public static class Holder
            {
                /// <summary>Runs.</summary>
                /// <param name="a">A number.</param>
                /// <param name="s">A text.</param>
                /// <returns>The number.</returns>
                public static int Run(int a, string s)
                {
                    {{statements}}
                    return a;
                }
            }
            """,
            Set,
            CancellationToken.None);
}
