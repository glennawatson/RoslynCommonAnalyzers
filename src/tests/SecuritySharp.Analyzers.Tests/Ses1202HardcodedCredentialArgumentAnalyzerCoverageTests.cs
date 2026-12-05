// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeCredential = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1202HardcodedCredentialArgumentAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the call binding checks of <see cref="Ses1202HardcodedCredentialArgumentAnalyzer"/>.</summary>
public class Ses1202HardcodedCredentialArgumentAnalyzerCoverageTests
{
    /// <summary>Verifies a call that does not bind is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnresolvedCallIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public void M()
                {
                    {|CS0103:Unknown|}("realvalue123");
                }
            }
            """);

    /// <summary>Verifies an object creation of a missing type is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnresolvedCreationIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public void M()
                {
                    _ = new {|CS0246:Missing|}("realvalue123");
                }
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeCredential.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
