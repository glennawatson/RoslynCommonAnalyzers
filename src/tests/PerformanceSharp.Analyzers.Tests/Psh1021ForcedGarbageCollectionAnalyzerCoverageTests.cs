// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1021ForcedGarbageCollectionAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the scope and receiver checks in <see cref="Psh1021ForcedGarbageCollectionAnalyzer"/>.</summary>
public class Psh1021ForcedGarbageCollectionAnalyzerCoverageTests
{
    /// <summary>Verifies a forced collection inside a field initializer lambda has no method to exempt it and is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CollectInFieldInitializerLambdaIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System;

            public class C
            {
                private static readonly Action Collector = () => {|PSH1021:GC.Collect()|};
            }
            """);

    /// <summary>Verifies a same-named method on another receiver is not a forced collection.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task CollectOnAnotherReceiverIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public class Collector
            {
                public void Collect()
                {
                }
            }

            public class C
            {
                public void M(Collector collector) => collector.Collect();
            }
            """);
}
