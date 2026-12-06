// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1105AvoidDoubleLookupAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the pairing, operand and binding checks in <see cref="Psh1105AvoidDoubleLookupAnalyzer"/>.</summary>
public class Psh1105AvoidDoubleLookupAnalyzerCoverageTests
{
    /// <summary>Verifies a guard call with a second argument is not a membership guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GuardWithTwoArgumentsIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;
            using System.Linq;

            public class C
            {
                public void M(HashSet<int> set)
                {
                    if (!set.Contains(1, null))
                    {
                        set.Add(1);
                    }
                }
            }
            """);

    /// <summary>Verifies a guard with another name is not a membership guard.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnrelatedGuardNameIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public void M(List<int> list)
                {
                    if (list.Exists(x => x == 1))
                    {
                        list.Remove(1);
                    }
                }
            }
            """);

    /// <summary>Verifies guards paired with the wrong mutating call are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MismatchedGuardAndMutationPairingsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public void KeyPresentThenAdd(Dictionary<int, int> map, int key)
                {
                    if (map.ContainsKey(key))
                    {
                        map.Add(key, 1);
                    }
                }

                public void KeyMissingThenRemove(Dictionary<int, int> map, int key)
                {
                    if (!map.ContainsKey(key))
                    {
                        map.Remove(key);
                    }
                }

                public void ItemMissingThenRemove(HashSet<int> set)
                {
                    if (!set.Contains(1))
                    {
                        set.Remove(1);
                    }
                }

                public void ItemPresentThenAdd(HashSet<int> set)
                {
                    if (set.Contains(1))
                    {
                        set.Add(1);
                    }
                }
            }
            """);

    /// <summary>Verifies named arguments, complex keys and complex receivers stop the guard being rewritten.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonPlainOperandsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                private int _next;

                private int Next() => _next++;

                public void NamedGuardArgument(Dictionary<int, int> map, int key)
                {
                    if (map.ContainsKey(key: key))
                    {
                        map.Remove(key);
                    }
                }

                public void NamedMutationKey(Dictionary<int, int> map, int key)
                {
                    if (map.ContainsKey(key))
                    {
                        map.Remove(key: key);
                    }
                }

                public void NamedMutationValue(Dictionary<int, int> map, int key)
                {
                    if (!map.ContainsKey(key))
                    {
                        map.Add(key, value: 1);
                    }
                }

                public void ComplexKey(Dictionary<int, int> map)
                {
                    if (map.ContainsKey(Next()))
                    {
                        map.Remove(Next());
                    }
                }

                public void ComplexReceiver(int key)
                {
                    if (Make().ContainsKey(key))
                    {
                        Make().Remove(key);
                    }
                }

                private static Dictionary<int, int> Make() => new Dictionary<int, int>();
            }
            """);

    /// <summary>Verifies a literal key is accepted as a side-effect-free key.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LiteralKeyIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public void M(Dictionary<int, int> map)
                {
                    if (map.{|PSH1105:ContainsKey|}(1))
                    {
                        map.Remove(1);
                    }
                }
            }
            """);

    /// <summary>Verifies guards and mutations that do not return the expected types are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonBooleanGuardAndMutationAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public readonly struct Flag
            {
                public static implicit operator bool(Flag flag) => true;
            }

            public class FlagRegistry
            {
                public Flag ContainsKey(int key) => default;

                public bool Remove(int key) => true;
            }

            public class VoidRegistry
            {
                public bool ContainsKey(int key) => true;

                public void Remove(int key)
                {
                }

                public void Add(int key, int value)
                {
                }
            }

            public class C
            {
                public void FlagGuard(FlagRegistry registry)
                {
                    if (registry.ContainsKey(1))
                    {
                        registry.Remove(1);
                    }
                }

                public void VoidMutation(VoidRegistry registry)
                {
                    if (registry.ContainsKey(1))
                    {
                        registry.Remove(1);
                    }
                }

                public void NoTryAdd(VoidRegistry registry, int key)
                {
                    if (!registry.ContainsKey(key))
                    {
                        registry.Add(key, 1);
                    }
                }
            }
            """);

    /// <summary>Verifies a mutation that does not bind, while the code is being written, is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnboundMutationIsCleanAsync()
    {
        const string Source = """
            public class Map
            {
                public bool ContainsKey(int key) => true;

                public void Add(string key, int value)
                {
                }

                public bool TryAdd(int key, int value) => true;
            }

            public class Bag
            {
                public bool Contains(int key) => true;

                public bool Remove(string key) => true;
            }

            public class C
            {
                public void Add(Map map, int key)
                {
                    if (!map.ContainsKey(key))
                    {
                        map.Add(key, 1);
                    }
                }

                public void Remove(Bag bag, int key)
                {
                    if (bag.Contains(key))
                    {
                        bag.Remove(key);
                    }
                }
            }
            """;
        var test = new Verify.Test { TestCode = Source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a receiver whose <c>TryAdd</c> is only declared on an implemented interface is still reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TryAddDeclaredOnImplementedInterfaceIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            public interface IMap
            {
                bool TryAdd(int key, int value);
            }

            public class Impl : IMap
            {
                public bool ContainsKey(int key) => false;

                public void Add(int key, int value)
                {
                }

                bool IMap.TryAdd(int key, int value) => true;
            }

            public class C
            {
                public void M(Impl map, int key)
                {
                    if (!map.{|PSH1105:ContainsKey|}(key))
                    {
                        map.Add(key, 1);
                    }
                }
            }
            """);
}
