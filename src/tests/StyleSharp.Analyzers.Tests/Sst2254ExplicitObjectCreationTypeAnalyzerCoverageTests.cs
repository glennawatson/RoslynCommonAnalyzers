// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2254ExplicitObjectCreationTypeAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the type name checks of <see cref="Sst2254ExplicitObjectCreationTypeAnalyzer"/> (SST2254).</summary>
public class Sst2254ExplicitObjectCreationTypeAnalyzerCoverageTests
{
    /// <summary>Verifies target-typed creations of tuple and unresolved types are left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task TupleAndUnresolvedTargetsAreCleanAsync()
    {
        var test = new Verify.Test
        {
            TestCode = """
                public class C
                {
                    public void M()
                    {
                        (int, int) pair = new();
                        Missing missing = new();
                        Missing other = new(1, 2);
                    }
                }
                """,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a target-typed creation inside a generic type whose nested type name binds differently stays clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task ExplicitFormBindingToDifferentTypeIsCleanAsync()
    {
        var tree = CSharpSyntaxTree.ParseText(
            """
            public class Box<T>
            {
                public class Inner
                {
                }

                public Box<int>.Inner Make() => new();
            }
            """);
        var compilation = CSharpCompilation.Create(
            "ExplicitCheck",
            [tree],
            [RuntimeMetadataReferences.CoreLibrary],
            new(OutputKind.DynamicallyLinkedLibrary));
        var model = compilation.GetSemanticModel(tree);
        var root = await tree.GetRootAsync(CancellationToken.None);
        var creation = root.DescendantNodes().OfType<ImplicitObjectCreationExpressionSyntax>().Single();
        var type = model.GetTypeInfo(creation).Type!;

        await Assert.That(Sst2254ExplicitObjectCreationTypeAnalyzer.ExplicitFormBindsToSameType(model, creation, type, "Inner")).IsFalse();

        const string config = "root = true\n\n[*.cs]\ndotnet_diagnostic.SST2254.severity = warning\n";
        var test = new Verify.Test
        {
            TestCode = """
                public class Outer<T>
                {
                    public class Item
                    {
                    }

                    public Outer<int>.Item Make() => new();
                }
                """,
        };
        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", config));
        await test.RunAsync(CancellationToken.None);
    }
}
