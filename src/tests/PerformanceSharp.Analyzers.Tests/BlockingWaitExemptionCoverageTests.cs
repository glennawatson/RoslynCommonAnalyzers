// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1315NoBlockingWaitAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the members <see cref="BlockingWaitExemption"/> exempts and the near misses it does not.</summary>
public class BlockingWaitExemptionCoverageTests
{
    /// <summary>Verifies an awaiter's own <c>GetResult</c>, an override and interface implementations are exempt.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExemptMembersAreCleanAsync() =>
        VerifyAsync(
            OutputKind.DynamicallyLinkedLibrary,
            """
            using System;
            using System.Runtime.CompilerServices;
            using System.Threading.Tasks;

            public class Awaiter : INotifyCompletion
            {
                public bool IsCompleted => true;

                public void OnCompleted(Action continuation)
                {
                }

                public void GetResult()
                {
                    Task.Delay(1).Wait();
                }
            }

            public class Base
            {
                public virtual void Run()
                {
                }
            }

            public class Derived : Base
            {
                public override void Run()
                {
                    Task.Delay(1).Wait();
                }
            }

            public interface IRunner
            {
                void Start();

                void Stop();
            }

            public class Runner : IRunner
            {
                public void Start()
                {
                    Task.Delay(1).Wait();
                }

                void IRunner.Stop()
                {
                    Task.Delay(1).Wait();
                }
            }
            """);

    /// <summary>Verifies a blocking call in a base constructor argument of a primary constructor is exempt.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PrimaryConstructorBaseArgumentIsCleanAsync() =>
        VerifyAsync(
            OutputKind.DynamicallyLinkedLibrary,
            """
            using System.Threading.Tasks;

            public class WithPrimaryConstructor(int value) : Holder(Task.FromResult(value).Result)
            {
            }

            public class Holder(int value)
            {
                public int Value { get; } = value;
            }
            """);

    /// <summary>Verifies the entry point is exempt.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EntryPointIsCleanAsync() =>
        VerifyAsync(
            OutputKind.ConsoleApplication,
            """
            using System.Threading.Tasks;

            public static class Program
            {
                public static void Main()
                {
                    Task.Delay(1).Wait();
                }
            }
            """);

    /// <summary>Verifies types that only resemble an awaiter, and a plain synchronous member, are still reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NearMissAwaitersAreReportedAsync() =>
        VerifyAsync(
            OutputKind.DynamicallyLinkedLibrary,
            """
            using System;
            using System.Runtime.CompilerServices;
            using System.Threading.Tasks;

            public class NoCompletionProperty : INotifyCompletion
            {
                public void OnCompleted(Action continuation)
                {
                }

                public void GetResult()
                {
                    {|PSH1315:Task.Delay(1).Wait()|};
                }
            }

            public class FieldCompletion : INotifyCompletion
            {
                public bool IsCompleted;

                public void OnCompleted(Action continuation)
                {
                }

                public void GetResult()
                {
                    {|PSH1315:Task.Delay(1).Wait()|};
                }
            }

            public class NotAnAwaiter
            {
                public bool IsCompleted => true;

                public void GetResult()
                {
                    {|PSH1315:Task.Delay(1).Wait()|};
                }
            }

            public class Plain
            {
                public void Run()
                {
                    {|PSH1315:Task.Delay(1).Wait()|};
                }
            }
            """);

    /// <summary>Runs an analyzer verification against the .NET 9 reference assemblies.</summary>
    /// <param name="outputKind">The kind of assembly to compile.</param>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(OutputKind outputKind, string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        test.TestState.OutputKind = outputKind;

        await test.RunAsync(CancellationToken.None);
    }
}
