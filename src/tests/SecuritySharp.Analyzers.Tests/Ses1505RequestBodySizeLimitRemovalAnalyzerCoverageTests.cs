// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeBodyLimit = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1505RequestBodySizeLimitRemovalAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the assignment target filter of <see cref="Ses1505RequestBodySizeLimitRemovalAnalyzer"/>.</summary>
public class Ses1505RequestBodySizeLimitRemovalAnalyzerCoverageTests
{
    /// <summary>Verifies an element assignment of null is not mistaken for the body size limit.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ElementAssignmentIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public void M(string[] items) => items[0] = null;
            }
            """);

    /// <summary>Verifies a null assigned to another member, through a receiver or by bare name, is ignored.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OtherMemberAssignmentIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public string Other;

                public void M(C c)
                {
                    c.Other = null;
                    Other = null;
                }
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeBodyLimit.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
