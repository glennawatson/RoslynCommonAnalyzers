// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeClaims = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1709SerializeAllClaimsAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the assignment filter of <see cref="Ses1709SerializeAllClaimsAnalyzer"/>.</summary>
public class Ses1709SerializeAllClaimsAnalyzerCoverageTests
{
    /// <summary>Verifies an element assignment of true is not mistaken for the serialize-all-claims flag.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ElementAssignmentIsSilentAsync() =>
        VerifyAsync(
            """
            public class C
            {
                public void M(bool[] flags) => flags[0] = true;
            }
            """);

    /// <summary>Verifies a same-named flag is left alone when the framework options type is absent.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task AbsentFrameworkTypeIsSilentAsync() =>
        VerifyAsync(
            """
            public class Options
            {
                public bool SerializeAllClaims { get; set; }
            }

            public class C
            {
                public void M(Options options) => options.SerializeAllClaims = true;
            }
            """);

    /// <summary>Verifies assignments of true to other names, bare or through a member, are not mistaken for the flag.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OtherNamedTargetsAreSilentAsync() =>
        VerifyAsync(
            """
            public class Options
            {
                public bool Enabled { get; set; }
            }

            public class C
            {
                public bool Flag { get; set; }

                public void M(Options options)
                {
                    Flag = true;
                    options.Enabled = true;
                }
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeClaims.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
