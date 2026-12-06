// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.Tests;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the resolution cache handling in <see cref="CancellationTokenOverload"/>.</summary>
public class CancellationTokenOverloadCoverageTests
{
    /// <summary>A call with a cancellable sibling overload and a token parameter in scope.</summary>
    private const string Source = """
        using System.Threading;
        using System.Threading.Tasks;

        public class C
        {
            public Task M(CancellationToken token) => Task.Delay(5);
        }
        """;

    /// <summary>Verifies the token target resolves with no cache, with an empty cache and with a warm cache.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TargetResolvesWithAndWithoutCacheAsync()
    {
        var tree = CSharpSyntaxTree.ParseText(Source);
        var compilation = CSharpCompilation.Create("TokenOverloads", [tree], [RuntimeMetadataReferences.CoreLibrary]);
        var model = compilation.GetSemanticModel(tree);
        var tokenType = compilation.GetTypeByMetadataName(CancellationTokenScope.TokenMetadataName);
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

        await Assert.That(tokenType).IsNotNull();
        await Assert.That(invocation).IsNotNull();

        var cache = new ConcurrentDictionary<ISymbol, ImmutableArray<CancellationTokenOverload.TokenTarget>>(SymbolEqualityComparer.Default);
        var withoutCache = CancellationTokenOverload.TryFind(model, invocation!, tokenType!, null, CancellationToken.None);
        var cold = CancellationTokenOverload.TryFind(model, invocation!, tokenType!, cache, CancellationToken.None);
        var warm = CancellationTokenOverload.TryFind(model, invocation!, tokenType!, cache, CancellationToken.None);

        await Assert.That(withoutCache.HasValue).IsTrue();
        await Assert.That(cold.HasValue).IsTrue();
        await Assert.That(warm.HasValue).IsTrue();
        await Assert.That(cache.Count).IsEqualTo(1);
    }

    /// <summary>Verifies arguments that no overload accepts do not count as binding to the target.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ArgumentsThatBindNothingDoNotReachTargetAsync()
    {
        var tree = CSharpSyntaxTree.ParseText(Source);
        var compilation = CSharpCompilation.Create("TokenOverloadMisses", [tree], [RuntimeMetadataReferences.CoreLibrary]);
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

        var model = compilation.GetSemanticModel(tree);
        var target = (IMethodSymbol)model.GetSymbolInfo(invocation!, CancellationToken.None).Symbol!;
        var arguments = SyntaxFactory.ParseArgumentList("(\"a\", \"b\", \"c\")");

        await Assert.That(CancellationTokenOverload.BindsToTarget(model, invocation!, arguments, target)).IsFalse();
    }
}
