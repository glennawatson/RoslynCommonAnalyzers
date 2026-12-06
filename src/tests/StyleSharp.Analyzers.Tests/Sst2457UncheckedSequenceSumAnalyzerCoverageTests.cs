// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifySum = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2457UncheckedSequenceSumAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2457 callee shapes.</summary>
public class Sst2457UncheckedSequenceSumAnalyzerCoverageTests
{
    /// <summary>Checks an invocation whose callee is itself an invocation is ignored.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InvokedInvocationResultIsCleanAsync() =>
        VerifySum.VerifyAnalyzerAsync("""
            using System;

            class C
            {
                int M(Func<Func<int>> factory) => unchecked(factory()());
            }
            """);

    /// <summary>Checks a Sum call in an assembly attribute argument, outside every member, is clean.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SumOutsideEveryMemberIsCleanAsync() =>
        new VerifySum.Test { TestCode = "[assembly: System.Obsolete(Sum())]", CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None }
            .RunAsync(CancellationToken.None);
}
