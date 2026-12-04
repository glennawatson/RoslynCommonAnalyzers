// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using RoslynCommon.Analyzers.Tests;

using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1116AlternateLookupAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Tests for <see cref="Psh1116AlternateLookupAnalyzer"/> (PSH1116 alternate lookups).</summary>
public class AlternateLookupAnalyzerUnitTest
{
    /// <summary>Verifies C# 12 cannot pass a span to an alternate lookup even when the API is present.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test]
    public async Task WithoutRefStructTypeArgumentsIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System;
                       using System.Collections.Generic;
                       class C
                       {
                           bool M(Dictionary<string, int> map, ReadOnlySpan<char> name)
                               => map.ContainsKey(name.ToString());
                       }
                       """,
        };

        test.SolutionTransforms.Add(static (solution, projectId) =>
        {
            var options = (CSharpParseOptions)solution.GetProject(projectId)!.ParseOptions!;
            return solution.WithProjectParseOptions(projectId, options.WithLanguageVersion(LanguageVersion.CSharp12));
        });

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies the rule stays silent on .NET 8, which predates alternate lookups.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task WithoutAlternateLookupIsCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net80,
            TestCode = """
                       using System;
                       using System.Collections.Generic;

                       public class C
                       {
                           public bool M(Dictionary<string, int> map, ReadOnlySpan<char> name)
                           {
                               return map.ContainsKey(name.ToString());
                           }
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a span materialized with ToString for a dictionary probe is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task SpanToStringProbeIsReportedAsync() =>
        VerifyAsync(
            """
            using System;
            using System.Collections.Generic;

            public class C
            {
                public bool M(Dictionary<string, int> map, ReadOnlySpan<char> name)
                    => map.ContainsKey({|PSH1116:name.ToString()|});
            }
            """);

    /// <summary>Verifies a span materialized with the string constructor for a set probe is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task NewStringSetProbeIsReportedAsync() =>
        VerifyAsync(
            """
            using System;
            using System.Collections.Generic;

            public class C
            {
                public bool M(HashSet<string> names, Span<char> name)
                    => names.Contains({|PSH1116:new string(name)|});
            }
            """);

    /// <summary>Verifies probing with an existing string stays clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task StringKeyProbeIsCleanAsync() =>
        VerifyAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public bool M(Dictionary<string, int> map, string name) => map.ContainsKey(name);
            }
            """);

    /// <summary>Verifies a materialized key that outlives the probe stays clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task MaterializedKeyStoredFirstIsCleanAsync() =>
        VerifyAsync(
            """
            using System;
            using System.Collections.Generic;

            public class C
            {
                public string M(Dictionary<string, int> map, ReadOnlySpan<char> name)
                {
                    var key = name.ToString();
                    map.ContainsKey(key);
                    return key;
                }
            }
            """);

    /// <summary>Runs a verification against the .NET 9 reference assemblies.</summary>
    /// <param name="source">The test source.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new Verify.Test { ReferenceAssemblies = ReferenceAssemblies.Net.Net90, TestCode = source, };
        await test.RunAsync(CancellationToken.None);
    }
}
