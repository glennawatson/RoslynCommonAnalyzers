// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1114FreezeStaticLookupsAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the framework and type gates in <see cref="Psh1114FreezeStaticLookupsAnalyzer"/>.</summary>
public class Psh1114FreezeStaticLookupsAnalyzerCoverageTests
{
    /// <summary>Verifies a framework without frozen collections is never told to freeze a lookup.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FrameworkWithoutFrozenCollectionsIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net48,
            TestCode = """
                       using System.Collections.Generic;

                       public class C
                       {
                           private static readonly Dictionary<string, int> Map = new Dictionary<string, int>();

                           public bool Has(string key) => Map.ContainsKey(key);
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a user type that only shares the dictionary name is not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UserDictionaryTypeIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       namespace Mine
                       {
                           public class Dictionary<TKey, TValue>
                           {
                               public bool ContainsKey(TKey key) => false;
                           }

                           public class C
                           {
                               private static readonly Dictionary<string, int> Map = new Dictionary<string, int>();

                               public bool Has(string key) => Map.ContainsKey(key);
                           }
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a lookup that is only read through its qualified type name is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task QualifiedReadOnlyUseIsReportedAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System.Collections.Generic;

                       public class C
                       {
                           private static readonly HashSet<string> {|PSH1114:Names|} = new HashSet<string>();

                           public bool Has(string key) => C.Names.Contains(key);
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
