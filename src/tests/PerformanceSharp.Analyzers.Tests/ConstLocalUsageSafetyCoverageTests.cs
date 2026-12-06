// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the read checks in <see cref="ConstLocalUsageSafety"/>.</summary>
public class ConstLocalUsageSafetyCoverageTests
{
    /// <summary>The count of nested parentheses that exceeds the depth the check will follow.</summary>
    private const int DeepNesting = 40;

    /// <summary>Verifies which reads of a local allow it to be turned into a constant.</summary>
    /// <param name="body">The statements that follow the declaration of the candidate local <c>x</c>.</param>
    /// <param name="expected">Whether making <c>x</c> constant is safe.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("_ = nameof(x);", true)]
    [Arguments("while (x > 0) { }", false)]
    [Arguments("do { } while (x > 0);", false)]
    [Arguments("for (; x > 0; ) { }", false)]
    [Arguments("if (x > 0) { }", false)]
    [Arguments("_ = x > 0 ? 1 : 2;", false)]
    [Arguments("if (x > p) { }", true)]
    [Arguments("if (x > K) { }", false)]
    [Arguments("int other = 3; if (x > other) { }", false)]
    [Arguments("int other = 3; other++; if (x > other) { }", true)]
    [Arguments("int other = p; if (x > other) { }", true)]
    [Arguments("int o1 = 1, o2 = 2; if (x > o2) { }", true)]
    [Arguments("int o; o = p; if (x > o) { }", true)]
    [Arguments("ref int other = ref p; if (x > other) { }", true)]
    [Arguments("if ((short)x == 1) { }", false)]
    [Arguments("if (!(x == 1)) { }", false)]
    [Arguments("if (x is 1) { }", false)]
    [Arguments("if (checked(x) > 0) { }", false)]
    [Arguments("if (Foo() > x) { }", true)]
    [Arguments("if ((x > 0 ? 1 : 2) > 1) { }", false)]
    [Arguments("if (x > p ? true : false) { }", true)]
    [Arguments("long l = x; _ = l;", false)]
    [Arguments("Take(x);", false)]
    [Arguments("d.Foo(x);", false)]
    [Arguments("var r = x + int.MaxValue; _ = r;", false)]
    [Arguments("var r = x + 1; _ = r;", true)]
    [Arguments("_ = this.x;", true)]
    [Arguments("var t = (x, 1); _ = t;", true)]
    public async Task ReadsAreSafeOnlyWhenConstantFoldingCannotChangeThemAsync(string body, bool expected) => await Assert.That(IsSafe(body)).IsEqualTo(expected);

    /// <summary>Verifies a condition nested deeper than the check follows is treated as foldable.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ExcessiveNestingIsTreatedAsFoldableAsync()
    {
        var condition = $"{new string('(', DeepNesting)}x{new string(')', DeepNesting)}";

        await Assert.That(IsSafe($"while ({condition} > 0) {{ }}")).IsFalse();
    }

    /// <summary>Runs the check for local <c>x</c> over a method body.</summary>
    /// <param name="body">The statements that follow the declaration of <c>x</c>.</param>
    /// <returns>Whether <see cref="ConstLocalUsageSafety.IsSafe"/> accepts the reads.</returns>
    private static bool IsSafe(string body)
    {
        var source = $$"""
            class C
            {
                const int K = 3;

                int x;

                static int Foo() => 0;

                static void Take(long value)
                {
                }

                void M(int p, dynamic d)
                {
                    int x = 5;
                    {{body}}
                }
            }
            """;
        var tree = CSharpSyntaxTree.ParseText(source);
        var compilation = CSharpCompilation.Create("ConstLocals", [tree], [RuntimeMetadataReferences.CoreLibrary]);
        var model = compilation.GetSemanticModel(tree);
        foreach (var node in tree.GetRoot().DescendantNodes())
        {
            if (node is MethodDeclarationSyntax { Identifier.ValueText: "M", Body: { } block })
            {
                return ConstLocalUsageSafety.IsSafe(block, "x", model, CancellationToken.None);
            }
        }

        return false;
    }
}
