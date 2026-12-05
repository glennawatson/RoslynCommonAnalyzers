// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.CollectionNativeMethodAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the namespace check in <see cref="CollectionNativeMethodAnalyzer"/>.</summary>
public class CollectionNativeMethodAnalyzerCoverageTests
{
    /// <summary>Verifies list types that only resemble the framework lists, by name or namespace, are not given native predicates.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task LookalikeListTypesAreCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System.Linq;

                       namespace Other.Generic
                       {
                           public class List<T> : System.Collections.Generic.List<T>
                           {
                           }
                       }

                       namespace Foo.Collections.Generic
                       {
                           public class List<T> : System.Collections.Generic.List<T>
                           {
                           }
                       }

                       namespace Outer.System.Collections.Generic
                       {
                           public class List<T> : global::System.Collections.Generic.List<T>
                           {
                           }
                       }

                       namespace System.Collections.Generic
                       {
                           public class ImmutableList<T> : List<T>
                           {
                           }
                       }

                       public class C
                       {
                           public bool First(Other.Generic.List<int> values) => values.Any(x => x > 0);

                           public bool Second(Foo.Collections.Generic.List<int> values) => values.Any(x => x > 0);

                           public bool Third(Outer.System.Collections.Generic.List<int> values) => values.Any(x => x > 0);

                           public bool Fourth(System.Collections.Generic.ImmutableList<int> values) => values.Any(x => x > 0);
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
