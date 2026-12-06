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

    /// <summary>Verifies creations typed mid-edit, where the constructor or the shell flag does not bind, are left alone.</summary>
    /// <param name="creation">The object creation expression.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("new ProcessStartInfo(name, 1, 2) { UseShellExecute = true }")]
    [Arguments("new object(name) { UseShellExecute = true }")]
    public async Task UnboundCreationIsSilentAsync(string creation)
    {
        var test = new AnalyzeShell.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = $$"""
                         using System.Diagnostics;

                         public class C
                         {
                             public void M(string name) => _ = {{creation}};
                         }
                         """,
            CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeShell.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
