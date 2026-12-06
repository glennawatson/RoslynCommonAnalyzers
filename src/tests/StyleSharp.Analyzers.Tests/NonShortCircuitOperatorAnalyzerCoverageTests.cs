// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.NonShortCircuitOperatorAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the operand and lambda checks of <see cref="NonShortCircuitOperatorAnalyzer"/> (SST1468 and SST2415).</summary>
public class NonShortCircuitOperatorAnalyzerCoverageTests
{
    /// <summary>Verifies an integer bitwise operator is left alone.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task IntegerBitwiseOperatorsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int left, int right) => (left & right) | (left & 1);

                public int N(int left, bool flag) => flag ? 1 : left;
            }
            """);

    /// <summary>Verifies a boolean operator in an expression-tree lambda is skipped.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExpressionTreeLambdaIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;
            using System.Linq.Expressions;

            public class C
            {
                public Expression<Func<bool, bool, bool>> M() => (a, b) => a & b;
            }
            """);

    /// <summary>Verifies a boolean operator in an ordinary delegate lambda is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DelegateLambdaIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public Func<bool, bool, bool> M() => (a, b) => a {|SST1468:&|} b;
            }
            """);

    /// <summary>Verifies a typeless operand and a compilation without Expression&lt;T&gt; are handled cleanly.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task TypelessOperandAndMissingExpressionTreeTypeAreHandledAsync()
    {
        await new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                public class C
                {
                    public void M(bool right)
                    {
                        _ = null & right;
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);

        var tree = CSharpSyntaxTree.ParseText(
            """
            using System;

            public class C
            {
                public Func<bool, bool, bool> M() => (a, b) => a & b;
            }
            """);
        var compilation = CSharpCompilation.Create(
            "Minimal",
            [tree],
            [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
            new(OutputKind.DynamicallyLinkedLibrary));
        var diagnostics = await compilation
            .WithAnalyzers([new NonShortCircuitOperatorAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(CancellationToken.None);
        await Assert.That(diagnostics).Count().IsEqualTo(1);
    }

    /// <summary>Verifies an operator in a statement-bodied lambda is reported, with the right operand doing work.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OperatorInsideStatementBodyIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class C
            {
                public bool M(bool a)
                {
                    Func<bool> f = () =>
                    {
                        return a {|SST2415:&|} Check();
                    };

                    return f();
                }

                private static bool Check() => true;
            }
            """);
}
