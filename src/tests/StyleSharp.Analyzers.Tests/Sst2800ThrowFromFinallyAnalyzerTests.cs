// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2800ThrowFromFinallyAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests SST2800.</summary>
public class Sst2800ThrowFromFinallyAnalyzerTests
{
    /// <summary>Verifies the analyzer reports the targeted case without flagging its nearby alternatives.</summary>
    /// <param name="source">Code with diagnostic markup on the expected locations.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("class C { void Run() { try { } finally { {|SST2800:throw|} new System.InvalidOperationException(); } } }")]
    [Arguments("class C { string Read() => string.Empty; string Run() { try { return Read(); } finally { _ = Read() ?? {|SST2800:throw|} new System.Exception(); } } }")]
    [Arguments("class C { void Run() { try { } finally { try { throw new System.Exception(); } catch (System.Exception) { } } } }")]
    [Arguments("class C { void Run() { try { } finally { System.Action deferred = () => throw new System.Exception(); } } }")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReportsOnlyTheTargetedCaseAsync(string source, CancellationToken cancellationToken) =>
        new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(cancellationToken);

    /// <summary>Verifies a throw in an assembly attribute argument, outside every member, is not reported.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ThrowOutsideEveryMemberIsNotReportedAsync(CancellationToken cancellationToken) =>
        new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net80,
            TestCode = "[assembly: System.Obsolete(null ?? throw null)]",
            CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None,
        }.RunAsync(cancellationToken);
}
