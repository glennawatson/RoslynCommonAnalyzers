// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.PrecedenceAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the operator pairs <see cref="PrecedenceAnalyzer"/> accepts and rejects (SST1407 and SST1408).</summary>
public class PrecedenceAnalyzerCoverageTests
{
    /// <summary>Verifies an arithmetic operator under a comparison is not a precedence mix.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ArithmeticUnderComparisonIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public bool M(int x, int y, int z) => x * y == z;

                public bool N(int x, int y, int z) => x + y < z;
            }
            """);

    /// <summary>Verifies an operator under a parent of the same category is clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SameCategoryIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int x, int y, int z) => x + y - z;

                public bool N(bool a, bool b, bool c) => a && b && c;
            }
            """);

    /// <summary>Verifies shift mixed with addition is reported on the inner expression.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ShiftMixedWithAdditionIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int M(int x, int y) => x << {|SST1407:1 + y|};

                public int N(int x, int y) => {|SST1407:x * y|} + 1;
            }
            """);

    /// <summary>Verifies a logical and under a logical or is reported.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConditionalMixIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public bool M(bool a, bool b, bool c) => a || {|SST1408:b && c|};
            }
            """);

    /// <summary>Verifies an operator outside the rule classifies as no category.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task UnhandledOperatorHasNoCategoryAsync() =>
        await Assert.That(PrecedenceAnalyzer.ClassifyOperator(SyntaxKind.EqualsExpression)).IsEqualTo(0);

    /// <summary>Verifies pairs that mix a rule operator with an unrelated parent pick no rule.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task SelectRuleReturnsNullForUnrelatedParentsAsync()
    {
        await Assert.That(PrecedenceAnalyzer.SelectRule(SyntaxKind.MultiplyExpression, SyntaxKind.EqualsExpression)).IsNull();
        await Assert.That(PrecedenceAnalyzer.SelectRule(SyntaxKind.LogicalAndExpression, SyntaxKind.EqualsExpression)).IsNull();
        await Assert.That(PrecedenceAnalyzer.SelectRule(SyntaxKind.AddExpression, SyntaxKind.LogicalAndExpression)).IsNull();
    }
}
