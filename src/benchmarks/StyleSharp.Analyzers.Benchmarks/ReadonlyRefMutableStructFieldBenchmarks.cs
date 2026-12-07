// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;

namespace StyleSharp.Analyzers.Benchmarks;

/// <summary>Memory benchmarks for SST1456 on readonly ref fields of mutable structs.</summary>
[System.Diagnostics.DebuggerDisplay("ReadonlyRefMutableStructFieldBenchmarks: {Nodes}")]
[MemoryDiagnoser]
[ShortRunJob]
public class ReadonlyRefMutableStructFieldBenchmarks
{
    /// <summary>The prepared benchmark state.</summary>
    private SingleAnalyzerBenchmarkState _state = null!;

    /// <summary>Gets or sets the synthetic node count used for each benchmark corpus.</summary>
    [Params(BenchmarkParameterValues.SmallNodeCount, BenchmarkParameterValues.LargeNodeCount)]
    public int Nodes { get; set; }

    /// <summary>Builds the clean and violating scenarios once per parameter set.</summary>
    [GlobalSetup]
    public void Setup() => _state = ReadonlyRefMutableStructFieldBenchmarkCases.Create(Nodes);

    /// <summary>Benchmarks writable readonly ref fields, which are skipped before their uses are scanned.</summary>
    /// <returns>The number of diagnostics produced.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public Task<int> ReadonlyRefMutableStructField_Clean() => SingleAnalyzerBenchmarkHelper.RunCleanAsync(_state);

    /// <summary>Benchmarks the clean source with an analyzer that reports nothing, the floor the clean path is measured against.</summary>
    /// <returns>The number of diagnostics produced.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark(Baseline = true)]
    public Task<int> ReadonlyRefMutableStructField_CleanCompilerBaseline() => SingleAnalyzerBenchmarkHelper.RunCleanCompilerBaselineAsync(_state);

    /// <summary>Benchmarks the violating source with an analyzer that reports nothing, the floor the violating path is measured against.</summary>
    /// <returns>The number of diagnostics produced.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public Task<int> ReadonlyRefMutableStructField_ViolatingCompilerBaseline() => SingleAnalyzerBenchmarkHelper.RunCompilerBaselineAsync(_state);

    /// <summary>Benchmarks readonly ref readonly fields called through a mutating member.</summary>
    /// <returns>The number of diagnostics produced.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public Task<int> ReadonlyRefMutableStructField_Violating() => SingleAnalyzerBenchmarkHelper.RunViolatingAsync(_state);
}
