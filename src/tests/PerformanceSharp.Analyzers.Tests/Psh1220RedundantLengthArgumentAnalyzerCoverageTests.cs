// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1220RedundantLengthArgumentAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the rejection paths of <see cref="Psh1220RedundantLengthArgumentAnalyzer"/>.</summary>
public class Psh1220RedundantLengthArgumentAnalyzerCoverageTests
{
    /// <summary>Verifies a length read through another member is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OtherMemberAsLengthIsSilentAsync() =>
        VerifyAsync(
            """
            public static class Holder
            {
                public static int Value = 1;
            }

            public class C
            {
                public string M(string text) => text.Substring(0, Holder.Value);
            }
            """);

    /// <summary>Verifies a <c>Length</c> that does not resolve, as on an <c>ArraySegment</c>, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnresolvedLengthIsSilentAsync()
    {
        const string Source = """
            using System;

            public class C
            {
                public ReadOnlySpan<char> M(ArraySegment<char> segment) => segment.AsSpan(0, segment.Length);
            }
            """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a slice whose parameters are not two ints is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SliceWithNonIntParameterIsSilentAsync() =>
        VerifyAsync(
            """
            public class Slicer
            {
                public int Length => 0;

                public int Slice(int start, long count) => 0;
            }

            public class C
            {
                public int M(Slicer slicer) => slicer.Slice(1, slicer.Length - 1);
            }
            """);

    /// <summary>Verifies user types that borrow the names of the framework span and memory types are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SameNamedTypesOutsideSystemAreSilentAsync() =>
        VerifyAsync(
            """
            namespace Mine
            {
                public class Span { public int Length => 0; public int Slice(int a, int b) => 0; }

                public class ReadOnlySpan { public int Length => 0; public int Slice(int a, int b) => 0; }

                public class Memory { public int Length => 0; public int Slice(int a, int b) => 0; }

                public class ReadOnlyMemory { public int Length => 0; public int Slice(int a, int b) => 0; }

                public class MemoryExtensions { public int Length => 0; public int Slice(int a, int b) => 0; }

                public class C
                {
                    public int M(Span a, ReadOnlySpan b, Memory c, ReadOnlyMemory d, MemoryExtensions e) =>
                        a.Slice(1, a.Length - 1) + b.Slice(1, b.Length - 1) + c.Slice(1, c.Length - 1) + d.Slice(1, d.Length - 1) + e.Slice(1, e.Length - 1);
                }
            }
            """);

    /// <summary>Verifies a non-zero start with a bare length is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonZeroStartWithBareLengthIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public string M(string text) => text.Substring(1, text.Length);
            }
            """);

    /// <summary>Verifies a subtraction from another receiver's length is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SubtractionFromOtherLengthIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public string M(string text, string other) => text.Substring(1, other.Length - 1);
            }
            """);

    /// <summary>Verifies a subtraction of a different start is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SubtractionOfDifferentStartIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public string M(string text) => text.Substring(1, text.Length - 2);
            }
            """);

    /// <summary>Verifies a zero start with a length read from another receiver is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ZeroStartWithOtherLengthIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public string M(string text, string other) => text.Substring(0, other.Length);
            }
            """);

    /// <summary>Verifies a zero start with a plain literal length is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ZeroStartWithLiteralLengthIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public string M(string text) => text.Substring(0, 3);
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
