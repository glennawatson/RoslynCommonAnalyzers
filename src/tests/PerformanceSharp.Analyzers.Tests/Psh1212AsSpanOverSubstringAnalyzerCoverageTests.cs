// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1212AsSpanOverSubstringAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the consumer binding and AsSpan lookup in <see cref="Psh1212AsSpanOverSubstringAnalyzer"/>.</summary>
public class Psh1212AsSpanOverSubstringAnalyzerCoverageTests
{
    /// <summary>Verifies a substring passed to a method with a span overload is reported when AsSpan is in scope.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SubstringWithSpanOverloadIsReportedAsync() =>
        VerifyAsync(
            """
            using System;

            public static class Parser
            {
                public static int Parse(string text) => text.Length;

                public static int Parse(ReadOnlySpan<char> text) => text.Length;
            }

            public class C
            {
                public int M(string text) => Parser.Parse({|PSH1212:text.Substring(1)|});
            }
            """);

    /// <summary>Verifies the rule is silent when the AsSpan extension is not in scope at the call.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AsSpanOutOfScopeIsCleanAsync() =>
        VerifyAsync(
            """
            public static class Parser
            {
                public static int Parse(string text) => text.Length;

                public static int Parse(System.ReadOnlySpan<char> text) => text.Length;
            }

            public class C
            {
                public int M(string text) => Parser.Parse(text.Substring(1));
            }
            """);

    /// <summary>Verifies a <c>using static</c> import of <c>MemoryExtensions</c> puts AsSpan in scope.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UsingStaticMemoryExtensionsIsReportedAsync() =>
        VerifyAsync(
            """
            using static System.MemoryExtensions;

            public static class Parser
            {
                public static int Parse(string text) => text.Length;

                public static int Parse(System.ReadOnlySpan<char> text) => text.Length;
            }

            public class C
            {
                public int M(string text) => Parser.Parse({|PSH1212:text.Substring(1)|});
            }
            """);

    /// <summary>Verifies code inside the <c>System</c> namespace sees AsSpan without a using.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CodeInsideSystemNamespaceIsReportedAsync() =>
        VerifyAsync(
            """
            namespace System.Parsing
            {
                public static class Parser
                {
                    public static int Parse(string text) => text.Length;

                    public static int Parse(ReadOnlySpan<char> text) => text.Length;
                }

                public class C
                {
                    public int M(string text) => Parser.Parse({|PSH1212:text.Substring(1)|});
                }
            }
            """);

    /// <summary>Verifies an alias, an unrelated using, a nested <c>System</c> namespace or a static import of another type leave AsSpan out of scope.</summary>
    /// <param name="imports">The using directives and namespace opening that wrap the code.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("using S = System;\nnamespace N {")]
    [Arguments("using System.Text;\nnamespace N {")]
    [Arguments("namespace Outer.System {")]
    [Arguments("using static System.Math;\nnamespace N {")]
    public Task OtherImportsAreCleanAsync(string imports) =>
        VerifyAsync(
            imports + """

                public static class Parser
                {
                    public static int Parse(string text) => text.Length;

                    public static int Parse(global::System.ReadOnlySpan<char> text) => text.Length;
                }

                public class C
                {
                    public int M(string text) => Parser.Parse(text.Substring(1));
                }
            }
            """);

    /// <summary>Verifies consumers and receivers that cannot take a span are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnsuitableConsumersAreCleanAsync() =>
        VerifyAsync(
            """
            using System;

            public static class Extensions
            {
                public static int Measure(this string self, string text) => text.Length;

                public static int Measure(this string self, ReadOnlySpan<char> text) => text.Length;
            }

            public class Custom
            {
                public string Substring(int start) => string.Empty;
            }

            public static class Parser
            {
                public static int Parse(string text) => text.Length;

                public static int Parse(ReadOnlySpan<char> text) => text.Length;

                public static int Join(params string[] items) => items.Length;

                public static int Use(object value) => 0;

                public static int Use(ReadOnlySpan<char> value) => 0;

                public static int Pair(string text, int count) => count;

                public static int Pair(ReadOnlySpan<char> text, long count) => 0;
            }

            public class C
            {
                public int Extension(string text) => text.Measure(text.Substring(1));

                public int NotAString(Custom custom) => Parser.Parse(custom.Substring(1));

                public int Params(string text) => Parser.Join("a", text.Substring(1));

                public int NotStringParameter(string text) => Parser.Use(text.Substring(1));

                public int DifferentOtherParameter(string text) => Parser.Pair(text.Substring(1), 1);
            }
            """);

    /// <summary>Verifies a compilation without <c>MemoryExtensions</c> is not told to use <c>AsSpan</c>.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CompilationWithoutMemoryExtensionsIsCleanAsync()
    {
        const string Source = "class C { void M(string s) { N(s.Substring(1)); } void N(string value) { } }";
        var diagnostics = await ReferencelessCompilationAnalysis.GetAnalyzerDiagnosticsAsync(new Psh1212AsSpanOverSubstringAnalyzer(), Source);
        await Assert.That(diagnostics).IsEmpty();
    }

    /// <summary>Verifies a slice of a receiver with no type, such as a namespace typed mid-edit, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UntypedReceiverIsCleanAsync()
    {
        const string Source = """
            public class C
            {
                public void M() => N(System.Substring(1));

                public void N(string value)
                {
                }
            }
            """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs an analyzer verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
