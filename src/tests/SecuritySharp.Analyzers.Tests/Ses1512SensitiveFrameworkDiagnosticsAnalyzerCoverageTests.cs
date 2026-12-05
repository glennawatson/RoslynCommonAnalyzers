// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeDiagnostics = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1512SensitiveFrameworkDiagnosticsAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the assignment target filter of <see cref="Ses1512SensitiveFrameworkDiagnosticsAnalyzer"/>.</summary>
public class Ses1512SensitiveFrameworkDiagnosticsAnalyzerCoverageTests
{
    /// <summary>Verifies an unrelated assignment of true is not mistaken for a sensitive logging switch.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnrelatedAssignmentIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                private bool _ready;

                public void M(bool[] flags)
                {
                    _ready = true;
                    flags[0] = true;
                }

                public bool IsReady => _ready;
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeDiagnostics.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
