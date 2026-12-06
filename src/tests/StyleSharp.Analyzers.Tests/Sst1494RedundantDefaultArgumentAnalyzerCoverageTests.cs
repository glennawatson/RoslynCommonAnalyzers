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
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1494RedundantDefaultArgumentAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the caller-info, null default, initializer and lambda branches of <see cref="Sst1494RedundantDefaultArgumentAnalyzer"/> (SST1494).</summary>
public class Sst1494RedundantDefaultArgumentAnalyzerCoverageTests
{
    /// <summary>Verifies an explicit value for each kind of caller-info parameter is not reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CallerInfoParametersAreNotReportedAsync() =>
        new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net80,
            TestCode = """
                using System.Runtime.CompilerServices;

                public class C
                {
                    public void Member(int x, [CallerMemberName] string name = "")
                    {
                    }

                    public void File(int x, [CallerFilePath] string path = "")
                    {
                    }

                    public void Line(int x, [CallerLineNumber] int line = 0)
                    {
                    }

                    public void Expression(int x, [CallerArgumentExpression("x")] string text = "")
                    {
                    }

                    public void Run()
                    {
                        Member(1, "");
                        File(1, "");
                        Line(1, 0);
                        Expression(1, "");
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);

    /// <summary>Verifies a null argument for a null default is reported, and a non-constant argument is not.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NullDefaultIsReportedAndNonConstantIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            [System.AttributeUsage(System.AttributeTargets.Parameter)]
            public sealed class MarkerAttribute : System.Attribute
            {
            }

            public class C
            {
                public void Nullable(int x, object value = null)
                {
                }

                public void Text(int x, [Marker] string value = "fallback")
                {
                }

                public void Number(int x, int value = 0)
                {
                }

                public void Run(int variable)
                {
                    Nullable(1, {|SST1494:null|});
                    Nullable(1, "kept");
                    Text(1, null);
                    Text(1, {|SST1494:"fallback"|});
                    Number(1, variable);
                }
            }
            """);

    /// <summary>Verifies a redundant argument to a base constructor initializer is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConstructorInitializerArgumentIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class Parent
            {
                public Parent(int value = 0)
                {
                }
            }

            public class Child : Parent
            {
                public Child()
                    : base({|SST1494:0|})
                {
                }
            }
            """);

    /// <summary>Verifies a redundant argument is reported in an ordinary lambda and kept inside an expression tree.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LambdaAndExpressionTreeAreTreatedDifferentlyAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;
            using System.Linq.Expressions;

            public class C
            {
                public int Defaulted(int x, int y = 0) => x + y;

                public Func<int> Delegate() => () => Defaulted(1, {|SST1494:0|});

                public Expression<Func<int>> Tree() => () => Defaulted(1, 0);
            }
            """);

    /// <summary>Verifies assembly-level calls and speculative-omission fallback shapes are handled.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task AssemblyAttributeCallAndOmissionFallbackShapesAreHandledAsync()
    {
        await new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                [assembly: System.Reflection.AssemblyDescription(Helper.Format({|SST1494:0|}))]

                public static class Helper
                {
                    public static string Format(int value = 0) => value.ToString();
                }
                """,
        }.RunAsync(CancellationToken.None);

        var tree = CSharpSyntaxTree.ParseText(
            """
            public sealed class Box
            {
                public Box(int value = 0)
                {
                }

                public void Probe()
                {
                    Box box = new(0);
                    Missing(0);
                    _ = box;
                }
            }
            """);
        var compilation = CSharpCompilation.Create(
            "OmissionProbe",
            [tree],
            [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
            new(OutputKind.DynamicallyLinkedLibrary));
        var model = compilation.GetSemanticModel(tree);
        var root = await tree.GetRootAsync(CancellationToken.None);
        var implicitNew = root.DescendantNodes().OfType<ImplicitObjectCreationExpressionSyntax>().Single();
        var missingCall = root.DescendantNodes().OfType<InvocationExpressionSyntax>().Single();

        await Assert.That(
            Sst1494RedundantDefaultArgumentAnalyzer.OmissionKeepsTheSameTarget(
                model,
                implicitNew,
                implicitNew.ArgumentList!,
                0,
                CancellationToken.None)).IsFalse();
        await Assert.That(
            Sst1494RedundantDefaultArgumentAnalyzer.OmissionKeepsTheSameTarget(
                model,
                missingCall,
                missingCall.ArgumentList,
                0,
                CancellationToken.None)).IsFalse();
    }
}
