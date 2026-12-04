// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2804ForwardTimeProviderToDelayAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests SST2804.</summary>
public class Sst2804ForwardTimeProviderToDelayAnalyzerTests
{
    /// <summary>Verifies the analyzer reports the targeted case without flagging its nearby alternatives.</summary>
    /// <param name="source">Code with diagnostic markup on the expected locations.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("""
        using System;
        using System.Threading;
        using System.Threading.Tasks;
        class C
        {
            Task Wait(TimeSpan delay, TimeProvider time, CancellationToken token) => {|SST2804:Task.Delay(delay, token)|};
        }
        """)]
    [Arguments("""
        using System;
        using System.Threading;
        using System.Threading.Tasks;
        class C
        {
            Task Wait(TimeSpan delay, TimeProvider time, CancellationToken token) => Task.Delay(delay, time, token);
        Task RealTime(TimeSpan delay) => Task.Delay(delay);
        }
        """)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReportsOnlyTheTargetedCaseAsync(string source, CancellationToken cancellationToken) =>
        new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(cancellationToken);
}
