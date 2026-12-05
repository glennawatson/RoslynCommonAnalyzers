// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;

namespace StyleSharp.Analyzers.Benchmarks;

/// <summary>Generates SST1139 benchmark sources.</summary>
internal static class UseLiteralSuffixBenchmarkSource
{
    /// <summary>Generates a source file of numeric casts.</summary>
    /// <param name="members">The number of members to generate.</param>
    /// <param name="violating">Whether the casts can take a literal suffix.</param>
    /// <returns>The generated source.</returns>
    internal static string Generate(int members, bool violating) =>
        $$"""
           namespace Bench;

           internal sealed class UseLiteralSuffixBench
           {
           {{BenchmarkSourceText.JoinBlocks(members, i => violating ? GenerateViolating(i) : GenerateClean(i))}}
           }
           """;

    /// <summary>Builds casts a suffix cannot replace: already suffixed, an int cast, a variable, and hex to double.</summary>
    /// <param name="index">The member index.</param>
    /// <returns>The generated member.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string GenerateClean(int index) =>
        string.Create(CultureInfo.InvariantCulture, $"internal double Clean{index}(int value) => 1L + (int){index} + (long)value + (double)0x{index:X};");

    /// <summary>Builds casts a suffix replaces.</summary>
    /// <param name="index">The member index.</param>
    /// <returns>The generated member.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string GenerateViolating(int index) =>
        string.Create(CultureInfo.InvariantCulture, $"internal double Violating{index}() => (long){index} + (double){index} + (long)0x{index:X}0;");
}
