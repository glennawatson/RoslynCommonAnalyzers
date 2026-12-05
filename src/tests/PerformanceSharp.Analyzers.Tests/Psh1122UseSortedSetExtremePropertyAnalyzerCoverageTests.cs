// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1122UseSortedSetExtremePropertyAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the receiver type checks in <see cref="Psh1122UseSortedSetExtremePropertyAnalyzer"/>.</summary>
public class Psh1122UseSortedSetExtremePropertyAnalyzerCoverageTests
{
    /// <summary>Source holding types that only resemble the framework sorted sets.</summary>
    private const string LookalikeSortedSetSource = """
                       using System.Collections.Generic;
                       using System.Linq;

                       namespace Other
                       {
                           public class SortedSet<T> : List<T>
                           {
                           }
                       }

                       namespace Foo.Collections.Generic
                       {
                           public class SortedSet<T> : List<T>
                           {
                           }
                       }

                       namespace Outer.System.Collections.Generic
                       {
                           public class SortedSet<T> : List<T>
                           {
                           }
                       }

                       namespace System.Collections.Generic
                       {
                           public class ImmutableSortedSet<T> : List<T>
                           {
                           }

                           public class SortedSet<TKey, TValue> : List<TKey>
                           {
                           }
                       }

                       public class C
                       {
                           public int Plain(List<int> values) => values.Min();

                           public int Array(int[] values) => values.Max();

                           public int First(Other.SortedSet<int> values) => values.Min();

                           public int Second(Foo.Collections.Generic.SortedSet<int> values) => values.Max();

                           public int Third(Outer.System.Collections.Generic.SortedSet<int> values) => values.Min();

                           public int Fourth(System.Collections.Generic.ImmutableSortedSet<int> values) => values.Max();

                           public int Fifth(System.Collections.Generic.SortedSet<int, int> values) => values.Min();
                       }
                       """;

    /// <summary>Verifies types that only resemble the framework sorted sets are not told to use <c>Min</c> or <c>Max</c> properties.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LookalikeSortedSetTypesAreCleanAsync()
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = LookalikeSortedSetSource, };

        await test.RunAsync(CancellationToken.None);
    }
}
