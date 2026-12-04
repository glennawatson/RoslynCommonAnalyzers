// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<PerformanceSharp.Analyzers.Psh1228InvariantInterpolatedStringAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Tests PSH1228.</summary>
public class Psh1228InvariantInterpolatedStringAnalyzerTests
{
    /// <summary>Verifies the analyzer reports the targeted case without flagging its nearby alternatives.</summary>
    /// <param name="source">Code with diagnostic markup on the expected locations.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("""
        using System;
        class C
        {
            string Write(int count) => {|PSH1228:FormattableString.Invariant($"Count: {count}")|};
        }
        """)]
    [Arguments("using System; class C { string Write(FormattableString template) => FormattableString.Invariant(template); }")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReportsOnlyTheTargetedCaseAsync(string source, CancellationToken cancellationToken) =>
        new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(cancellationToken);

    /// <summary>Verifies that a target without the interpolated string handler stays clean.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task LegacyFrameworkIsCleanAsync(CancellationToken cancellationToken) =>
        new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.NetStandard20,
            TestCode = """
                       using System;

                       class C
                       {
                           string Write(int count) => FormattableString.Invariant($"Count: {count}");
                       }
                       """,
        }.RunAsync(cancellationToken);
}
