// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the argument-to-parameter binding helper where an argument finds no parameter.</summary>
public sealed class ArgumentBindingCoverageTests
{
    /// <summary>Verifies a named argument that matches no parameter binds to nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FindParameterReturnsNullForUnknownNamedArgumentAsync()
    {
        var (invocation, method) = Bind(
            """
            class C
            {
                void M(int a) { }
                void Caller() => M(missing: 1);
            }
            """);

        await Assert.That(ArgumentBinding.FindParameter(method, invocation.ArgumentList.Arguments, 0)).IsNull();
    }

    /// <summary>Verifies a positional argument past the last parameter binds to nothing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FindParameterReturnsNullForPositionalArgumentBeyondParametersAsync()
    {
        var (invocation, method) = Bind(
            """
            class C
            {
                void M(int a) { }
                void Caller() => M(1, 2);
            }
            """);

        await Assert.That(ArgumentBinding.FindParameter(method, invocation.ArgumentList.Arguments, 1)).IsNull();
    }

    /// <summary>Compiles a source and returns the first invocation with the method candidate it binds to.</summary>
    /// <param name="source">The source to compile.</param>
    /// <returns>The invocation and the method symbol the call resolves to or its single candidate.</returns>
    /// <exception cref="InvalidOperationException">The source holds no invocation bound to a method.</exception>
    private static (InvocationExpressionSyntax Invocation, IMethodSymbol Method) Bind(string source)
    {
        var (root, model) = SemanticModelFactory.Create(source);
        foreach (var node in root.DescendantNodes())
        {
            if (node is not InvocationExpressionSyntax invocation)
            {
                continue;
            }

            var info = model.GetSymbolInfo(invocation);
            if (info.Symbol is IMethodSymbol bound)
            {
                return (invocation, bound);
            }

            if (!info.CandidateSymbols.IsEmpty && info.CandidateSymbols[0] is IMethodSymbol candidate)
            {
                return (invocation, candidate);
            }
        }

        throw new InvalidOperationException("No bound invocation was found.");
    }
}
