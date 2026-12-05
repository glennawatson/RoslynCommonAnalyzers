// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.Tests;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="BlazorFlagAssignment"/>.</summary>
public class BlazorFlagAssignmentCoverageTests
{
    /// <summary>The source whose assignments are classified, in the order the expected results list them.</summary>
    private const string Source = """
        public class Options
        {
            public bool Flag { get; set; }

            public bool Other { get; set; }
        }

        public class Lookalike
        {
            public bool Flag { get; set; }
        }

        public class FieldHolder
        {
            public bool Flag;
        }

        public class C
        {
            public void M(Options options, Lookalike lookalike, FieldHolder holder, bool[] items)
            {
                options.Flag = true;
                lookalike.Flag = true;
                items[0] = true;
                options.Flag = false;
                options.Other = true;
                holder.Flag = true;
                var created = new Options { Flag = true };
                var named = new Options { Other = true };
            }
        }
        """;

    /// <summary>Verifies each assignment shape is classified as expected.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AssignmentShapesAreClassifiedAsync()
    {
        var tree = CSharpSyntaxTree.ParseText(Source);
        var compilation = CSharpCompilation.Create(
            "FlagAssignment",
            [tree],
            [RuntimeMetadataReferences.CoreLibrary],
            new(OutputKind.DynamicallyLinkedLibrary));
        var model = compilation.GetSemanticModel(tree);
        var options = compilation.GetTypeByMetadataName("Options")!;

        var expected = new[] { true, false, false, false, false, false, true, false };
        var index = 0;
        foreach (var node in (await tree.GetRootAsync()).DescendantNodes())
        {
            if (node is not AssignmentExpressionSyntax assignment)
            {
                continue;
            }

            var actual = BlazorFlagAssignment.AssignsFlag(assignment, SyntaxKind.TrueLiteralExpression, "Flag", options, model, CancellationToken.None);

            await Assert.That(actual).IsEqualTo(expected[index]);
            index++;
        }

        await Assert.That(index).IsEqualTo(expected.Length);
    }
}
