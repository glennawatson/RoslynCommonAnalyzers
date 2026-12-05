// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using AnalyzePbkdf2 = SecuritySharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    SecuritySharp.Analyzers.Ses1003Pbkdf2IterationCountAnalyzer>;

namespace SecuritySharp.Analyzers.Tests;

/// <summary>Coverage tests for the argument position rules of <see cref="Ses1003Pbkdf2IterationCountAnalyzer"/>.</summary>
public class Ses1003Pbkdf2IterationCountAnalyzerCoverageTests
{
    /// <summary>Verifies calls whose iteration argument cannot be identified positionally are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnidentifiableIterationArgumentIsSilentAsync() =>
        VerifyAsync(
            """
            public static class Helper
            {
                public static int Pbkdf2(byte[] p, byte[] salt, int other = 0) => other;
            }

            public class C
            {
                public void M(byte[] p, byte[] salt)
                {
                    _ = Helper.Pbkdf2(p, salt);
                    _ = Helper.Pbkdf2(p: p, salt, 1);
                    _ = Helper.Pbkdf2(p, salt: salt, 1);
                    _ = Helper.Pbkdf2(p, salt, other: 1);
                }
            }
            """);

    /// <summary>Runs an analyzer-only verification.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new AnalyzePbkdf2.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
