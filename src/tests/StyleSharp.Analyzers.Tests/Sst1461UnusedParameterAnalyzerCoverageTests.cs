// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1461UnusedParameterAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the event-handler shape check of <see cref="Sst1461UnusedParameterAnalyzer"/> (SST1461).</summary>
public class Sst1461UnusedParameterAnalyzerCoverageTests
{
    /// <summary>Verifies two-parameter methods whose first parameter is not object are not treated as event handlers.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonObjectFirstParameterIsNotAnEventHandlerAsync() =>
        Verify.VerifyAnalyzerAsync("""
            using System;

            public class Widget
            {
                private void OnWidget(Widget {|SST1461:sender|}, EventArgs {|SST1461:e|})
                {
                    Console.WriteLine();
                }

                private void OnText(string {|SST1461:text|}, EventArgs {|SST1461:e|})
                {
                    Console.WriteLine();
                }
            }
            """);

    /// <summary>Verifies a nullable object first parameter still marks the conventional event-handler shape.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NullableObjectEventHandlerIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            #nullable enable
            using System;

            public class Widget
            {
                private void OnChanged(object? sender, EventArgs e)
                {
                    Console.WriteLine();
                }
            }
            """);

    /// <summary>Verifies an orphan method outside a type declaration still reports its unread parameter without crashing.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MethodOutsideTypeDeclarationReportsUnreadParameterAsync() =>
        new Verify.Test
        {
            CompilerDiagnostics = CompilerDiagnostics.None,
            TestCode = """
                namespace Sample
                {
                    private void Orphan(int {|SST1461:unused|})
                    {
                        System.Console.WriteLine();
                    }
                }
                """,
        }.RunAsync(CancellationToken.None);
}
