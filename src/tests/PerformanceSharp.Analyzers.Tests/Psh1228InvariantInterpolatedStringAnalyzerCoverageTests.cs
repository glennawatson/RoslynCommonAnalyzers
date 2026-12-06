// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1228InvariantInterpolatedStringAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the argument and framework checks of <see cref="Psh1228InvariantInterpolatedStringAnalyzer"/>.</summary>
public class Psh1228InvariantInterpolatedStringAnalyzerCoverageTests
{
    /// <summary>Verifies every built-in primitive type and enum is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task BuiltInArgumentTypesAreReportedAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net80,
            """
            using System;

            enum Color { Red }

            class C
            {
                string Write(sbyte a, byte b, short c, ushort d, int e, uint f, long g, ulong h, float i, double j, decimal k, bool l, char m, string n, Color o) =>
                    {|PSH1228:FormattableString.Invariant($"{a}{b}{c}{d}{e}{f}{g}{h}{i}{j}{k}{l}{m}{n}{o}")|};
            }
            """);

    /// <summary>Verifies a date argument with culture-specific formatting is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DateArgumentIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net80,
            """
            using System;

            class C
            {
                string Write(DateTime when) => FormattableString.Invariant($"{when}");
            }
            """);

    /// <summary>Verifies an interpolation with no holes is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task InterpolationWithoutHolesIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net80,
            """
            using System;

            class C
            {
                string Write() => FormattableString.Invariant($"plain");
            }
            """);

    /// <summary>Verifies an Invariant method on a user type is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserInvariantMethodIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.Net80,
            """
            using System;

            static class Formatting
            {
                public static string Invariant(string text) => text;
            }

            class C
            {
                string Write(int count) => Formatting.Invariant($"{count}");
            }
            """);

    /// <summary>Verifies the rule stays silent when a handler type exists but no provider-aware Create overload does.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task HandlerWithoutProviderCreateIsSilentAsync() =>
        VerifyAsync(
            AnalyzerFrameworks.NetStandard20,
            """
            using System;

            namespace System.Runtime.CompilerServices
            {
                public struct DefaultInterpolatedStringHandler
                {
                }
            }

            class C
            {
                string Write(int count) => FormattableString.Invariant($"Count: {count}");
            }
            """);

    /// <summary>Verifies a hole holding a value with no type, such as <see langword="null"/>, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UntypedArgumentIsSilentAsync()
    {
        const string Source = """
            using System;

            class C
            {
                string Write() => FormattableString.Invariant($"Value: {null}");
            }
            """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source, CompilerDiagnostics = CompilerDiagnostics.None };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies only a <c>string.Create</c> whose second parameter is the handler, by reference, makes the rule report.</summary>
    /// <param name="create">The <c>Create</c> overload the core library's string declares.</param>
    /// <param name="expected">The number of diagnostics expected.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("public static string Create(int a, int b) => null; public static string Create(int a, int b, int c) => null;", 0)]
    [Arguments("public static string Create(object provider, ref int handler) => null;", 0)]
    [Arguments("public static string Create(object provider, ref System.Runtime.CompilerServices.DefaultInterpolatedStringHandler handler) => null;", 1)]
    public async Task ReportsOnlyWithProviderAwareCreateAsync(string create, int expected)
    {
        var source = $$"""
            namespace System
            {
                public class Object { }
                public class ValueType { }
                public struct Void { }
                public struct Boolean { }
                public struct Int32 { }
                public sealed class String
                {
                    {{create}}
                }

                public abstract class FormattableString
                {
                    public static string Invariant(FormattableString formattable) => null;
                }
            }

            namespace System.Runtime.CompilerServices
            {
                public struct DefaultInterpolatedStringHandler { }

                public static class FormattableStringFactory
                {
                    public static System.FormattableString Create(string format, params object[] arguments) => null;
                }
            }

            class C
            {
                string Write(int count) => System.FormattableString.Invariant($"Count: {count}");
            }
            """;
        var diagnostics = await ReferencelessCompilationAnalysis.GetAnalyzerDiagnosticsAsync(new Psh1228InvariantInterpolatedStringAnalyzer(), source);
        await Assert.That(diagnostics.Length).IsEqualTo(expected);
    }

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="references">The reference assemblies.</param>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(ReferenceAssemblies references, string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = references, TestCode = source };
        await test.RunAsync(CancellationToken.None);
    }
}
