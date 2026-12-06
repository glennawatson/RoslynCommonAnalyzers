// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1116AlternateLookupAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the key, span and receiver checks in <see cref="Psh1116AlternateLookupAnalyzer"/>.</summary>
public class Psh1116AlternateLookupAnalyzerCoverageTests
{
    /// <summary>Verifies keys, spans and receivers that cannot use an alternate lookup are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task UnsuitableKeysSpansAndReceiversAreCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System;
                       using System.Collections.Generic;

                       public class Bag
                       {
                           public bool Contains(string key) => false;
                       }

                       public class C
                       {
                           public bool ObjectKeyed(Dictionary<object, int> map, ReadOnlySpan<char> span) => map.ContainsKey(span.ToString());

                           public bool NonGeneric(Bag bag, ReadOnlySpan<char> span) => bag.Contains(span.ToString());

                           public bool NotASpan(Dictionary<string, int> map, char[] chars) => map.ContainsKey(chars.ToString());

                           public bool IntSpan(Dictionary<string, int> map, ReadOnlySpan<int> span) => map.ContainsKey(span.ToString());

                           public bool CapitalisedString(Dictionary<string, int> map, ReadOnlySpan<char> span) => map.ContainsKey(new String(span));

                           public bool ThreeArguments(Dictionary<string, int> map, char[] chars) => map.ContainsKey(new string(chars, 0, 1));

                           public bool PlainKey(Dictionary<string, int> map, string key) => map.ContainsKey(key);
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a framework without <c>GetAlternateLookup</c> is not told to use it.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task FrameworkWithoutAlternateLookupIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net80,
            TestCode = """
                       using System;
                       using System.Collections.Generic;

                       public class C
                       {
                           public bool M(Dictionary<string, int> map, ReadOnlySpan<char> span) => map.ContainsKey(span.ToString());
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a compilation with no dictionary type at all is not analyzed.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task CompilationWithoutDictionaryIsCleanAsync()
    {
        const string Source = "class C { bool M(Map map, Span span) => map.ContainsKey(span.ToString()); }";
        var diagnostics = await ReferencelessCompilationAnalysis.GetAnalyzerDiagnosticsAsync(new Psh1116AlternateLookupAnalyzer(), Source);
        await Assert.That(diagnostics).IsEmpty();
    }
}
