// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeShell = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1302ShellExecuteFileNameAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the constructor argument lookup of <see cref="Ses1302ShellExecuteFileNameAnalyzer"/>.</summary>
public class Ses1302ShellExecuteFileNameAnalyzerCoverageTests
{
    /// <summary>Verifies a shell-execute start info with no file name at all is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NoFileNameIsSilentAsync() =>
        VerifyAsync(
            """
            using System.Diagnostics;

            public class C
            {
                public void M()
                {
                    _ = new ProcessStartInfo { UseShellExecute = true };
                    _ = new ProcessStartInfo() { UseShellExecute = true };
                }
            }
            """);

    /// <summary>Verifies a named constructor file name argument is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NamedConstructorFileNameIsReportedAsync() =>
        VerifyAsync(
            """
            using System.Diagnostics;

            public class C
            {
                public void M(string name) => _ = new ProcessStartInfo(fileName: {|SES1302:name|}) { UseShellExecute = true };
            }
            """);

    /// <summary>Verifies a positional constructor file name argument is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PositionalConstructorFileNameIsReportedAsync() =>
        VerifyAsync(
            """
            using System.Diagnostics;

            public class C
            {
                public void M(string name, string args) => _ = new ProcessStartInfo({|SES1302:name|}, args) { UseShellExecute = true };
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeShell.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
