// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;
using VerifyDateOnly = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2017UseDateOnlyOrTimeOnlyAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for non-property reads and partial framework support in <see cref="Sst2017UseDateOnlyOrTimeOnlyAnalyzer"/>.</summary>
public class Sst2017UseDateOnlyOrTimeOnlyAnalyzerCoverageTests
{
    /// <summary>Verifies a field or a static property named like the members is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonInstancePropertyReadsAreCleanAsync() => RunAsync(
            """
            using System;

            public class Holder
            {
                public DateTime Date;

                public static DateTime TimeOfDay => default;
            }

            public class C
            {
                public DateTime M(Holder holder) => holder.Date;

                public DateTime N() => Holder.TimeOfDay;
            }
            """,
            AnalyzerFrameworks.Net80);

    /// <summary>Verifies a framework that only has a date-only type reports the date read and not the time read.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FrameworkWithOnlyDateOnlyReportsDateReadsAsync() => RunAsync(
            """
            namespace System
            {
                public readonly struct DateOnly
                {
                }
            }

            public class C
            {
                public System.DateTime M(System.DateTime value) => {|SST2017:value.Date|};

                public System.TimeSpan N(System.DateTime value) => value.TimeOfDay;
            }
            """,
            AnalyzerFrameworks.Net48);

    /// <summary>Verifies a framework that only has a time-only type reports the time read and not the date read.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FrameworkWithOnlyTimeOnlyReportsTimeReadsAsync() => RunAsync(
            """
            namespace System
            {
                public readonly struct TimeOnly
                {
                }
            }

            public class C
            {
                public System.DateTime M(System.DateTime value) => value.Date;

                public System.TimeSpan N(System.DateTime value) => {|SST2017:value.TimeOfDay|};
            }
            """,
            AnalyzerFrameworks.Net48);

    /// <summary>Verifies a compilation without System.DateTime stays clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public async Task CompilationWithoutDateTimeIsCleanAsync()
    {
        var tree = CSharpSyntaxTree.ParseText(
            """
            public class Holder
            {
                public int Date => 0;
            }

            public class C
            {
                public int M(Holder holder) => holder.Date;
            }
            """);
        var compilation = CSharpCompilation.Create(
            "NoDateTime",
            [tree],
            [],
            new(OutputKind.DynamicallyLinkedLibrary));
        var diagnostics = await compilation
            .WithAnalyzers([new Sst2017UseDateOnlyOrTimeOnlyAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(CancellationToken.None);
        await Assert.That(diagnostics).IsEmpty();
    }

    /// <summary>Runs the analyzer against the given reference set.</summary>
    /// <param name="source">The markup source.</param>
    /// <param name="references">The reference assemblies to compile against.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, ReferenceAssemblies references)
    {
        var test = new VerifyDateOnly.Test { ReferenceAssemblies = references, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
