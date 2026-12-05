// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1118TakeExtremeWithoutSortingAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the replacement choice and chain shape checks in <see cref="Psh1118TakeExtremeWithoutSortingAnalyzer"/>.</summary>
public class Psh1118TakeExtremeWithoutSortingAnalyzerCoverageTests
{
    /// <summary>Verifies every sort direction and terminal pairing is reported with its replacement.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task EveryDirectionAndTerminalPairingIsReportedAsync() => RunAsync(
            """
            using System.Collections.Generic;
            using System.Linq;

            public readonly record struct Item(int Key);

            public class C
            {
                public int AscendingFirst(List<int> values) => values.OrderBy(x => x).{|PSH1118:First|}();

                public int DescendingFirst(List<int> values) => values.OrderByDescending(x => x).{|PSH1118:First|}();

                public int AscendingLast(List<int> values) => values.OrderBy(x => x).{|PSH1118:Last|}();

                public int DescendingLast(List<int> values) => values.OrderByDescending(x => x).{|PSH1118:Last|}();

                public int ParenthesizedSelector(List<int> values) => values.OrderBy((x) => x).{|PSH1118:First|}();

                public Item KeyedAscendingFirst(List<Item> items) => items.OrderBy(i => i.Key).{|PSH1118:First|}();

                public Item KeyedDescendingFirst(List<Item> items) => items.OrderByDescending(i => i.Key).{|PSH1118:First|}();

                public Item KeyedAscendingLast(List<Item> items) => items.OrderBy(i => i.Key).{|PSH1118:Last|}();

                public Item KeyedDescendingLast(List<Item> items) => items.OrderByDescending(i => i.Key).{|PSH1118:Last|}();

                public string DefaultOfReference(List<string> names) => names.OrderBy(n => n).{|PSH1118:FirstOrDefault|}();

                public string LastDefaultOfReference(List<string> names) => names.OrderByDescending(n => n).{|PSH1118:LastOrDefault|}();
            }
            """);

    /// <summary>Verifies chains whose empty-sequence behavior or shape would change are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ChainsThatWouldChangeBehaviorAreCleanAsync() => RunAsync(
            """
            using System.Collections.Generic;
            using System.Linq;

            public class Wrapper : List<int>
            {
            }

            public static class MyExtensions
            {
                public static IEnumerable<int> OrderBy(this Wrapper source, System.Func<int, int> selector) => source;
            }

            public class C
            {
                private static int Key(int value) => value;

                public string ReferenceFirstThrowsOnEmpty(List<string> names) => names.OrderBy(n => n).First();

                public int ValueFirstOrDefaultReturnsZero(List<int> values) => values.OrderBy(x => x).FirstOrDefault();

                public int TerminalWithPredicate(List<int> values) => values.OrderBy(x => x).First(x => x > 1);

                public int ThenByInTheMiddle(List<int> values) => values.OrderBy(x => x).ThenBy(x => x).First();

                public int MethodGroupSelector(List<int> values) => values.OrderBy(Key).First();

                public int UserOrderBy(Wrapper values) => values.OrderBy(x => x).Last();
            }
            """);

    /// <summary>Runs the analyzer against the .NET 9 reference assemblies, where <c>MinBy</c> and <c>MaxBy</c> exist.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
