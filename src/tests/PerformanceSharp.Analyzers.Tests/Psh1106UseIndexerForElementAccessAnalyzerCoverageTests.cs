// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1106UseIndexerForElementAccessAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the binding and count checks in <see cref="Psh1106UseIndexerForElementAccessAnalyzer"/>.</summary>
public class Psh1106UseIndexerForElementAccessAnalyzerCoverageTests
{
    /// <summary>Verifies a user extension that wins over the LINQ operator is not rewritten to an indexer.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UserFirstExtensionWinningOverLinqIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;
            using System.Linq;

            public static class MyExtensions
            {
                public static T First<T>(this List<T> list) => list[0];
            }

            public class C
            {
                public int M(List<int> values) => values.First();
            }
            """);

    /// <summary>Verifies a list-like receiver with no public count property is not told to index from the end.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LastOnListWithoutPublicCountIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections;
            using System.Collections.Generic;
            using System.Linq;

            public class Sequence : IReadOnlyList<int>
            {
                int IReadOnlyList<int>.this[int index] => 0;

                int IReadOnlyCollection<int>.Count => 0;

                public IEnumerator<int> GetEnumerator()
                {
                    yield break;
                }

                IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
            }

            public class C
            {
                public int M(Sequence values) => values.Last();
            }
            """);
}
