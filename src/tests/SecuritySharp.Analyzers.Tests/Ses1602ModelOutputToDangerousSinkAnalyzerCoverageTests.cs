// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using RoslynCommon.Analyzers.Tests;
using AnalyzeModelSink = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1602ModelOutputToDangerousSinkAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the early exits and local tracking of <see cref="Ses1602ModelOutputToDangerousSinkAnalyzer"/>.</summary>
public class Ses1602ModelOutputToDangerousSinkAnalyzerCoverageTests
{
    /// <summary>The AI response stub the rule gates on.</summary>
    private const string Stubs = """

                                 namespace Microsoft.Extensions.AI
                                 {
                                     public class ChatResponse
                                     {
                                         public string Text => string.Empty;
                                     }
                                 }
                                 """;

    /// <summary>Verifies a file call with only literal arguments is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LiteralOnlyFileCallIsSilentAsync() =>
        VerifyBodyAsync("""File.ReadAllText("a.txt");""");

    /// <summary>Verifies a sink-named call that does not bind to any method is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnbindableSinkCallIsSilentAsync() =>
        VerifyBodyAsync("Process.{|CS1501:Start|}(plain, plain, plain, plain, plain, plain);");

    /// <summary>Verifies a local declared without an initializer is not treated as model output.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LocalWithoutInitializerIsSilentAsync() =>
        VerifyBodyAsync(
            """
            string command;
            command = resp.Text;
            Process.Start(command);
            """);

    /// <summary>Verifies a local initialized from a non-model value is not treated as model output.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LocalInitializedFromPlainValueIsSilentAsync() =>
        VerifyBodyAsync(
            """
            var command = plain;
            Process.Start(command);
            """);

    /// <summary>Verifies a local passed through a non-sink argument position is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ModelLocalInNonSinkPositionIsSilentAsync() =>
        VerifyBodyAsync(
            """
            var content = resp.Text;
            File.WriteAllText("out.txt", content);
            """);

    /// <summary>Verifies a model local used at the top level, where no block holds the statements, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TopLevelStatementsAreSilentAsync()
    {
        var test = new AnalyzeModelSink.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System.Diagnostics;
                       using Microsoft.Extensions.AI;

                       var resp = new ChatResponse();
                       var command = resp.Text;
                       Process.Start(command);
                       """ + Stubs,
        };
        test.TestState.OutputKind = OutputKind.ConsoleApplication;

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a <c>Text</c> member that is a field, not the response property, is not treated as model output.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TextFieldIsSilentAsync()
    {
        var test = new AnalyzeModelSink.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System.Diagnostics;

                       public class Holder
                       {
                           public string Text = string.Empty;
                       }

                       public class C
                       {
                           public void M(Holder holder) => Process.Start(holder.Text);
                       }
                       """ + Stubs,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Wraps a method body with the stubs and runs analyzer-only verification.</summary>
    /// <param name="body">The method-body statements, with any diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyBodyAsync(string body)
    {
        var source = $$"""
            using System.Diagnostics;
            using System.IO;
            using Microsoft.Extensions.AI;

            public class C
            {
                public void M(ChatResponse resp, string plain)
                {
                    {{body}}
                }
            }
            """ + Stubs;

        var test = new AnalyzeModelSink.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
