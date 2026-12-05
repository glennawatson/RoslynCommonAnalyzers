// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Benchmarks;

/// <summary>Builds synthetic source for the while-to-for conversion analyzer benchmarks.</summary>
internal static class UseForOverWhileBenchmarkSource
{
    /// <summary>Builds a compilation unit that exercises the clean or the violating shape.</summary>
    /// <param name="types">The number of synthetic types to emit.</param>
    /// <param name="violating">Whether to emit rule violations.</param>
    /// <returns>The generated source text.</returns>
    internal static string Generate(int types, bool violating) =>
        $$"""
           namespace Bench;

           {{BenchmarkSourceText.JoinBlocks(types, i => violating ? GenerateViolatingType(i) : GenerateCleanType(i))}}
           """;

    /// <summary>Builds one clean synthetic type.</summary>
    /// <param name="index">The synthetic type index.</param>
    /// <returns>The generated type block.</returns>
    private static string GenerateCleanType(int index) =>
        $$"""
           public sealed class C{{index}}
           {
               public int Sum(int count)
               {
                   var total = 0;
                   for (var i = 0; i < count; i++)
                   {
                       total += i;
                   }

                   return total;
               }

               public int BodyLocalStep(int total, int blockSize)
               {
                   var blocks = 0;
                   var first = 0;
                   while (first < total)
                   {
                       var step = System.Math.Min(total - first, blockSize);
                       blocks++;
                       first += step;
                   }

                   return blocks;
               }

               public int JumpingCounter(int count)
               {
                   var total = 0;
                   var i = 0;
                   while (i < count)
                   {
                       i = i > 0 ? i + 1 : i;
                       total += i;
                       i++;
                   }

                   return total;
               }

               public int CounterPassedByReference(int count)
               {
                   var total = 0;
                   var i = 0;
                   while (i < count)
                   {
                       Advance(ref i);
                       total += i;
                       i++;
                   }

                   return total;
               }

               private static void Advance(ref int value) => value++;
           }
           """;

    /// <summary>Builds one violating synthetic type.</summary>
    /// <param name="index">The synthetic type index.</param>
    /// <returns>The generated type block.</returns>
    private static string GenerateViolatingType(int index) =>
        $$"""
           public sealed class V{{index}}
           {
               public int Sum(int count)
               {
                   var total = 0;
                   int i = 0;
                   while (i < count)
                   {
                       total += i;
                       i++;
                   }

                   return total;
               }
           }
           """;
}
