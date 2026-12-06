// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1124UseLinkedListEndPropertyAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the receiver type checks in <see cref="Psh1124UseLinkedListEndPropertyAnalyzer"/>.</summary>
public class Psh1124UseLinkedListEndPropertyAnalyzerCoverageTests
{
    /// <summary>Source holding types that only resemble the framework linked list.</summary>
    private const string LookalikeLinkedListSource = """
                       using System.Collections.Generic;
                       using System.Linq;

                       namespace Other
                       {
                           public class LinkedList<T> : List<T>
                           {
                           }
                       }

                       namespace Foo.Collections.Generic
                       {
                           public class LinkedList<T> : List<T>
                           {
                           }
                       }

                       namespace Outer.System.Collections.Generic
                       {
                           public class LinkedList<T> : List<T>
                           {
                           }
                       }

                       namespace System.Collections.Generic
                       {
                           public class LinkedList<TKey, TValue> : List<TKey>
                           {
                           }
                       }

                       namespace Mine
                       {
                           public class Chain<T> : List<T>
                           {
                           }
                       }

                       public class C
                       {
                           public int Plain(List<int> values) => values.First();

                           public int Array(int[] values) => values.Last();

                           public int Renamed(Mine.Chain<int> values) => values.First();

                           public int First(Other.LinkedList<int> values) => values.First();

                           public int Second(Foo.Collections.Generic.LinkedList<int> values) => values.Last();

                           public int Third(Outer.System.Collections.Generic.LinkedList<int> values) => values.First();

                           public int Fourth(System.Collections.Generic.LinkedList<int, int> values) => values.Last();
                       }
                       """;

    /// <summary>Verifies types that only resemble the framework linked list are not told to use <c>First</c> or <c>Last</c> properties.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LookalikeLinkedListTypesAreCleanAsync()
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = LookalikeLinkedListSource, };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a linked list whose end members are missing, fields, or do not hold a node with a value is not told to use them.</summary>
    /// <param name="members">The end members the stand-in linked list declares.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    [Arguments("public T First => default!;")]
    [Arguments("public string First => \"\"; public LinkedListNode<T>? Last;")]
    public async Task EndMembersWithoutANodeValueAreCleanAsync(string members)
    {
        var source = $$"""
                       #nullable enable
                       using System.Collections;
                       using System.Collections.Generic;
                       using System.Linq;

                       namespace System.Collections.Generic
                       {
                           public class LinkedList<T> : IEnumerable<T>
                           {
                               {{members}}

                               public IEnumerator<T> GetEnumerator() => null!;

                               IEnumerator IEnumerable.GetEnumerator() => null!;
                           }
                       }

                       public class C
                       {
                           public int A(LinkedList<int> values) => values.First();

                           public int B(LinkedList<int> values) => values.Last();
                       }
                       """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source, CompilerDiagnostics = Microsoft.CodeAnalysis.Testing.CompilerDiagnostics.None };

        await test.RunAsync(CancellationToken.None);
    }
}
