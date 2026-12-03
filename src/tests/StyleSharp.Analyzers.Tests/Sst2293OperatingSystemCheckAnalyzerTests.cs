// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2293OperatingSystemCheckAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Tests SST2293.</summary>
public class Sst2293OperatingSystemCheckAnalyzerTests
{
    /// <summary>Verifies the analyzer reports the targeted case without flagging its nearby alternatives.</summary>
    /// <param name="source">Code with diagnostic markup on the expected locations.</param>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("using System.Runtime.InteropServices; class C { bool Windows() => {|SST2293:RuntimeInformation.IsOSPlatform(OSPlatform.Windows)|}; }")]
    [Arguments("""
        using System.Runtime.InteropServices;
        class C
        {
            bool Check(OSPlatform platform) => RuntimeInformation.IsOSPlatform(platform);
        bool Windows() => System.OperatingSystem.IsWindows();
        }
        """)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReportsOnlyTheTargetedCaseAsync(string source, CancellationToken cancellationToken) =>
        new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net80, TestCode = source }.RunAsync(cancellationToken);

    /// <summary>Verifies that a .NET Standard project is not asked to use a missing API.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task LegacyFrameworkIsCleanAsync(CancellationToken cancellationToken) =>
        new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.NetStandard20,
            TestCode = """
                       using System.Runtime.InteropServices;

                       class C
                       {
                           bool Windows() => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
                       }
                       """,
        }.RunAsync(cancellationToken);
}
