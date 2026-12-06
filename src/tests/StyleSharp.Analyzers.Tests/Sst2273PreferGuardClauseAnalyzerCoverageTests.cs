// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using VerifyGuardAnalyzer = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2273PreferGuardClauseAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the name-reference classification and condition type check of <see cref="Sst2273PreferGuardClauseAnalyzer"/>.</summary>
public class Sst2273PreferGuardClauseAnalyzerCoverageTests
{
    /// <summary>The path the analyzer config file is added at in the test workspace.</summary>
    private const string EditorConfigPath = "/.editorconfig";

    /// <summary>The configuration that enables the opt-in rule.</summary>
    private const string Config = "root = true\n\n[*.cs]\ndotnet_diagnostic.SST2273.severity = warning\n";

    /// <summary>Verifies a same-named reference that is not an unqualified use does not block the guard.</summary>
    /// <param name="usage">The statement that mentions the moved name in a non-binding position.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("_ = other.count;")]
    [Arguments("_ = other?.count;")]
    [Arguments("Call(count: 1);")]
    [Arguments("_ = new { count = 1 };")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NonBindingNameReferenceStillReportsAsync(string usage) =>
        RunAsync(
            $$"""
            class Other { public int count; }

            class C
            {
                void Call(int count) { _ = count; }

                void M(Other other, bool ready)
                {
                    {{usage}}
                    {|SST2273:if|} (ready) { var count = 1; _ = count; }
                }
            }
            """);

    /// <summary>Verifies qualified type names that end in the moved name do not block the guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task QualifiedTypeNamesStillReportAsync()
    {
        await RunAsync(
            """
            class Outer { public class count { } }

            class C
            {
                void M(Outer.count first, bool ready)
                {
                    {|SST2273:if|} (ready) { var count = 1; _ = count; }
                }
            }
            """);

        await RunAsync(
            """
            class count { }

            class C
            {
                void M(global::count first, bool ready)
                {
                    {|SST2273:if|} (ready) { var count = 1; _ = count; }
                }
            }
            """);
    }

    /// <summary>Verifies a member access whose receiver is the moved name blocks the guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ReceiverUseOfMovedNameIsCleanAsync() => RunAsync(
            """
            class C
            {
                int count;

                void M(bool ready)
                {
                    _ = count.ToString();
                    if (ready) { var count = 1; _ = count; }
                }
            }
            """);

    /// <summary>Verifies a condition that is not of type bool is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonBooleanConditionIsCleanAsync() => RunAsync(
            """
            class Flag
            {
                public static implicit operator bool(Flag flag) => flag != null;
            }

            class C
            {
                void M(Flag flag)
                {
                    if (flag) { Work(); Work(); }
                }

                void Work() { }
            }
            """);

    /// <summary>Verifies a typeless condition under error recovery is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task TypelessConditionIsCleanAsync()
    {
        var test = new VerifyGuardAnalyzer.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                class C
                {
                    void M()
                    {
                        if (null)
                        {
                            Work();
                            Work();
                        }
                    }

                    void Work() { }
                }
                """,
        };
        test.TestState.AnalyzerConfigFiles.Add((EditorConfigPath, Config));
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs the analyzer with the opt-in rule enabled.</summary>
    /// <param name="source">The markup source.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyGuardAnalyzer.Test { TestCode = source };
        test.TestState.AnalyzerConfigFiles.Add((EditorConfigPath, Config));
        await test.RunAsync(CancellationToken.None);
    }
}
