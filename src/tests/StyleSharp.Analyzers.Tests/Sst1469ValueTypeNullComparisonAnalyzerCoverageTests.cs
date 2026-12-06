// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1469ValueTypeNullComparisonAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the operand type checks of <see cref="Sst1469ValueTypeNullComparisonAnalyzer"/> (SST1469).</summary>
public class Sst1469ValueTypeNullComparisonAnalyzerCoverageTests
{
    /// <summary>Verifies nullable value types, unconstrained type parameters and reference types are clean.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NullableTypeParameterAndReferenceComparisonsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public bool M(int? value) => value == null;

                public bool N<T>(T value) => value != null;

                public bool P(string value) => null == value;

                public bool Q(int value, int other) => value == other;
            }
            """);

    /// <summary>Verifies a comparison of a plain value type with null is reported on either side.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonNullableValueTypeComparisonIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public struct S
            {
            }

            public class C
            {
                public bool M(int value) => {|SST1469:value == null|};

                public bool N(int value) => {|SST1469:null != value|};
            }
            """);

    /// <summary>Verifies a struct-constrained type parameter under error recovery is excluded by TypeKind.TypeParameter.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StructConstrainedTypeParameterComparisonIsCleanAsync() =>
        new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                public class C
                {
                    public bool M<T>(T value)
                        where T : struct => value == null;
                }
                """,
        }.RunAsync(CancellationToken.None);
}
