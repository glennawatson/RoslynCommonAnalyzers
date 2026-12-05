// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;

using VerifyExitStatus = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2499ProcessExitStatusAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2499 wait-call scan over different invocation shapes.</summary>
public class Sst2499ProcessExitStatusAnalyzerCoverageTests
{
    /// <summary>Checks the scan walks past unrelated calls and finds a bare wait call.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BareWaitCallAfterOtherInvocationShapesIsReportedAsync() =>
        RunAsync("""
            using System;
            using System.Diagnostics;

            public class C
            {
                public int Run(Process process, Func<Action> factory)
                {
                    factory()();
                    Helper();
                    WaitForExit();
                    return {|SST2499:process.ExitCode|};
                }

                private static void Helper()
                {
                }

                private static void WaitForExit()
                {
                }
            }
            """);

    /// <summary>Checks a member whose invocations are never a wait call is clean.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NoWaitCallAmongOtherInvocationShapesIsCleanAsync() =>
        RunAsync("""
            using System;
            using System.Diagnostics;

            public class C
            {
                public int Run(Process process, Func<Action> factory)
                {
                    factory()();
                    Helper();
                    return process.ExitCode;
                }

                private static void Helper()
                {
                }
            }
            """);

    /// <summary>Runs the verifier against the .NET 11 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new VerifyExitStatus.Test { ReferenceAssemblies = DotNet11ReferenceAssemblies.Net110, TestCode = source, };

        await test.RunAsync(CancellationToken.None);
    }
}
