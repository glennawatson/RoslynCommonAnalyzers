// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the folding rules in <see cref="ConstInt32Arithmetic"/>.</summary>
public class ConstInt32ArithmeticCoverageTests
{
    /// <summary>The count of nested parentheses that exceeds the depth the evaluator will follow.</summary>
    private const int DeepNesting = 40;

    /// <summary>Verifies which integer expressions are proved to fold to a representable constant.</summary>
    /// <param name="expression">The expression assigned to the local under test.</param>
    /// <param name="expected">Whether the expression is proved safe.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("a + 1", true)]
    [Arguments("(a + 1)", true)]
    [Arguments("checked(a + 1)", true)]
    [Arguments("a - 1", true)]
    [Arguments("a * 2", true)]
    [Arguments("a / 2", true)]
    [Arguments("a % 2", true)]
    [Arguments("a / z", false)]
    [Arguments("a % z", false)]
    [Arguments("m / -1", false)]
    [Arguments("m % -1", false)]
    [Arguments("a & 3", true)]
    [Arguments("a | 3", true)]
    [Arguments("a ^ 3", true)]
    [Arguments("a << 1", true)]
    [Arguments("a >> 1", true)]
    [Arguments("a >>> 1", true)]
    [Arguments("-a", true)]
    [Arguments("+a", true)]
    [Arguments("~a", true)]
    [Arguments("-m", false)]
    [Arguments("m + m", false)]
    [Arguments("m - a", false)]
    [Arguments("m * 2", false)]
    [Arguments("++a", false)]
    [Arguments("-p", false)]
    [Arguments("a == 1", false)]
    [Arguments("(short)a + 1", false)]
    [Arguments("'c' + a", true)]
    [Arguments("(byte)1 + a", true)]
    [Arguments("(short)1 + a", true)]
    [Arguments("(ushort)1 + a", true)]
    [Arguments("(sbyte)1 + a", true)]
    [Arguments("Shared + a", true)]
    [Arguments("p + 1", false)]
    [Arguments("u + 1", false)]
    [Arguments("n + 1", false)]
    [Arguments("1L + a", false)]
    [Arguments("a.ToString().Length", false)]
    public async Task ExpressionIsProvedSafeOnlyWhenItFoldsAsync(string expression, bool expected) => await Assert.That(IsSafe(expression)).IsEqualTo(expected);

    /// <summary>Verifies an expression nested deeper than the evaluator follows is not proved safe.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ExcessiveNestingIsNotProvedSafeAsync()
    {
        var expression = $"{new string('(', DeepNesting)}a{new string(')', DeepNesting)}";

        await Assert.That(IsSafe(expression)).IsFalse();
    }

    /// <summary>Evaluates one expression against a fixed set of locals.</summary>
    /// <param name="expression">The expression assigned to the local under test.</param>
    /// <returns>Whether <see cref="ConstInt32Arithmetic.IsSafe"/> accepts the expression.</returns>
    private static bool IsSafe(string expression)
    {
        var source = $$"""
            class C
            {
                const int Shared = 3;

                void M(int p)
                {
                    int a = 5;
                    int z = 0;
                    int m = int.MinValue;
                    int u;
                    int n = p;
                    var r = {{expression}};
                }
            }
            """;
        var tree = CSharpSyntaxTree.ParseText(source);
        var compilation = CSharpCompilation.Create("Folding", [tree], [RuntimeMetadataReferences.CoreLibrary]);
        var model = compilation.GetSemanticModel(tree);
        foreach (var node in tree.GetRoot().DescendantNodes())
        {
            if (node is VariableDeclaratorSyntax { Identifier.ValueText: "r", Initializer.Value: { } value })
            {
                return ConstInt32Arithmetic.IsSafe(value, model, CancellationToken.None);
            }
        }

        return false;
    }
}
