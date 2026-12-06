// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using VerifyRedundantDispose = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2496RedundantDisposeAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2496 using-local detection.</summary>
public class Sst2496RedundantDisposeAnalyzerCoverageTests
{
    /// <summary>Checks locals declared by a for header or a plain declaration are not using-governed.</summary>
    /// <returns>The verification task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonUsingLocalsAreCleanAsync() =>
        VerifyRedundantDispose.VerifyAnalyzerAsync("""
            using System;

            class Resource : IDisposable
            {
                public void Dispose()
                {
                }
            }

            class C
            {
                void M()
                {
                    for (var loop = new Resource(); loop != null; loop = null)
                    {
                        loop.Dispose();
                    }

                    var plain = new Resource();
                    plain.Dispose();

                    if (plain is IDisposable patternLocal)
                    {
                        patternLocal.Dispose();
                    }
                }
            }
            """);
}
