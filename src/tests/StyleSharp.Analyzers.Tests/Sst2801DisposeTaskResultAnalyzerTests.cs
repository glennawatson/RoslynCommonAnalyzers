// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2801DisposeTaskResultAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests SST2801.</summary>
public class Sst2801DisposeTaskResultAnalyzerTests
{
    /// <summary>Verifies the analyzer reports the targeted case without flagging its nearby alternatives.</summary>
    /// <param name="source">Code with diagnostic markup on the expected locations.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("using System.IO; using System.Threading.Tasks; class C { void Run() { using var stream = {|SST2801:Task.FromResult(new MemoryStream())|}; } }")]
    [Arguments("using System.IO; using System.Threading.Tasks; class C { void Run(Task<Stream> pending) { using ({|SST2801:pending|}) { } } }")]
    [Arguments("""
        using System.IO;
        using System.Threading.Tasks;
        class C
        {
            async Task Run()
        {
            using var stream = await Task.FromResult(new MemoryStream());
        using var number = Task.FromResult(42);
        } }
        """)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReportsOnlyTheTargetedCaseAsync(string source, CancellationToken cancellationToken) =>
        new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(cancellationToken);
}
