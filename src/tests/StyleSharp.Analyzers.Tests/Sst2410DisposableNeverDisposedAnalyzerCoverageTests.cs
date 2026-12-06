// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using RoslynCommon.Analyzers.Tests;
using VerifyNeverDisposed = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2410DisposableNeverDisposedAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers property reads, switch sections and top-level statements in <see cref="Sst2410DisposableNeverDisposedAnalyzer"/>.</summary>
public class Sst2410DisposableNeverDisposedAnalyzerCoverageTests
{
    /// <summary>Verifies a property read on the local is not a transfer of ownership.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task PropertyReadStillReportsAsync()
    {
        const string Source = """
            public class C
            {
                public long M()
                {
                    System.IO.MemoryStream uninitialized = null;
                    _ = uninitialized;
                    System.IO.MemoryStream neverInitialized;
                    var {|SST2410:stream|} = new System.IO.MemoryStream();
                    return stream.Length;
                }
            }
            """;
        var test = new VerifyNeverDisposed.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a local declared in a switch section is analyzed.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task SwitchSectionLocalIsReportedAsync()
    {
        const string Source = """
            public class C
            {
                public long M(int value)
                {
                    switch (value)
                    {
                        case 1:
                            var {|SST2410:stream|} = new System.IO.MemoryStream();
                            return stream.Length;
                        default:
                            return 0;
                    }
                }
            }
            """;
        var test = new VerifyNeverDisposed.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a top-level statement local has no block to scan and is left alone.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task TopLevelLocalIsCleanAsync()
    {
        const string Source = """
            var stream = new System.IO.MemoryStream();
            System.Console.WriteLine(stream.Length);
            """;
        var test = new VerifyNeverDisposed.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        test.SolutionTransforms.Add(static (solution, projectId) =>
            solution.WithProjectCompilationOptions(projectId, solution.GetProject(projectId)!.CompilationOptions!.WithOutputKind(OutputKind.ConsoleApplication)));
        await test.RunAsync(CancellationToken.None);
    }
}
