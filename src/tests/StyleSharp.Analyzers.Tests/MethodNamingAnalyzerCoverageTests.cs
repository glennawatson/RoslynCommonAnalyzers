// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using VerifyMethodNaming = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.MethodNamingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for explicit implementations and base lists in <see cref="MethodNamingAnalyzer"/>.</summary>
public class MethodNamingAnalyzerCoverageTests
{
    /// <summary>Verifies an explicit interface implementation with a renamed parameter is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExplicitImplementationParameterMismatchIsReportedAsync() => VerifyMethodNaming.VerifyAnalyzerAsync(
            """
            public interface IRunner
            {
                void Run(int value);
            }

            public class Runner : IRunner
            {
                void IRunner.Run(int {|SST1318:other|})
                {
                }
            }
            """);

    /// <summary>Verifies a method in a type with a base list that overrides and implements nothing is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MethodWithoutBaseMemberIsCleanAsync() => VerifyMethodNaming.VerifyAnalyzerAsync(
            """
            public interface IMarker
            {
            }

            public class Worker : IMarker
            {
                public void Run(int count)
                {
                }
            }
            """);

    /// <summary>Verifies a task-returning method written with a qualified type name is reported for its missing suffix.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task QualifiedTaskReturnTypeIsReportedAsync() => VerifyMethodNaming.VerifyAnalyzerAsync(
            """
            public class Worker
            {
                public System.Threading.Tasks.Task {|SST1317:Run|}() => System.Threading.Tasks.Task.CompletedTask;
            }
            """);

    /// <summary>Verifies a misplaced top-level method declaration without an enclosing type is ignored.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TopLevelMethodWithoutContainingTypeIsCleanAsync() =>
        new VerifyMethodNaming.Test { CompilerDiagnostics = CompilerDiagnostics.None, TestCode = "namespace Sample { public void Run(int count) { } }" }
            .RunAsync(CancellationToken.None);
}
