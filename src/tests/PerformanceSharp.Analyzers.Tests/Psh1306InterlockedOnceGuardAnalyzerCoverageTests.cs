// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1306InterlockedOnceGuardAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the guard and assignment shapes in <see cref="Psh1306InterlockedOnceGuardAnalyzer"/>.</summary>
public class Psh1306InterlockedOnceGuardAnalyzerCoverageTests
{
    /// <summary>Verifies guards and later writes that do not form a latch are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonLatchShapesAreCleanAsync() => RunAsync(
            """
            public class C
            {
                private bool _done;

                public void WritesFalse()
                {
                    if (_done)
                    {
                        return;
                    }

                    _done = false;
                }

                public void CompoundWrite()
                {
                    if (_done)
                    {
                        return;
                    }

                    _done |= true;
                }

                public void NegatedGuard()
                {
                    if (!_done)
                    {
                        return;
                    }

                    _done = true;
                }

                public void OtherInstance(C other)
                {
                    if (other._done)
                    {
                        return;
                    }

                    other._done = true;
                }
            }
            """,
            OutputKind.DynamicallyLinkedLibrary);

    /// <summary>Verifies a guarded field that is only read afterwards is not a latch.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ReadOnTheRightIsCleanAsync() => RunAsync(
            """
            public class C
            {
                private bool _done;

                public bool ReadOnTheRight(bool value)
                {
                    if (_done)
                    {
                        return false;
                    }

                    value = _done;
                    return value;
                }
            }
            """,
            OutputKind.DynamicallyLinkedLibrary);

    /// <summary>Verifies a this-qualified guard and write are still recognized as a latch.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ThisQualifiedLatchIsReportedAsync() => RunAsync(
            """
            public class C
            {
                private bool _done;

                public void Run()
                {
                    if ({|PSH1306:this._done|})
                    {
                        return;
                    }

                    this._done = true;
                }
            }
            """,
            OutputKind.DynamicallyLinkedLibrary);

    /// <summary>Verifies a guard in top-level statements has no function body to analyze and is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GuardInTopLevelStatementsIsCleanAsync() => RunAsync(
            """
            var done = false;
            if (done)
            {
                return;
            }

            done = true;
            System.Console.WriteLine(done);
            """,
            OutputKind.ConsoleApplication);

    /// <summary>Runs the analyzer against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <param name="outputKind">The kind of assembly to compile.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, OutputKind outputKind)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        test.TestState.OutputKind = outputKind;

        await test.RunAsync(CancellationToken.None);
    }
}
