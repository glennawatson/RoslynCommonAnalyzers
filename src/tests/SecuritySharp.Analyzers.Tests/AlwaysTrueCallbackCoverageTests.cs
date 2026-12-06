// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.Tests;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the body and method group inspection of <see cref="AlwaysTrueCallback"/>.</summary>
public class AlwaysTrueCallbackCoverageTests
{
    /// <summary>The source whose method groups are inspected, in the order the expected results list them.</summary>
    private const string Source = """
        public abstract class A
        {
            public abstract bool Abstract(string s);

            public bool Plain(string s) => true;

            public bool Block(string s)
            {
                return true;
            }

            public bool NoReturn(string s)
            {
                throw null;
            }

            public bool Over(string s) => true;

            public bool Over(int s) => true;
        }

        public record R(int X);

        public class C
        {
            public void M(A a, R r)
            {
                var abstractGroup = a.Abstract;
                var plain = a.Plain;
                var block = a.Block;
                var noReturn = a.NoReturn;
                var recordGroup = r.ToString;
                var overloaded = a.Over;
                bool Local(string s) => true;
                var local = Local;
                bool LocalBlock(string s)
                {
                    return true;
                }

                var localBlock = LocalBlock;
            }
        }
        """;

    /// <summary>Verifies each method group shape is classified as expected.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MethodGroupShapesAreClassifiedAsync()
    {
        var tree = CSharpSyntaxTree.ParseText(Source);
        var compilation = CSharpCompilation.Create(
            "AlwaysTrue",
            [tree],
            [RuntimeMetadataReferences.CoreLibrary],
            new(OutputKind.DynamicallyLinkedLibrary));
        var model = compilation.GetSemanticModel(tree);

        var expected = new[] { false, true, true, false, false, false, true, true };
        var index = 0;
        foreach (var node in (await tree.GetRootAsync()).DescendantNodes())
        {
            if (node is not VariableDeclaratorSyntax { Initializer.Value: { } value })
            {
                continue;
            }

            var actual = AlwaysTrueCallback.IsAlwaysTrueMethodGroup(model, value, CancellationToken.None);

            await Assert.That(actual).IsEqualTo(expected[index]);
            index++;
        }

        await Assert.That(index).IsEqualTo(expected.Length);
    }

    /// <summary>Verifies lambda bodies without a true result are not always-true.</summary>
    /// <param name="value">The callback value text.</param>
    /// <param name="expected">Whether the lambda is always true.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("() => { }", false)]
    [Arguments("() => { return; }", false)]
    [Arguments("() => ((true))", true)]
    [Arguments("() => { return ((true)); }", true)]
    [Arguments("() => { if (x) { return true; } return true; }", true)]
    [Arguments("() => { var f = () => false; return true; }", true)]
    public async Task LambdaBodyIsClassifiedAsync(string value, bool expected)
    {
        var function = (AnonymousFunctionExpressionSyntax)SyntaxFactory.ParseExpression(value);

        await Assert.That(AlwaysTrueCallback.IsAlwaysTrueLambda(function)).IsEqualTo(expected);
    }
}
