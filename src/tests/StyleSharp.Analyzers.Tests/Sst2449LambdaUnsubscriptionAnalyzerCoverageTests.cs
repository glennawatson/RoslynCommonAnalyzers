// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyUnsubscription = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2449LambdaUnsubscriptionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2449 target-name handling.</summary>
public class Sst2449LambdaUnsubscriptionAnalyzerCoverageTests
{
    /// <summary>Checks a removal from an element access, which has no simple name, is not reported.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ElementAccessTargetIsCleanAsync() =>
        VerifyUnsubscription.VerifyAnalyzerAsync("""
            using System;

            class C
            {
                void M(Action[] handlers)
                {
                    handlers[0] -= () => { };
                }
            }
            """);
}
