// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Benchmarks;

/// <summary>Builds synthetic source for SST2000 null guards on generic parameters.</summary>
internal static class RefStructNullGuardBenchmarkSource
{
    /// <summary>Builds generic methods whose null guard either can or cannot become <c>ThrowIfNull</c>.</summary>
    /// <param name="members">The number of synthetic methods to emit.</param>
    /// <param name="violating">Whether the type parameter can be boxed, so the guard is reported.</param>
    /// <returns>The generated source text.</returns>
    internal static string Generate(int members, bool violating) =>
        $$"""
           namespace Bench;

           internal static class RefStructNullGuardBench
           {
           {{BenchmarkSourceText.JoinBlocks(members, i => GenerateMember(i, violating))}}
           }
           """;

    /// <summary>Builds one generic method with a null guard.</summary>
    /// <param name="index">The synthetic member index.</param>
    /// <param name="violating">Whether to emit a reportable shape.</param>
    /// <returns>The generated member block.</returns>
    /// <remarks>
    /// Both shapes match the guard's syntax, so the clean shape is silent only because a type parameter that
    /// allows ref structs cannot be passed as <c>object?</c>.
    /// </remarks>
    private static string GenerateMember(int index, bool violating) =>
        $$"""
           internal static void M{{index}}<T>(T value){{(violating ? string.Empty : " where T : allows ref struct")}}
           {
               if (value is null)
               {
                   throw new System.ArgumentNullException(nameof(value));
               }
           }
           """;
}
