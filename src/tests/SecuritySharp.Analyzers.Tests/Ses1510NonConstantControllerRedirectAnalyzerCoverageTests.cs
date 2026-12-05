// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzeRedirect = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1510NonConstantControllerRedirectAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the call shape filter of <see cref="Ses1510NonConstantControllerRedirectAnalyzer"/>.</summary>
public class Ses1510NonConstantControllerRedirectAnalyzerCoverageTests
{
    /// <summary>Verifies a call through a returned delegate, which has no member name, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CallThroughReturnedDelegateIsSilentAsync() =>
        VerifyAsync(
            """
            using System;

            public class C
            {
                private Func<string, int> Get() => null;

                public int M(string url) => Get()(url);
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzeRedirect.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
