// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeProcess = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1301ProcessArgumentsCompositionAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the constant and overload checks of <see cref="Ses1301ProcessArgumentsCompositionAnalyzer"/>.</summary>
public class Ses1301ProcessArgumentsCompositionAnalyzerCoverageTests
{
    /// <summary>Verifies a fully constant composition is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConstantCompositionIsSilentAsync() =>
        VerifyAsync(
            """
            using System.Diagnostics;

            public class C
            {
                public void M() => Process.Start("cmd", "/c " + "dir");
            }
            """);

    /// <summary>Verifies a composed argument list passed to the enumerable overload is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EnumerableOverloadIsSilentAsync() =>
        VerifyAsync(
            """
            using System.Diagnostics;

            public class Parts
            {
                public static string[] operator +(Parts left, Parts right) => new string[0];
            }

            public class C
            {
                public void M(Parts a, Parts b) => Process.Start("cmd", a + b);
            }
            """);

    /// <summary>Verifies an element assignment of a composition is not mistaken for the arguments property.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ElementAssignmentIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public void M(string[] items, string text) => items[0] = "a" + text;
            }
            """);

    /// <summary>Verifies a <c>Start</c> call whose second argument names another parameter has no arguments slot to check.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OtherNamedSecondArgumentIsSilentAsync() =>
        VerifyAsync(
            """
            public class Runner
            {
                public void Start(string fileName, string other) { }
            }

            public class C
            {
                public void M(Runner runner, string text) => runner.Start("cmd", other: "a" + text);
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeProcess.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
