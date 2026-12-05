// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1019UseAsSpanOverRangeIndexerAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the rewrite-binding checks in <see cref="Psh1019UseAsSpanOverRangeIndexerAnalyzer"/>.</summary>
public class Psh1019UseAsSpanOverRangeIndexerAnalyzerCoverageTests
{
    /// <summary>Verifies a user extension named <c>AsSpan</c> that wins overload resolution stops the rewrite being offered.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserAsSpanExtensionShadowingTheFrameworkIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System;

            namespace N
            {
                public static class Mine
                {
                    public static ReadOnlySpan<int> AsSpan(this int[] values, Range range) => default;
                }

                public class C
                {
                    public ReadOnlySpan<int> M(int[] data) => data[1..3];
                }
            }
            """);

    /// <summary>Verifies a slice consumed as a mutable span is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SliceConsumedAsMutableSpanIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System;

            public class C
            {
                public Span<int> M(int[] data) => data[1..3];
            }
            """);

    /// <summary>Verifies a generic type in another namespace with a read-only span name is not mistaken for the framework type.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LookalikeReadOnlySpanTypeIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            namespace Other
            {
                public readonly struct ReadOnlySpan<T>
                {
                    public static implicit operator ReadOnlySpan<T>(T[] array) => default;
                }

                public class C
                {
                    public ReadOnlySpan<int> M(int[] data) => data[1..3];
                }
            }
            """);

    /// <summary>Verifies a range slice taken from a string, which is not an array, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonArrayReceiverIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System;

            public class C
            {
                public ReadOnlySpan<char> M(string text) => text[1..3];
            }
            """);
}
