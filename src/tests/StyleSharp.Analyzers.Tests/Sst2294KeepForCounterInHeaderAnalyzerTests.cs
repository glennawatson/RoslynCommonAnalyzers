// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2294KeepForCounterInHeaderAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests when a counted for loop should keep both its stop test and its step in the header.</summary>
public class Sst2294KeepForCounterInHeaderAnalyzerTests
{
    /// <summary>Checks that split loop headers are warnings without configuration.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UsesWarningSeverityByDefaultAsync()
    {
        var descriptor = new Sst2294KeepForCounterInHeaderAnalyzer().SupportedDiagnostics[0];
        await Assert.That(descriptor.DefaultSeverity).IsEqualTo(DiagnosticSeverity.Warning);
    }

    /// <summary>Checks classic comparisons, array bounds, and header and body updates using older reference assemblies.</summary>
    /// <param name="loop">The loop with expected diagnostic markup, if any.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("for (int i = 0;; i++) { {|SST2294:if|} (i >= bound) break; Use(i); }")]
    [Arguments("for (int i = 0;; ++i) { {|SST2294:if|} (values.Length <= i) { break; } Use(i); }")]
    [Arguments("var items = new System.Collections.Generic.List<int>(); for (int i = 0;; i++) { {|SST2294:if|} (i >= items.Count) break; Use(i); }")]
    [Arguments("for (int i = 0; i < values.Length; ({|SST2294:other|})++) { Use(i); i += 2; }")]
    [Arguments("for (int i = bound; i > 0; {|SST2294:other|} -= 2) { Use(i); --i; }")]
    [Arguments("int tally = 0; for (int i = 0; i < bound; {|SST2294:tally|}++) { Use(i); i++; }")]
    [Arguments("for (int i = 0; i < bound; i++) { Use(i); }")]
    [Arguments("for (int i = 0; i < bound; other++) { Use(i); }")]
    [Arguments("for (int i = 0; i < other; other--) { Use(i); i++; }")]
    [Arguments("for (int i = 0; i < bound; i++, other++) { Use(i); }")]
    [Arguments("for (int i = 0; i < bound; other++, other++) { Use(i); i++; }")]
    [Arguments("for (int i = 0; i < bound; other++) { if (other == 0) i++; }")]
    [Arguments("for (int i = 0; i < bound; other++) { i++; Use(i); }")]
    [Arguments("for (int i = 0;; i++) { if (other >= bound) break; Use(i); }")]
    [Arguments("for (int i = 0;; i++) { if (i >= bound) return; Use(i); }")]
    [Arguments("for (int i = 0;; i++) { if (i >= bound) { Use(i); break; } Use(i); }")]
    [Arguments("for (int i = 0;; i++) { Use(i); if (i >= bound) break; }")]
    [Arguments("for (int i = 0;; i++) { if (i >= bound) break; }")]
    [Arguments("for (int i = 0;; i++) { if (i >= bound) break; else Use(i); }")]
    [Arguments("for (int i = 0;; other++) { if (i >= bound) break; Use(i); i++; }")]
    [Arguments("for (int i = 0;; i++) { if (i >= i) break; Use(i); }")]
    [Arguments("for (int i = 0;; i++) { if (i >= GetBound()) break; Use(i); }")]
    [Arguments("for (int i = 0;; i++) { if (i >= values.Rank) break; Use(i); }")]
    [Arguments("for (int i = 0; i < bound; _total++) { Use(i); i++; }")]
    [Arguments("for (int i = 0; i < bound; byRef++) { Use(i); i++; }")]
    [Arguments("for (int i = 0;; i = i + 1) { if (i >= bound) break; Use(i); }")]
    [Arguments("for (int i = 0;; i++) { if (values[i] == 0) break; Use(i); }")]
    [Arguments("for (int i = 0;; i++) { if (i >= bound && other == 0) break; Use(i); }")]
    [Arguments("for (int i = 0;; i++) { if (ShouldStop(i)) break; Use(i); }")]
    [Arguments("for (float i = 0;; i++) { if (i >= bound) break; Use(0); }")]
    [Arguments("for (int i = 0, j = 0;; i++) { if (i >= bound) break; Use(j); }")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ClassicLoopsAsync(string loop, CancellationToken cancellationToken) =>
        VerifyAsync(loop, LanguageVersion.CSharp5, AnalyzerFrameworks.NetStandard20, CompilerDiagnostics.Errors, cancellationToken);

    /// <summary>Checks native integers, relational patterns, and malformed source.</summary>
    /// <param name="loop">The loop with expected diagnostic markup, if any.</param>
    /// <param name="version">The C# version used for the test input.</param>
    /// <param name="compilerDiagnostics">Which compiler diagnostics to check for the input.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("for (int i = 0;; i++) { {|SST2294:if|} (i is (< 0 or >= 10)) break; Use(i); }", LanguageVersion.CSharp9, CompilerDiagnostics.Errors)]
    [Arguments("for (int i = 0; i is not (>= 10); {|SST2294:other|}++) { Use(i); i++; }", LanguageVersion.CSharp9, CompilerDiagnostics.Errors)]
    [Arguments("for (int i = 0;; i++) { if (i is >= 10) break; Use(i); }", LanguageVersion.CSharp8, CompilerDiagnostics.None)]
    [Arguments("for (nint i = 0;; i++) { {|SST2294:if|} (i >= bound) break; Use((int)i); }", LanguageVersion.CSharp9, CompilerDiagnostics.Errors)]
    [Arguments("System.ReadOnlySpan<int> span = values; for (int i = 0;; i += 2) { {|SST2294:if|} (i >= span.Length) break; Use(span[i]); }", LanguageVersion.CSharp9, CompilerDiagnostics.Errors)]
    [Arguments("for (ref int i = ref other;; i++) { if (i >= bound) break; Use(i); }", LanguageVersion.CSharp9, CompilerDiagnostics.Errors)]
    [Arguments("ref int tally = ref other; for (int i = 0; i < bound; tally++) { Use(i); i++; }", LanguageVersion.CSharp9, CompilerDiagnostics.Errors)]
    [Arguments("for (int i = 0;; i++) { if (i is var x) break; Use(i); }", LanguageVersion.CSharp9, CompilerDiagnostics.Errors)]
    [Arguments("for (int i = 0;; i++) { if (i >= missing) break; Use(i); }", LanguageVersion.CSharp9, CompilerDiagnostics.None)]
    [Arguments("for (int i = 0; i < bound; missing++) { Use(i); i++; }", LanguageVersion.CSharp9, CompilerDiagnostics.None)]
    [Arguments("ulong huge = ulong.MaxValue; for (int i = 0;; i++) { if (i >= huge) break; Use(i); }", LanguageVersion.CSharp9, CompilerDiagnostics.None)]
    [Arguments("for (int i = 0;; i++) { if (i is >= ulong.MaxValue) break; Use(i); }", LanguageVersion.CSharp9, CompilerDiagnostics.None)]
    [Arguments("for (int i = 0;; i += \"x\") { if (i >= bound) break; Use(i); }", LanguageVersion.CSharp9, CompilerDiagnostics.None)]
    [Arguments("for (int i = 0; i < bound; other++) { int i = 0; Use(i); i++; }", LanguageVersion.CSharp9, CompilerDiagnostics.None)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ModernAndIncompleteLoopsAsync(string loop, LanguageVersion version, CompilerDiagnostics compilerDiagnostics, CancellationToken cancellationToken) =>
        VerifyAsync(loop, version, AnalyzerFrameworks.Net90, compilerDiagnostics, cancellationToken);

    /// <summary>Runs the analyzer with the reference assemblies and language version available to the input.</summary>
    /// <param name="loop">The loop text.</param>
    /// <param name="version">The input language version.</param>
    /// <param name="framework">The input framework.</param>
    /// <param name="compilerDiagnostics">The compiler diagnostics the verifier checks.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    private static Task VerifyAsync(string loop, LanguageVersion version, ReferenceAssemblies framework, CompilerDiagnostics compilerDiagnostics, CancellationToken cancellationToken)
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = framework,
            CompilerDiagnostics = compilerDiagnostics,
            TestCode = $$"""
                class C
                {
                    int _total;

                    void M(int bound, int other, int[] values, ref int byRef)
                    {
                        {{loop}}
                    }

                    static void Use(int value) { }

                    static int GetBound() { return 3; }

                    static bool ShouldStop(int value) { return value == 3; }
                }
                """,
        };
        test.SolutionTransforms.Add((solution, projectId) =>
        {
            var options = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, options.WithLanguageVersion(version));
        });

        return test.RunAsync(cancellationToken);
    }
}
