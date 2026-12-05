// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyFix = StyleSharp.Analyzers.Tests.CSharpCodeFixVerifier<
    StyleSharp.Analyzers.NonShortCircuitOperatorAnalyzer,
    StyleSharp.Analyzers.Sst2415NonShortCircuitGuardCodeFixProvider>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the <c>|</c> reading of <see cref="Sst2415NonShortCircuitGuardCodeFixProvider"/>.</summary>
public class Sst2415NonShortCircuitGuardCodeFixProviderCoverageTests
{
    /// <summary>Verifies an eager <c>|</c> whose right operand does work becomes <c>||</c>.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FixShortCircuitsAnEagerOrAsync() =>
        VerifyFix.VerifyCodeFixAsync(
            """
            public sealed class C
            {
                public bool M(bool ready) => ready {|SST2415:||} Compute();

                private static bool Compute() => true;
            }
            """,
            """
            public sealed class C
            {
                public bool M(bool ready) => ready || Compute();

                private static bool Compute() => true;
            }
            """);
}
