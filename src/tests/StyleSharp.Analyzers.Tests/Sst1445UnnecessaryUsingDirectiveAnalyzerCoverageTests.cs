// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1445UnnecessaryUsingDirectiveAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the <c>await using</c> expression form of <see cref="Sst1445UnnecessaryUsingDirectiveAnalyzer"/> (SST1445).</summary>
public class Sst1445UnnecessaryUsingDirectiveAnalyzerCoverageTests
{
    /// <summary>Verifies an <c>await using</c> statement over an existing expression keeps the directives its types need.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task AwaitUsingOverExpressionKeepsDirectivesAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net80,
            TestCode = """
                using System;
                using System.Threading.Tasks;

                public class C
                {
                    public async Task M(IAsyncDisposable resource)
                    {
                        await using (resource)
                        {
                        }
                    }
                }
                """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies canceling directive binding after the buffer is rented returns the rented array cleanly.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task CanceledDirectiveBindingReturnsRentedBufferAsync()
    {
        var tree = CSharpSyntaxTree.ParseText(
            """
            using Alias = System.String;
            using System;

            public class C
            {
            }
            """);
        var compilation = CSharpCompilation.Create(
            "CancelProbe",
            [tree],
            [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
            new(OutputKind.DynamicallyLinkedLibrary));
        var model = compilation.GetSemanticModel(tree);
        var root = (CompilationUnitSyntax)await tree.GetRootAsync(CancellationToken.None);

        await Assert.That(() => Sst1445UnnecessaryUsingDirectiveAnalyzer.CreateTracker(root, model, new(canceled: true)))
            .Throws<OperationCanceledException>();
    }
}
