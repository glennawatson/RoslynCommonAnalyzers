// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1311RemovePassThroughStateMachineAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the return-type and body shapes <see cref="Psh1311RemovePassThroughStateMachineAnalyzer"/> handles.</summary>
public class Psh1311RemovePassThroughStateMachineAnalyzerCoverageTests
{
    /// <summary>Verifies value-task methods, flag-driven ConfigureAwait and branching bodies are not pass-through shapes.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonPassThroughShapesAreCleanAsync() => RunAsync(
            """
            using System.Threading.Tasks;

            public class C
            {
                private static Task Work() => Task.CompletedTask;

                private static ValueTask Pooled() => default;

                public async ValueTask FromValueTaskStatement()
                {
                    await Pooled();
                }

                public async ValueTask FromValueTaskArrow() => await Pooled();

                public async Task ConfigureWithFlag(bool flag) => await Work().ConfigureAwait(flag);

                public async Task IfBody(bool flag)
                {
                    if (flag)
                    {
                        await Work();
                    }
                }

                public async Task TwoStatements()
                {
                    await Work();
                    await Work();
                }

                public async Task<int> ReturnsValue()
                {
                    await Task.Yield();
                    return 1;
                }

                public async Task<int> ReturnsPlainValue()
                {
                    return 1;
                }

                public async Task CallsWithoutAwait()
                {
                    Work();
                }

                public async Task ArrowWithoutAwait() => Work();
            }
            """);

    /// <summary>Verifies an incomplete bodyless async method declaration is ignored without crashing.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task BodylessAsyncDeclarationIsCleanAsync()
    {
        const string Source = """
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public async Task MissingBody();
                              }
                              """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a compilation without the task types is left alone.</summary>
    /// <param name="frameworkTypes">The framework stand-ins the compilation declares.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("")]
    [Arguments("namespace System.Threading.Tasks { public class Task { } }")]
    public async Task CompilationWithoutTaskTypesIsCleanAsync(string frameworkTypes)
    {
        var source = $$"""
                       {{frameworkTypes}}
                       class C
                       {
                           async System.Threading.Tasks.Task<int> Generic(System.Threading.Tasks.Task<int> task) => await task;
                       }
                       """;
        var diagnostics = await ReferencelessCompilationAnalysis.GetAnalyzerDiagnosticsAsync(new Psh1311RemovePassThroughStateMachineAnalyzer(), source);
        await Assert.That(diagnostics).IsEmpty();
    }

    /// <summary>Verifies an async method declared to return a type parameter, while the code is being written, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TypeParameterReturnIsCleanAsync()
    {
        const string Source = """
                              using System.Threading.Tasks;

                              public class C
                              {
                                  public async T Forward<T>(Task<T> task) => await task;
                              }
                              """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies an async local function that only forwards a task is reported on its async keyword.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PassThroughLocalFunctionIsReportedAsync() => RunAsync(
            """
            using System.Threading.Tasks;

            public class C
            {
                private static Task<int> Compute() => Task.FromResult(1);

                public Task<int> Outer()
                {
                    return Inner();

                    {|PSH1311:async|} Task<int> Inner() => await Compute();
                }
            }
            """);

    /// <summary>Runs the analyzer against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
