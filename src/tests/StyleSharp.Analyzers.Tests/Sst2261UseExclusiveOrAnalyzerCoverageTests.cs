// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using VerifyExclusiveOr = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2261UseExclusiveOrAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the bitwise form and the conjunction split paths of <see cref="Sst2261UseExclusiveOrAnalyzer"/>.</summary>
public class Sst2261UseExclusiveOrAnalyzerCoverageTests
{
    /// <summary>Verifies the bitwise long form of exclusive-or over booleans is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BitwiseFormIsReportedAsync() => VerifyExclusiveOr.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public bool M(bool x, bool y)
                {
                    return {|SST2261:(x & !y) | (!x & y)|};
                }
            }
            """);

    /// <summary>Verifies conjunctions with both operands negated, or neither, are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConjunctionsWithoutExactlyOneNegationAreCleanAsync()
    {
        await VerifyExclusiveOr.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public bool M(bool x, bool y)
                {
                    return (!x && !y) || (!x && y);
                }
            }
            """);

        await VerifyExclusiveOr.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public bool M(bool x, bool y)
                {
                    return (x && y) || (x && y);
                }
            }
            """);
    }

    /// <summary>Verifies a mirror over nullable booleans is left alone because the operands are not plain booleans.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NullableBooleanOperandsAreCleanAsync() => VerifyExclusiveOr.VerifyAnalyzerAsync(
            """
            internal class C
            {
                public bool? M(bool? x, bool? y)
                {
                    return (x & !y) | (!x & y);
                }
            }
            """);

    /// <summary>Verifies typeless method-group operands under error recovery are ignored.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TypelessMethodGroupOperandIsCleanAsync() =>
        new VerifyExclusiveOr.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                internal class C
                {
                    public void M(bool flag)
                    {
                        _ = (M && !flag) || (!M && flag);
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
