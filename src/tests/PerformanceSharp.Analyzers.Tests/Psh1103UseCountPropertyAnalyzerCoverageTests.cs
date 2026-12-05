// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1103UseCountPropertyAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the binding gate in <see cref="Psh1103UseCountPropertyAnalyzer"/>.</summary>
public class Psh1103UseCountPropertyAnalyzerCoverageTests
{
    /// <summary>Verifies a user extension that wins over the LINQ operator is not rewritten to the property.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserCountExtensionWinningOverLinqIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;
            using System.Linq;

            public static class MyExtensions
            {
                public static int Count<T>(this List<T> list) => 0;
            }

            public class C
            {
                public int M(List<int> values) => values.Count();
            }
            """);
}
