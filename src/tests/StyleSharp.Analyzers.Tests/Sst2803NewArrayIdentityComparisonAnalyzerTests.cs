// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2803NewArrayIdentityComparisonAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests SST2803.</summary>
public class Sst2803NewArrayIdentityComparisonAnalyzerTests
{
    /// <summary>Verifies the analyzer reports the targeted case without flagging its nearby alternatives.</summary>
    /// <param name="source">Code with diagnostic markup on the expected locations.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("class C { bool Same(int[] values) => values {|SST2803:==|} new[] { 1 }; }")]
    [Arguments("class C { bool Different(int[] values) => values {|SST2803:!=|} (int[])[1, 2]; }")]
    [Arguments("class C { bool Same(int[] values, int[] other) => values == other; bool Missing(int[] values) => values == null; }")]
    [Arguments("class C { bool Cached(int[] values) => values == (int[])[]; }")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReportsOnlyTheTargetedCaseAsync(string source, CancellationToken cancellationToken) =>
        new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(cancellationToken);
}
