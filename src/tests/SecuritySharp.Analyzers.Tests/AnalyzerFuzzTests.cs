// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Fuzzes every SecuritySharp analyzer and code fix with generated programs.</summary>
public class AnalyzerFuzzTests
{
    /// <summary>The analyzers and code fixes of this package.</summary>
    private static readonly AnalyzerFuzzSet Set = AnalyzerFuzzHarness.Discover(
        typeof(Ses1601NonConstantSystemPromptAnalyzer).Assembly,
        typeof(Ses1005NonConstantTimeSecretComparisonCodeFixProvider).Assembly);

    /// <summary>Verifies no generated program crashes an analyzer or is broken by a code fix.</summary>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GeneratedProgramsNeitherCrashAnalyzersNorBreakFixesAsync(CancellationToken cancellationToken) =>
        AnalyzerFuzzHarness.CheckAsync(CSharpProgramGen.Program, Set, cancellationToken);
}
