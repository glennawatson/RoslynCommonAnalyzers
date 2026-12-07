// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StyleSharp.Analyzers.Benchmarks;

/// <summary>Builds synthetic source for readonly ref fields of mutable structs in a ref struct.</summary>
internal static class ReadonlyRefMutableStructFieldBenchmarkSource
{
    /// <summary>Builds a readonly ref struct holding writable or readonly ref fields to a mutable struct.</summary>
    /// <param name="members">The number of synthetic fields to emit.</param>
    /// <param name="violating">Whether to emit <c>readonly ref readonly</c> fields, which copy on a mutating call.</param>
    /// <returns>The generated source text.</returns>
    internal static string Generate(int members, bool violating) =>
        $$"""
           namespace Bench;

           internal struct Mutable
           {
               public int Value;

               public void Increment() => Value++;
           }

           internal readonly ref struct ReadonlyRefMutableStructFieldBench
           {
           {{BenchmarkSourceText.JoinBlocks(members, i => GenerateField(i, violating))}}
           }
           """;

    /// <summary>Builds one synthetic field and a member that calls a mutating method through it.</summary>
    /// <param name="index">The synthetic field index.</param>
    /// <param name="violating">Whether to emit a reportable shape.</param>
    /// <returns>The generated field source.</returns>
    /// <remarks>
    /// Both shapes are private and mutated, so the clean shape is silent only because the field is a writable
    /// reference, and the violating shape reports only after the rule scans the type's uses.
    /// </remarks>
    private static string GenerateField(int index, bool violating) =>
        violating
            ? $"private readonly ref readonly Mutable _value{index};\n    internal void Touch{index}() => _value{index}.Increment();"
            : $"private readonly ref Mutable _value{index};\n    internal void Touch{index}() => _value{index}.Increment();";
}
