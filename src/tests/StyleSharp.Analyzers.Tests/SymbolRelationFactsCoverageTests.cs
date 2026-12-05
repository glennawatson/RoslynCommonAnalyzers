// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RoslynCommon.Analyzers;
using RoslynCommon.Analyzers.Tests;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the symbol shapes <see cref="SymbolFacts"/> and <see cref="TypeRelations"/> meet only in unusual code.</summary>
public class SymbolRelationFactsCoverageTests
{
    /// <summary>Verifies an attribute that does not bind has no class to match by name.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnboundAttributeDoesNotMatchByNameAsync()
    {
        var compilation = CreateCompilation("[Missing] [System.Obsolete] class C { }", allowUnsafe: false);
        var type = compilation.GetTypeByMetadataName("C")!;
        var attributes = type.GetAttributes();

        await Assert.That(SymbolFacts.HasAttributeNamed(attributes, nameof(ObsoleteAttribute))).IsTrue();
        await Assert.That(SymbolFacts.HasAttributeNamed(attributes, "NoSuchAttribute")).IsFalse();
    }

    /// <summary>Verifies a function pointer signature has no containing type and so is not bound by a contract.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FunctionPointerSignatureIsNotBoundByAContractAsync()
    {
        var compilation = CreateCompilation("unsafe class C { public delegate*<int, int> Pointer; }", allowUnsafe: true);
        var field = (IFieldSymbol)compilation.GetTypeByMetadataName("C")!.GetMembers("Pointer")[0];

        await Assert.That(TypeRelations.IsSignatureBoundByContract(((IFunctionPointerTypeSymbol)field.Type).Signature)).IsFalse();
    }

    /// <summary>Builds a compilation over the platform references.</summary>
    /// <param name="source">The source text.</param>
    /// <param name="allowUnsafe">Whether unsafe code is allowed.</param>
    /// <returns>The compilation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static CSharpCompilation CreateCompilation(string source, bool allowUnsafe) =>
        CSharpCompilation.Create(
            "Facts",
            [CSharpSyntaxTree.ParseText(source)],
            RuntimeMetadataReferences.Platform,
            new(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: allowUnsafe));
}
