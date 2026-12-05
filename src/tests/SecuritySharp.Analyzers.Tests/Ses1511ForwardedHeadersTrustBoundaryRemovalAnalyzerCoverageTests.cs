// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeForwardedHeaders = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1511ForwardedHeadersTrustBoundaryRemovalAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the assignment target filter of <see cref="Ses1511ForwardedHeadersTrustBoundaryRemovalAnalyzer"/>.</summary>
public class Ses1511ForwardedHeadersTrustBoundaryRemovalAnalyzerCoverageTests
{
    /// <summary>Verifies an element assignment of null is not mistaken for the forward limit.</summary>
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

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeForwardedHeaders.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
