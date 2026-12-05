// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the type and receiver checks in <see cref="EnumerableInvocationHelper"/>.</summary>
public class EnumerableInvocationHelperCoverageTests
{
    /// <summary>The declarations of every type named <c>Enumerable</c> that the namespace checks are run against.</summary>
    private const string Declarations = """
        namespace Other { public static class Enumerable { } }
        namespace Other.Linq { public static class Enumerable { } }
        namespace Outer.System.Linq { public static class Enumerable { } }
        namespace System.Other { public static class Enumerable { } }
        namespace System.Linq { public static class Enumerable { } }
        namespace System.Linq { public static class Different { } }
        """;

    /// <summary>Verifies only the framework <c>System.Linq.Enumerable</c> is recognized.</summary>
    /// <param name="metadataName">The metadata name of the type to inspect.</param>
    /// <param name="expected">Whether the type is the framework enumerable type.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("Other.Enumerable", false)]
    [Arguments("Other.Linq.Enumerable", false)]
    [Arguments("Outer.System.Linq.Enumerable", false)]
    [Arguments("System.Other.Enumerable", false)]
    [Arguments("System.Linq.Different", false)]
    [Arguments("System.Linq.Enumerable", true)]
    public async Task OnlyTheFrameworkEnumerableTypeIsRecognizedAsync(string metadataName, bool expected)
    {
        var compilation = CSharpCompilation.Create(
            "EnumerableNames",
            [CSharpSyntaxTree.ParseText(Declarations)],
            [RuntimeMetadataReferences.CoreLibrary]);
        var type = compilation.GetTypeByMetadataName(metadataName);

        var result = EnumerableInvocationHelper.IsSystemLinqEnumerable(type);

        await Assert.That(result).IsEqualTo(expected);
    }

    /// <summary>Verifies a missing type is not the framework enumerable type.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MissingTypeIsNotTheFrameworkEnumerableAsync()
    {
        var result = EnumerableInvocationHelper.IsSystemLinqEnumerable(null);

        await Assert.That(result).IsFalse();
    }

    /// <summary>Verifies a string method that shares an operator name is not treated as a LINQ call.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task StringMethodIsNotAnEnumerableMethodAsync()
    {
        var tree = CSharpSyntaxTree.ParseText("class C { bool M(string text) => text.Contains('a'); }");
        var compilation = CSharpCompilation.Create(
            "StringReceiver",
            [tree],
            [RuntimeMetadataReferences.CoreLibrary]);
        var model = compilation.GetSemanticModel(tree);
        InvocationExpressionSyntax? invocation = null;
        foreach (var node in (await tree.GetRootAsync()).DescendantNodes())
        {
            if (node is not InvocationExpressionSyntax found)
            {
                continue;
            }

            invocation = found;
            break;
        }

        await Assert.That(invocation).IsNotNull();

        var result = EnumerableInvocationHelper.TryGetEnumerableMethod(invocation!, model, CancellationToken.None, out _);

        await Assert.That(result).IsFalse();
    }
}
