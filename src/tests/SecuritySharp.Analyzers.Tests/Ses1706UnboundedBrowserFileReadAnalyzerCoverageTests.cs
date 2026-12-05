// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeBrowserFile = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1706UnboundedBrowserFileReadAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the size classification and ceiling options of <see cref="Ses1706UnboundedBrowserFileReadAnalyzer"/>.</summary>
public class Ses1706UnboundedBrowserFileReadAnalyzerCoverageTests
{
    /// <summary>The browser file stub the rule gates on.</summary>
    private const string BrowserFileStub = """


                                           namespace Microsoft.AspNetCore.Components.Forms
                                           {
                                               public interface IBrowserFile
                                               {
                                                   long Size { get; }

                                                   System.IO.Stream OpenReadStream(long maxAllowedSize = 512000, System.Threading.CancellationToken cancellationToken = default);
                                               }
                                           }
                                           """;

    /// <summary>Verifies a constant that is neither an int nor a long is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnsignedConstantIsSilentAsync() =>
        VerifyAsync(
            """
            using Microsoft.AspNetCore.Components.Forms;

            public class C
            {
                public void Read(IBrowserFile file) => file.OpenReadStream(5u);
            }
            """,
            string.Empty);

    /// <summary>Verifies a size read from an unrelated type is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SizeFromUnrelatedTypeIsSilentAsync() =>
        VerifyAsync(
            """
            using Microsoft.AspNetCore.Components.Forms;

            public class Other
            {
                public long Size { get; set; }
            }

            public class C
            {
                public void Read(IBrowserFile file, Other other) => file.OpenReadStream(other.Size);
            }
            """,
            string.Empty);

    /// <summary>Verifies an invalid rule ceiling falls back to a valid project-wide ceiling.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InvalidRuleCeilingFallsBackToGeneralCeilingAsync() =>
        VerifyAsync(
            """
            using Microsoft.AspNetCore.Components.Forms;

            public class C
            {
                public void Read(IBrowserFile file) => file.OpenReadStream({|SES1706:100|});
            }
            """,
            """
            securitysharp.SES1706.max_bytes = abc
            securitysharp.max_bytes = 20
            """);

    /// <summary>Verifies two unusable ceilings fall back to the default ceiling.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnusableCeilingsFallBackToDefaultAsync() =>
        VerifyAsync(
            """
            using Microsoft.AspNetCore.Components.Forms;

            public class C
            {
                public void Read(IBrowserFile file) => file.OpenReadStream({|SES1706:20_000_000|});
            }
            """,
            """
            securitysharp.SES1706.max_bytes = 0
            securitysharp.max_bytes = abc
            """);

    /// <summary>Verifies a size below a configured rule ceiling is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SizeBelowRuleCeilingIsSilentAsync() =>
        VerifyAsync(
            """
            using Microsoft.AspNetCore.Components.Forms;

            public class C
            {
                public void Read(IBrowserFile file) => file.OpenReadStream(40);
            }
            """,
            "securitysharp.SES1706.max_bytes = 50");

    /// <summary>Runs an analyzer-only verification with the stub and an editorconfig body.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <param name="options">The option lines placed under the C# section, or an empty string.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source, string options)
    {
        var test = new AnalyzeBrowserFile.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source + BrowserFileStub };
        if (options.Length > 0)
        {
            test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", $"root = true\n\n[*.cs]\n{options}\n"));
        }

        await test.RunAsync(CancellationToken.None);
    }
}
