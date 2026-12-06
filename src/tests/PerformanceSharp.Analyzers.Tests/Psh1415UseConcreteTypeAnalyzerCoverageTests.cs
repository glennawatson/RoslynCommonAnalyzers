// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1415UseConcreteTypeAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the initializer, usage and scope checks in <see cref="Psh1415UseConcreteTypeAnalyzer"/>.</summary>
public class Psh1415UseConcreteTypeAnalyzerCoverageTests
{
    /// <summary>Verifies locals without a creation initializer are not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LocalsWithoutCreationInitializerAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                private static IList<int> Make() => new List<int>();

                public int M()
                {
                    IList<int> declaredLater;
                    declaredLater = new List<int>();
                    IList<int> fromCall = Make();
                    List<int> alreadyConcrete = new List<int>();
                    return declaredLater.Count + fromCall.Count + alreadyConcrete.Count;
                }
            }
            """);

    /// <summary>Verifies a local created inside a lambda is judged within the lambda and reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LocalInsideLambdaIsReportedAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System;
            using System.Collections.Generic;

            public class C
            {
                public Action Make() => () =>
                {
                    {|PSH1415:IList<int>|} list = new List<int>();
                    list.Add(1);
                };
            }
            """);

    /// <summary>Verifies indexer and <c>foreach</c> reads count as calls the concrete type could make direct.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task IndexerAndForeachUsesAreReportedAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public int Indexed()
                {
                    {|PSH1415:IList<int>|} list = new List<int>();
                    return list[0];
                }

                public int Enumerated()
                {
                    {|PSH1415:IEnumerable<int>|} items = new List<int>();
                    var total = 0;
                    foreach (var item in items)
                    {
                        total += item;
                    }

                    return total;
                }
            }
            """);

    /// <summary>Verifies a value only compared or passed along dispatches nothing and is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PassedAlongOnlyIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                private static void Consume(IList<int> list)
                {
                }

                public void M()
                {
                    IList<int> list = new List<int>();
                    Consume(list);
                }
            }
            """);

    /// <summary>Verifies a reference-passed or reassigned local keeps its interface type.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task RefPassedAndReassignedLocalsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                private static void Replace(ref IList<int> list)
                {
                    list = new int[1];
                }

                private static IList<int> Make() => new List<int>();

                public void ByReference()
                {
                    IList<int> list = new List<int>();
                    list.Add(1);
                    Replace(ref list);
                }

                public void ReassignedFromCall()
                {
                    IList<int> list = new List<int>();
                    list.Add(1);
                    list = Make();
                }

                public void ReassignedToAnotherType()
                {
                    IList<int> list = new List<int>();
                    list.Add(1);
                    list = new int[1];
                }

                public void ReassignedToAnotherCreation()
                {
                    ICollection<int> list = new List<int>();
                    list.Add(1);
                    list = new HashSet<int>();
                }
            }
            """);

    /// <summary>Verifies a member the concrete type implements explicitly keeps the interface declaration.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExplicitInterfaceImplementationsAreCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System;
            using System.Collections.Generic;

            public interface IHasEvent
            {
                event Action Changed;

                int Value { get; }

                int Compute();
            }

            public class Impl : IHasEvent
            {
                event Action IHasEvent.Changed
                {
                    add
                    {
                    }

                    remove
                    {
                    }
                }

                int IHasEvent.Value => 1;

                int IHasEvent.Compute() => 2;
            }

            public class C
            {
                public void Subscribe()
                {
                    IHasEvent source = new Impl();
                    source.Changed += () => { };
                }

                public int Property()
                {
                    IHasEvent source = new Impl();
                    return source.Value;
                }

                public int Method()
                {
                    IHasEvent source = new Impl();
                    return source.Compute();
                }
            }
            """);

    /// <summary>Verifies a member the list implements explicitly keeps the interface declaration.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ExplicitListMemberIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public bool ReadOnlyFlag()
                {
                    ICollection<int> list = new List<int>();
                    return list.IsReadOnly;
                }
            }
            """);

    /// <summary>Verifies a private field is reported, while a public one and a field of a partial type are not.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task FieldShapesAreJudgedSeparatelyAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class Reported
            {
                private readonly {|PSH1415:IList<int>|} _items = new List<int>();

                public void Add() => _items.Add(1);
            }

            public class PublicField
            {
                public readonly IList<int> Items = new List<int>();

                public void Add() => Items.Add(1);
            }

            public class Multiple
            {
                private readonly IList<int> _first = new List<int>(), _second = new List<int>();

                public void Add()
                {
                    _first.Add(1);
                    _second.Add(1);
                }
            }

            public partial class Split
            {
                private readonly IList<int> _items = new List<int>();

                public void Add() => _items.Add(1);
            }

            public partial class Split
            {
            }
            """);

    /// <summary>Verifies an interface local left unassigned, or created as a delegate or a type parameter, is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NonClassOrStructCreationIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync(
            """
            using System;

            public class C
            {
                public void Unassigned()
                {
                    ICloneable value;
                    value = null;
                    _ = value.Clone();
                }

                public void Delegate()
                {
                    ICloneable value = new Action(Delegate);
                    _ = value.Clone();
                }

                public void Generic<T>()
                    where T : IDisposable, new()
                {
                    IDisposable value = new T();
                    value.Dispose();
                }
            }
            """);
}
