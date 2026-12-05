// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;

using VerifyAnalyzer = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    StyleSharp.Analyzers.Sst2706StaThreadEntryPointAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for SST2706 (a Windows Forms entry point must declare an apartment state).</summary>
public class Sst2706StaThreadEntryPointAnalyzerCoverageTests
{
    /// <summary>The inline stub of the Windows Forms application type the rule gates on.</summary>
    private const string WindowsFormsStub =
        """

        namespace System.Windows.Forms
        {
            public sealed class Application
            {
                public static void Run(object form)
                {
                }
            }
        }
        """;

    /// <summary>Verifies a <c>Main</c> method in a library, where the compilation has no entry point, is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MainInLibraryWithoutEntryPointIsCleanAsync()
    {
        const string Source =
            """
            public static class Program
            {
                public static void Main()
                {
                    System.Windows.Forms.Application.Run(new object());
                }
            }
            """ + WindowsFormsStub;

        var test = new VerifyAnalyzer.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = Source, };
        test.TestState.OutputKind = OutputKind.DynamicallyLinkedLibrary;
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies an unrelated attribute on the entry point does not count as an apartment attribute.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnrelatedAttributeOnEntryPointStillReportedAsync()
    {
        const string Source =
            """
            public static class Program
            {
                [System.Obsolete]
                public static void {|SST2706:Main|}()
                {
                    System.Windows.Forms.Application.Run(new object());
                }
            }
            """ + WindowsFormsStub;

        var test = new VerifyAnalyzer.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = Source, };
        test.TestState.OutputKind = OutputKind.ConsoleApplication;
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies an attribute that does not resolve is skipped and the entry point is still reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnresolvedAttributeOnEntryPointStillReportedAsync()
    {
        const string Source =
            """
            public static class Program
            {
                [Missing]
                public static void {|SST2706:Main|}()
                {
                    System.Windows.Forms.Application.Run(new object());
                }
            }
            """ + WindowsFormsStub;

        var test = new VerifyAnalyzer.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = Source, };
        test.TestState.OutputKind = OutputKind.ConsoleApplication;
        test.CompilerDiagnostics = CompilerDiagnostics.None;
        await test.RunAsync(CancellationToken.None);
    }
}
