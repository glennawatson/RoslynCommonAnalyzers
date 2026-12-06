// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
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

    /// <summary>Verifies a covariant array slice whose <c>AsMemory</c> result would not convert to the wanted element type is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CovariantMemorySliceIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System;

            public class C
            {
                public ReadOnlyMemory<object> M(string[] data) => data[1..3];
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

    /// <summary>Verifies the framework probe finds a range slice only when an array-and-range <c>AsSpan</c> or <c>AsMemory</c> exists.</summary>
    /// <param name="source">The source declaring the framework types, compiled with no references.</param>
    /// <param name="expected">Whether a range slice is available.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("", false)]
    [Arguments("namespace System { public static class MemoryExtensions { } }", false)]
    [Arguments("namespace System { public struct Range { } public static class MemoryExtensions { } }", false)]
    [Arguments("namespace System { public struct Range { } public static class MemoryExtensions { public static void AsSpan(int[] a, int b) { } } }", false)]
    [Arguments("namespace System { public struct Range { } public static class MemoryExtensions { public static void AsSpan(int[] a, Range r) { } } }", true)]
    [Arguments("namespace System { public struct Range { } public static class MemoryExtensions { public static void AsMemory(int[] a, Range r) { } } }", true)]
    public async Task RangeSliceProbeRequiresArrayRangeOverloadAsync(string source, bool expected)
    {
        var compilation = CSharpCompilation.Create("RangeProbe", [CSharpSyntaxTree.ParseText(source)]);
        await Assert.That(Psh1019UseAsSpanOverRangeIndexerAnalyzer.HasRangeSlice(compilation)).IsEqualTo(expected);
    }

    /// <summary>Verifies only a single positional range argument counts as a range indexer.</summary>
    /// <param name="access">The element access expression.</param>
    /// <param name="expected">Whether the shape matches.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("a[1..2]", true)]
    [Arguments("a[1..2, 3]", false)]
    [Arguments("a[x: 1..2]", false)]
    [Arguments("a[ref r]", false)]
    [Arguments("a[1]", false)]
    public async Task RangeIndexerShapeRequiresOnePositionalRangeAsync(string access, bool expected)
    {
        var expression = (ElementAccessExpressionSyntax)SyntaxFactory.ParseExpression(access);
        await Assert.That(Psh1019UseAsSpanOverRangeIndexerAnalyzer.IsRangeIndexerShape(expression)).IsEqualTo(expected);
    }
}
