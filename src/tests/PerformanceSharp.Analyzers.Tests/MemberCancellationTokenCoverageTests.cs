// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<PerformanceSharp.Analyzers.Psh1319PassMemberCancellationTokenAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for how <see cref="MemberCancellationToken"/> picks a single token source.</summary>
public class MemberCancellationTokenCoverageTests
{
    /// <summary>The analyzer configuration at the root of the test sources.</summary>
    private const string ConfigPath = "/.editorconfig";

    /// <summary>The configuration consumers use to enable the rule.</summary>
    private const string OptIn = """
        [*.cs]
        dotnet_diagnostic.PSH1319.severity = warning
        """;

    /// <summary>The holder types the members refer to.</summary>
    private const string Holders = """

        public enum Mode { A }

        public struct Holder
        {
            public CancellationToken Token { get; }

            public static CancellationToken Shared => default;

            public CancellationToken this[int index] => default;

            public int Count => 0;
        }

        public struct Other
        {
            public CancellationToken Token { get; }
        }

        public struct Hidden
        {
            public CancellationToken Token { private get; set; }
        }

        public interface IHolder
        {
            CancellationToken Token { get; }
        }
        """;

    /// <summary>Verifies no token is suggested when the type does not offer exactly one source.</summary>
    /// <param name="members">The members declared on the worker type.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("private CancellationToken First => default; private CancellationToken Second => default;")]
    [Arguments("private CancellationToken First => default; private Holder _holder;")]
    [Arguments("private Holder _holder; private CancellationToken First => default;")]
    [Arguments("private Holder _holder; private Other _other;")]
    [Arguments("private Hidden _hidden;")]
    [Arguments("private CancellationToken? _nullable; private string _text = \"\"; private Mode _mode; private int _count;")]
    [Arguments("private static CancellationToken Shared => default;")]
    [Arguments("private CancellationToken this[int index] => default;")]
    [Arguments("private int _count;")]
    public Task NoSingleSourceIsCleanAsync(string members) => VerifyAsync(members, "Task.Delay(50)");

    /// <summary>Verifies a single source is reported, including one reached through a holder and one with a keyword name.</summary>
    /// <param name="members">The members declared on the worker type.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments("private CancellationToken @event => default;")]
    [Arguments("private Holder _holder; private int _count;")]
    [Arguments("private IHolder _holder;")]
    public Task SingleSourceIsReportedAsync(string members) => VerifyAsync(members, "{|PSH1319:Task.Delay(50)|}");

    /// <summary>Verifies a type with no token source at all is not analyzed.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StaticClassIsNotAnalyzedAsync() =>
        VerifyRawAsync(
            """
            using System.Threading;
            using System.Threading.Tasks;

            static class Worker
            {
                public static Task Run() => Task.Delay(50);
            }
            """);

    /// <summary>Verifies a call in a nested type is not given the outer type's token.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NestedTypeCallIsCleanAsync() =>
        VerifyRawAsync(
            """
            using System.Threading;
            using System.Threading.Tasks;

            class Worker
            {
                private CancellationToken Token => default;

                private class Inner
                {
                    public Task Run() => Task.Delay(50);
                }
            }
            """);

    /// <summary>Verifies a compilation without the cancellation token type is not analyzed.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task MissingTokenTypeIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.NetStandard20,
            TestCode = """
                namespace System.Threading
                {
                    public struct Token
                    {
                    }
                }

                class Worker
                {
                    private System.Threading.Token _token;

                    public void Run()
                    {
                    }
                }
                """,
        };
        test.TestState.AnalyzerConfigFiles.Add((ConfigPath, OptIn));

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Runs a verification for a worker type with the given members and call.</summary>
    /// <param name="members">The members declared on the worker type.</param>
    /// <param name="call">The call expression, with any diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task VerifyAsync(string members, string call) =>
        VerifyRawAsync(
            $$"""
            using System.Threading;
            using System.Threading.Tasks;

            class Worker
            {
                {{members}}

                public Task Run() => {{call}};
            }
            """ + Holders);

    /// <summary>Runs a verification of a complete source with the rule enabled.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyRawAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        test.TestState.AnalyzerConfigFiles.Add((ConfigPath, OptIn));

        await test.RunAsync(CancellationToken.None);
    }
}
