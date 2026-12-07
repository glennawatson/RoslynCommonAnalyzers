// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;

namespace StyleSharp.Analyzers.Benchmarks;

/// <summary>Memory benchmarks for SST2000 on null guards of generic parameters, with and without <c>allows ref struct</c>.</summary>
[System.Diagnostics.DebuggerDisplay("RefStructNullGuardBenchmarks: {Nodes}")]
[MemoryDiagnoser]
[ShortRunJob]
public class RefStructNullGuardBenchmarks
{
    /// <summary>The prepared benchmark state.</summary>
    private SingleAnalyzerBenchmarkState _state = null!;

    /// <summary>Gets or sets the synthetic node count used for each benchmark corpus.</summary>
    [Params(BenchmarkParameterValues.SmallNodeCount, BenchmarkParameterValues.LargeNodeCount)]
    public int Nodes { get; set; }

    /// <summary>Builds the clean and violating scenarios once per parameter set.</summary>
    [GlobalSetup]
    public void Setup() => _state = RefStructNullGuardBenchmarkCases.Create(Nodes);

    /// <summary>Benchmarks the clean source with an analyzer that reports nothing, the floor the clean path is measured against.</summary>
    /// <returns>The number of diagnostics produced.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark(Baseline = true)]
    public Task<int> RefStructNullGuard_CleanCompilerBaseline() => SingleAnalyzerBenchmarkHelper.RunCleanCompilerBaselineAsync(_state);

    /// <summary>Benchmarks guards on type parameters that allow ref structs, which match syntactically and are then rejected.</summary>
    /// <returns>The number of diagnostics produced.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public Task<int> RefStructNullGuard_Clean() => SingleAnalyzerBenchmarkHelper.RunCleanAsync(_state);

    /// <summary>Benchmarks guards on boxable type parameters, which are reported.</summary>
    /// <returns>The number of diagnostics produced.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public Task<int> RefStructNullGuard_Violating() => SingleAnalyzerBenchmarkHelper.RunViolatingAsync(_state);
}
