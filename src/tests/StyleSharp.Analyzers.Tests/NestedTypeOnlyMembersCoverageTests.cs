// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.Testing;
using VerifyNestedOnly = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    StyleSharp.Analyzers.Sst1498PrivateMemberUsedOnlyByNestedTypeAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the members only a nested type uses (SST1498), covering attributed members and unbound names.</summary>
public class NestedTypeOnlyMembersCoverageTests
{
    /// <summary>Verifies an attributed private member is never offered for a move.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AttributedMemberIsNeverACandidateAsync() =>
        VerifyNestedOnly.VerifyAnalyzerAsync(
            """
            internal class Outer
            {
                [System.Obsolete]
                private static int Double(int value) => value * 2;

                internal sealed class Inner
                {
                    public int Run(int value) => Double(value);
                }
            }
            """);

    /// <summary>Verifies a name that matches a candidate but binds to nothing is not counted as a use.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnboundNameMatchingACandidateIsIgnoredAsync()
    {
        var test = new VerifyNestedOnly.Test
        {
            TestCode = """
                internal class Outer
                {
                    private static int {|SST1498:Double|}(int value) => value * 2;

                    internal sealed class Inner
                    {
                        public int Run(int value) => Double(value) + Missing.Double;
                    }
                }
                """,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
