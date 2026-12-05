// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Diagnosers;

namespace SecuritySharp.Analyzers.Benchmarks;

/// <summary>Allocation-profile benchmarks for SES1004 startup, ordinary GUID uses, and GUIDs flowing into secret-named sinks.</summary>
[System.Diagnostics.DebuggerDisplay("GuidAsSecretProfiledAllocBenchmarks: {Types}")]
[ShortRunJob]
[EventPipeProfiler(EventPipeProfile.GcVerbose)]
public class GuidAsSecretProfiledAllocBenchmarks
{
    /// <summary>The analyzer and prepared clean and violating compilations.</summary>
    private SingleAnalyzerBenchmarkState _state = null!;

    /// <summary>The empty compilation that isolates fixed registration costs.</summary>
    private AnalyzerBenchmarkScenario _startup;

    /// <summary>Gets or sets the number of generated types.</summary>
    [Params(BenchmarkParameterValues.SmallTypeCount, BenchmarkParameterValues.LargeTypeCount)]
    public int Types { get; set; }

    /// <summary>Prepares compilable corpora and checks every expected diagnostic count.</summary>
    /// <returns>A task representing the asynchronous setup.</returns>
    [GlobalSetup]
    public async Task SetupAsync()
    {
        _state = GuidAsSecretBenchmarkCases.Create(Types);
        _startup = GuidAsSecretBenchmarkCases.CreateStartup();
        await GuidAsSecretBenchmarkCases.ValidateAsync(_startup, _state.Analyzers, expectedCount: 0).ConfigureAwait(false);
        await GuidAsSecretBenchmarkCases.ValidateAsync(_state.CleanScenario, _state.Analyzers, expectedCount: 0).ConfigureAwait(false);
        await GuidAsSecretBenchmarkCases.ValidateAsync(_state.ViolatingScenario, _state.Analyzers, Types * GuidAsSecretBenchmarkSource.ReportsPerType).ConfigureAwait(false);
    }

    /// <summary>Profiles fixed analyzer registration on an empty type.</summary>
    /// <returns>The diagnostic count, which must be zero.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<int> Startup() => AnalyzerBenchmarkRunner.GetDiagnosticCountAsync(_startup, _state.Analyzers);

    /// <summary>Profiles GUIDs flowing into ordinary sinks.</summary>
    /// <returns>The diagnostic count, which must be zero.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<int> Clean() => SingleAnalyzerBenchmarkHelper.RunCleanAsync(_state);

    /// <summary>Profiles GUIDs flowing into secret-named locals, members and parameters, including params.</summary>
    /// <returns>The diagnostic count expected for the generated corpus.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<int> Violating() => SingleAnalyzerBenchmarkHelper.RunViolatingAsync(_state);
}
