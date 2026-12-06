// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyCoalesce = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2453NullCoalesceToNullAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2453 constant-null fallback type comparison.</summary>
public class Sst2453NullCoalesceToNullAnalyzerCoverageTests
{
    /// <summary>Checks a constant-null fallback that widens the result type is not reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task WideningNullFallbackIsCleanAsync() =>
        VerifyCoalesce.VerifyAnalyzerAsync("""
            class C
            {
                object M(string text) => text ?? (object)null;
            }
            """);

    /// <summary>Checks a constant-null fallback that keeps the result type is reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SameTypeNullFallbackIsReportedAsync() =>
        VerifyCoalesce.VerifyAnalyzerAsync("""
            class C
            {
                string M(string text) => {|SST2453:text ?? null|};
            }
            """);

    /// <summary>Checks a typeless coalesce expression under error recovery is ignored.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task TypelessCoalesceUnderErrorRecoveryIsCleanAsync()
    {
        const string Source = """
            class C
            {
                void M()
                {
                    _ = M ?? null;
                }
            }
            """;
        var test = new VerifyCoalesce.Test { CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
