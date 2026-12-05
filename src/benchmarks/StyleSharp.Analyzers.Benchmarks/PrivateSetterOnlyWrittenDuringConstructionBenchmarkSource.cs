// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Benchmarks;

/// <summary>Builds synthetic source for private-setter-only-written-during-construction analyzer benchmarks (SST2332).</summary>
internal static class PrivateSetterOnlyWrittenDuringConstructionBenchmarkSource
{
    /// <summary>Builds a compilation unit of types holding <c>get; private set;</c> auto-properties.</summary>
    /// <param name="types">The number of synthetic types to emit.</param>
    /// <param name="violating">Whether to emit rule violations.</param>
    /// <returns>The generated source text.</returns>
    /// <remarks>
    /// The clean types keep the exact property shape, so every one reaches the write scan: one is written by a
    /// method after construction and one through another instance inside a constructor, which is still a write
    /// after that instance was built.
    /// </remarks>
    internal static string Generate(int types, bool violating) =>
        $$"""
           namespace Bench;

           {{BenchmarkSourceText.JoinBlocks(types, i => violating ? GenerateViolatingType(i) : GenerateCleanType(i))}}
           """;

    /// <summary>Builds one type whose private setters are written after construction.</summary>
    /// <param name="index">The synthetic type index.</param>
    /// <returns>The generated type block.</returns>
    private static string GenerateCleanType(int index) =>
        $$"""
           public sealed class C{{index}}
           {
               public C{{index}}(int count, C{{index}} other)
               {
                   Count = count;
                   other.Name = "copied";
               }

               public int Count { get; private set; }

               public string Name { get; private set; } = string.Empty;

               public void Increment() => Count++;
           }
           """;

    /// <summary>Builds one type whose private setters are written only in its constructor.</summary>
    /// <param name="index">The synthetic type index.</param>
    /// <returns>The generated type block.</returns>
    private static string GenerateViolatingType(int index) =>
        $$"""
           public sealed class V{{index}}
           {
               public V{{index}}(int count, string name)
               {
                   Count = count;
                   Name = name;
               }

               public int Count { get; private set; }

               public string Name { get; private set; }

               public int Twice() => Count * 2;
           }
           """;
}
