// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1316ConsumeValueTaskOnceAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the copy detection in <see cref="Psh1316ConsumeValueTaskOnceAnalyzer"/>.</summary>
public class Psh1316ConsumeValueTaskOnceAnalyzerCoverageTests
{
    /// <summary>Verifies a declaration without an initializer is not a copy of another value task.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task DeclarationWithoutInitializerIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Threading.Tasks;

            public class C
            {
                public async Task M()
                {
                    ValueTask pending;
                    pending = default;
                    await pending;
                }
            }
            """);
}
