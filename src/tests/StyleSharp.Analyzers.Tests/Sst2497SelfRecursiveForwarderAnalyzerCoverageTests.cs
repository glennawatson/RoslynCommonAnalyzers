// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyForwarder = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2497SelfRecursiveForwarderAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2497 argument count check.</summary>
public class Sst2497SelfRecursiveForwarderAnalyzerCoverageTests
{
    /// <summary>Checks a call to an overload with more arguments is not a self-forwarder.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task OverloadWithExtraArgumentIsCleanAsync() =>
        VerifyForwarder.VerifyAnalyzerAsync("""
            class C
            {
                int Add(int a) => Add(a, 1);

                int Add(int a, int b) => a + b;

                void Forward<T>(int a) => Forward(a);

                void Forward(int a)
                {
                }
            }
            """);
}
