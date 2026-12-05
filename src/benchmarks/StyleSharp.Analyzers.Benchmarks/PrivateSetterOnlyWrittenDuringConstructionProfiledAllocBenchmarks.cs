// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Diagnosers;

namespace StyleSharp.Analyzers.Benchmarks;

/// <summary>Allocation-profile benchmarks for private-setter-only-written-during-construction analysis (SST2332).</summary>
[System.Diagnostics.DebuggerDisplay("PrivateSetterOnlyWrittenDuringConstructionProfiledAllocBenchmarks: {Nodes}")]
[ShortRunJob]
[EventPipeProfiler(EventPipeProfile.GcVerbose)]
public class PrivateSetterOnlyWrittenDuringConstructionProfiledAllocBenchmarks
{
    /// <summary>The prepared benchmark state.</summary>
    private SingleAnalyzerBenchmarkState _state = null!;

    /// <summary>Gets or sets the synthetic node count used for each benchmark corpus.</summary>
    [Params(BenchmarkParameterValues.SmallNodeCount, BenchmarkParameterValues.LargeNodeCount)]
    public int Nodes { get; set; }

    /// <summary>Builds the clean and violating scenarios once per parameter set.</summary>
    [GlobalSetup]
    public void Setup() =>
        _state = SingleAnalyzerBenchmarkCases.Create(
            new Sst2332PrivateSetterOnlyWrittenDuringConstructionAnalyzer(),
            PrivateSetterOnlyWrittenDuringConstructionBenchmarkSource.Generate,
            Nodes);

    /// <summary>Profiles the clean private-setter path.</summary>
    /// <returns>The number of diagnostics produced.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public Task<int> PrivateSetterOnlyWrittenDuringConstruction_Clean() => SingleAnalyzerBenchmarkHelper.RunCleanAsync(_state);

    /// <summary>Profiles the violating private-setter path.</summary>
    /// <returns>The number of diagnostics produced.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public Task<int> PrivateSetterOnlyWrittenDuringConstruction_Violating() => SingleAnalyzerBenchmarkHelper.RunViolatingAsync(_state);
}
