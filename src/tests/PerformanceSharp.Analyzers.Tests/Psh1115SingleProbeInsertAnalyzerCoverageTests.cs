// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1115SingleProbeInsertAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the guard shapes and receiver checks in <see cref="Psh1115SingleProbeInsertAnalyzer"/>.</summary>
public class Psh1115SingleProbeInsertAnalyzerCoverageTests
{
    /// <summary>Verifies guards with an else branch, no negation or a non-lookup condition are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonMatchingGuardConditionsAreCleanAsync() => RunAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public void WithElse(Dictionary<int, int> map, int key)
                {
                    if (!map.ContainsKey(key))
                    {
                        map[key] = 1;
                    }
                    else
                    {
                        map[key] = 2;
                    }
                }

                public void NotNegated(Dictionary<int, int> map, int key)
                {
                    if (map.ContainsKey(key))
                    {
                        map[key] = 1;
                    }
                }

                public void NegatedNonInvocation(Dictionary<int, int> map, int key, bool flag)
                {
                    if (!flag)
                    {
                        map[key] = 1;
                    }
                }

                public void OtherGuardName(Dictionary<int, int> map, int key)
                {
                    if (!map.Remove(key))
                    {
                        map[key] = 1;
                    }
                }
            }
            """);

    /// <summary>Verifies guards whose stored key or body differs from the probed key are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonMatchingGuardBodiesAreCleanAsync() => RunAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                private static bool ContainsKey(int key) => false;

                public void UnqualifiedGuard(Dictionary<int, int> map, int key)
                {
                    if (!ContainsKey(key))
                    {
                        map[key] = 1;
                    }
                }

                public void DifferentKeyStored(Dictionary<int, int> map, int key, int other)
                {
                    if (!map.ContainsKey(key))
                    {
                        map[other] = 1;
                    }
                }

                public void CompoundStore(Dictionary<int, int> map, int key)
                {
                    if (!map.ContainsKey(key))
                    {
                        map[key] += 1;
                    }
                }

                public void SeveralStatements(Dictionary<int, int> map, int key)
                {
                    if (!map.ContainsKey(key))
                    {
                        map[key] = 1;
                        System.Console.WriteLine(key);
                    }
                }
            }
            """);

    /// <summary>Verifies guards on a receiver that is not a dictionary are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonDictionaryReceiverGuardsAreCleanAsync() => RunAsync(
            """
            public class Registry
            {
                public int this[int key]
                {
                    get => 0;
                    set
                    {
                    }
                }

                public bool ContainsKey(int key) => false;

                public bool ContainsKey(int key, int other) => false;

                public bool TryGetValue(int key, out int value)
                {
                    value = 0;
                    return false;
                }

                public void Add(int key, int value)
                {
                }
            }

            public class C
            {
                public void TwoArgumentGuard(Registry registry, int key)
                {
                    if (!registry.ContainsKey(key, key))
                    {
                        registry[key] = 1;
                    }
                }

                public void NoTryAddOnReceiver(Registry registry, int key)
                {
                    if (!registry.ContainsKey(key))
                    {
                        registry[key] = 1;
                    }
                }
            }
            """);

    /// <summary>Verifies value-slot guards on a receiver that is not a dictionary, or that exit early, are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonMatchingValueSlotReceiversAreCleanAsync() => RunAsync(
            """
            using System.Collections.Generic;

            public class Registry
            {
                public int this[int key]
                {
                    get => 0;
                    set
                    {
                    }
                }

                public bool TryGetValue(int key, out int value)
                {
                    value = 0;
                    return false;
                }
            }

            public class C
            {
                public void NotADictionary(Registry registry, int key)
                {
                    if (!registry.TryGetValue(key, out var value))
                    {
                        registry[key] = 1;
                    }
                }

                public void EndsWithReturn(Dictionary<int, int> map, int key)
                {
                    if (!map.TryGetValue(key, out var value))
                    {
                        return;
                    }
                }

                public void EndsWithThrow(Dictionary<int, int> map, int key)
                {
                    if (!map.TryGetValue(key, out var value))
                        throw new System.InvalidOperationException();
                }
            }
            """);

    /// <summary>Verifies value-slot guards that add or store a different key or receiver are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonMatchingValueSlotStoresAreCleanAsync() => RunAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public void AddWithDifferentKey(Dictionary<int, int> map, int key, int other)
                {
                    if (!map.TryGetValue(key, out var value))
                    {
                        map.Add(other, 1);
                    }
                }

                public void AddOnDifferentReceiver(Dictionary<int, int> map, Dictionary<int, int> other, int key)
                {
                    if (!map.TryGetValue(key, out var value))
                    {
                        other.Add(key, 1);
                    }
                }

                public void CallThatIsNotAdd(Dictionary<int, int> map, int key)
                {
                    if (!map.TryGetValue(key, out var value))
                    {
                        map.Remove(key);
                    }
                }

                public void IndexerOnDifferentReceiver(Dictionary<int, int> map, Dictionary<int, int> other, int key)
                {
                    if (!map.TryGetValue(key, out var value))
                    {
                        other[key] = 1;
                    }
                }
            }
            """);

    /// <summary>Verifies a failed lookup followed by a two-argument add is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ValueSlotShapeEndingInAddIsReportedAsync() => RunAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public void M(Dictionary<int, int> map, int key)
                {
                    {|PSH1115:if (!map.TryGetValue(key, out var value))
                    {
                        map.Add(key, 1);
                    }|}
                }
            }
            """);

    /// <summary>Runs the analyzer against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };

        await test.RunAsync(CancellationToken.None);
    }
}
