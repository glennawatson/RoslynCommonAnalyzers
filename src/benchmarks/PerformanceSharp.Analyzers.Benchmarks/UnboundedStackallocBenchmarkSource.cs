// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace PerformanceSharp.Analyzers.Benchmarks;

/// <summary>Builds synthetic source for unbounded-stackalloc analyzer benchmarks.</summary>
internal static class UnboundedStackallocBenchmarkSource
{
    /// <summary>Builds a compilation unit that exercises clean or violating unbounded-stackalloc patterns.</summary>
    /// <param name="types">The number of synthetic types to emit.</param>
    /// <param name="violating">Whether to emit rule violations.</param>
    /// <returns>The generated source text.</returns>
    internal static string Generate(int types, bool violating) =>
        $$"""
           using System;

           namespace Bench;

           {{BenchmarkSourceText.JoinBlocks(types, i => GenerateType(i, violating))}}
           """;

    /// <summary>Builds one clean or violating type.</summary>
    /// <param name="index">The synthetic type index.</param>
    /// <param name="violating">Whether to emit a violating type.</param>
    /// <returns>The generated type block.</returns>
    private static string GenerateType(int index, bool violating) =>
        violating ? GenerateViolatingType(index) : GenerateCleanType(index);

    /// <summary>Builds one clean type.</summary>
    /// <param name="index">The synthetic type index.</param>
    /// <returns>The generated type block.</returns>
    private static string GenerateCleanType(int index) =>
        $$"""
           public sealed class C{{index}}
           {
               private const int DigestBytes = sizeof(ulong);

               public static int HashLength => DigestBytes;

               public int M(int length)
               {
                   Span<byte> buffer = length <= 512 ? stackalloc byte[length] : new byte[length];
                   return buffer.Length;
               }

               public int Hash()
               {
                   Span<byte> buffer = stackalloc byte[HashLength];
                   return buffer.Length;
               }

               public int Capped(int length)
               {
                   Span<byte> min = stackalloc byte[Math.Min(length, 256)];
                   Span<byte> clamp = stackalloc byte[Math.Clamp(length, 0, 256)];
                   return min.Length + clamp.Length;
               }
           }
           """;

    /// <summary>Builds one violating type.</summary>
    /// <param name="index">The synthetic type index.</param>
    /// <returns>The generated type block.</returns>
    private static string GenerateViolatingType(int index) =>
        $$"""
           public sealed class C{{index}}
           {
               public int M(int length)
               {
                   Span<byte> buffer = stackalloc byte[length];
                   return buffer.Length;
               }

               public int RuntimeCapped(int length, int budget)
               {
                   Span<byte> min = stackalloc byte[Math.Min(length, budget)];
                   Span<byte> clamp = stackalloc byte[Math.Clamp(length, 0, budget)];
                   return min.Length + clamp.Length;
               }
           }
           """;
}
