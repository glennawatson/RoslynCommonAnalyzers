// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.Tests;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="BlazorComponentHelper"/>.</summary>
public class BlazorComponentHelperCoverageTests
{
    /// <summary>Verifies a resolved attribute yields its type and an unresolved attribute yields nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AttributeTypeIsResolvedOnlyWhenItBindsAsync()
    {
        var tree = CSharpSyntaxTree.ParseText(
            """
            [System.Obsolete]
            public class Known
            {
            }

            [Missing]
            public class Unknown
            {
            }
            """);
        var compilation = CSharpCompilation.Create(
            "AttributeType",
            [tree],
            [RuntimeMetadataReferences.CoreLibrary],
            new(OutputKind.DynamicallyLinkedLibrary));
        var model = compilation.GetSemanticModel(tree);

        var attributes = new List<AttributeSyntax>();
        foreach (var node in (await tree.GetRootAsync()).DescendantNodes())
        {
            if (node is AttributeSyntax attribute)
            {
                attributes.Add(attribute);
            }
        }

        var known = BlazorComponentHelper.GetAttributeType(model, attributes[0], CancellationToken.None);
        var unknown = BlazorComponentHelper.GetAttributeType(model, attributes[1], CancellationToken.None);

        await Assert.That(known?.Name).IsEqualTo("ObsoleteAttribute");
        await Assert.That(unknown).IsNull();
    }
}
