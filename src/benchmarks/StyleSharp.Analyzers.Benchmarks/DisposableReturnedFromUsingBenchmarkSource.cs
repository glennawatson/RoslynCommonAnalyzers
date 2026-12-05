// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Benchmarks;

/// <summary>Builds synthetic source for disposable-returned-from-using analyzer benchmarks.</summary>
internal static class DisposableReturnedFromUsingBenchmarkSource
{
    /// <summary>Builds a compilation unit that exercises clean or violating using-local returns.</summary>
    /// <param name="types">The number of synthetic types to emit.</param>
    /// <param name="violating">Whether to emit disposable-returned-from-using rule violations.</param>
    /// <returns>The generated source text.</returns>
    internal static string Generate(int types, bool violating) =>
        $$"""
           namespace Bench;

           public sealed class Res : System.IDisposable
           {
               public string Name => string.Empty;

               public void Dispose()
               {
               }
           }

           {{BenchmarkSourceText.JoinBlocks(types, i => GenerateType(i, violating))}}
           """;

    /// <summary>Builds one clean or violating using-local type.</summary>
    /// <param name="index">The synthetic type index.</param>
    /// <param name="violating">Whether to emit a violating type.</param>
    /// <returns>The generated type block.</returns>
    private static string GenerateType(int index, bool violating) =>
        violating ? GenerateViolatingType(index) : GenerateCleanType(index);

    /// <summary>Builds one clean type that returns a member instead of the using local.</summary>
    /// <param name="index">The synthetic type index.</param>
    /// <returns>The generated type block.</returns>
    private static string GenerateCleanType(int index) =>
        $$"""
           public sealed class C{{index}}
           {
               public string M()
               {
                   using var r = new Res();
                   return r.Name;
               }

               public string Borrowed()
               {
                   using var r = new Res();
                   return Use(() => r);
               }

               private static string Use(System.Func<Res> borrow) => borrow().Name;
           }
           """;

    /// <summary>Builds one violating type that returns the disposed using local.</summary>
    /// <param name="index">The synthetic type index.</param>
    /// <returns>The generated type block.</returns>
    private static string GenerateViolatingType(int index) =>
        $$"""
           public sealed class C{{index}}
           {
               public Res M()
               {
                   using var r = new Res();
                   return r;
               }
           }
           """;
}
