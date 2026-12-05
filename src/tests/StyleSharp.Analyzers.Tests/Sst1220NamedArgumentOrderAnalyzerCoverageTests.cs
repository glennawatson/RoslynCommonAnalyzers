// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers.Tests;
using VerifyNamedOrder = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1220NamedArgumentOrderAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for argument-list shapes and parameter lookup in <see cref="Sst1220NamedArgumentOrderAnalyzer"/>.</summary>
public class Sst1220NamedArgumentOrderAnalyzerCoverageTests
{
    /// <summary>The position of the second parameter in the sample method.</summary>
    private const int SecondPosition = 1;

    /// <summary>Verifies an object creation without an argument list is ignored.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CreationWithoutArgumentListIsCleanAsync() => VerifyNamedOrder.VerifyAnalyzerAsync(
            """
            public class Widget
            {
                public int Size { get; set; }
            }

            public class C
            {
                public Widget Make() => new Widget { Size = 1 };
            }
            """);

    /// <summary>Verifies a call that mixes positional and named arguments is ignored.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MixedPositionalAndNamedArgumentsAreCleanAsync() => VerifyNamedOrder.VerifyAnalyzerAsync(
            """
            public class C
            {
                public int Add(int first, int second) => first + second;

                public int Run() => Add(1, second: 2);
            }
            """);

    /// <summary>Verifies the parameter lookup returns the declaration position, or -1 for an unknown name.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ParameterPositionFindsNamesAsync()
    {
        var tree = CSharpSyntaxTree.ParseText("public class C { public void M(int first, int second) { } }");
        var compilation = CSharpCompilation.Create("ParameterPosition", [tree], [RuntimeMetadataReferences.CoreLibrary]);
        var method = (IMethodSymbol)compilation.GetTypeByMetadataName("C")!.GetMembers("M")[0];

        await Assert.That(Sst1220NamedArgumentOrderAnalyzer.ParameterPosition(method, "second")).IsEqualTo(SecondPosition);
        await Assert.That(Sst1220NamedArgumentOrderAnalyzer.ParameterPosition(method, "missing")).IsEqualTo(-1);
    }
}
