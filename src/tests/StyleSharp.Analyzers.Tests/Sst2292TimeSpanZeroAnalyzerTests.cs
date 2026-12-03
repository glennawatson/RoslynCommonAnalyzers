// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2292TimeSpanZeroAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests SST2292.</summary>
public class Sst2292TimeSpanZeroAnalyzerTests
{
    /// <summary>Verifies the analyzer reports the targeted case without flagging its nearby alternatives.</summary>
    /// <param name="source">Code with diagnostic markup on the expected locations.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("using System; class C { TimeSpan Duration => {|SST2292:TimeSpan.FromSeconds(0)|}; }")]
    [Arguments("using System; class C { const byte Delay = 0; TimeSpan Duration => {|SST2292:TimeSpan.FromMilliseconds(Delay)|}; }")]
    [Arguments("using System; class C { TimeSpan Duration => TimeSpan.FromSeconds(1); TimeSpan None => TimeSpan.Zero; }")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReportsOnlyTheTargetedCaseAsync(string source, CancellationToken cancellationToken) =>
        new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(cancellationToken);
}
