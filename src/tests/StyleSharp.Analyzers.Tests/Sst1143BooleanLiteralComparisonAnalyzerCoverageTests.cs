// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using VerifyBooleanLiteral = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1143BooleanLiteralComparisonAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for operand shapes in <see cref="Sst1143BooleanLiteralComparisonAnalyzer"/>.</summary>
public class Sst1143BooleanLiteralComparisonAnalyzerCoverageTests
{
    /// <summary>Verifies comparisons whose other operand is certainly a plain boolean are reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CertainlyBooleanOperandsAreReportedAsync() => VerifyBooleanLiteral.VerifyAnalyzerAsync(
            """
            public class C
            {
                public bool Negated(bool flag) => {|SST1143:!flag == true|};

                public bool Pattern(object value) => {|SST1143:(value is null) == true|};

                public bool LiteralOnTheLeft(bool flag) => {|SST1143:true == flag|};

                public bool NotEqual(bool flag) => {|SST1143:flag != false|};

                public bool Coalesced(bool? flag) => {|SST1143:(flag ?? false) == true|};

                public bool Bitwise(bool left, bool right) => {|SST1143:(left & right) == true|};
            }
            """);

    /// <summary>Verifies a nullable boolean compared with a literal is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NullableBooleanOperandIsCleanAsync() => VerifyBooleanLiteral.VerifyAnalyzerAsync(
            """
            public class C
            {
                public bool M(bool? flag) => flag == true;

                public bool N(bool? flag) => true == flag;
            }
            """);

    /// <summary>Verifies non-boolean unary operands fall back to semantic type inspection.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonLogicalUnaryOperandIsCleanAsync() =>
        new VerifyBooleanLiteral.Test { CompilerDiagnostics = CompilerDiagnostics.None, TestCode = "public class C { public bool M(int x) => (+x) == true; }" }
            .RunAsync(CancellationToken.None);
}
