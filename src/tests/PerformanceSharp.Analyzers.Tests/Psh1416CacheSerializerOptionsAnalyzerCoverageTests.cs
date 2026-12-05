// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1416CacheSerializerOptionsAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the placement and capture checks in <see cref="Psh1416CacheSerializerOptionsAnalyzer"/>.</summary>
public class Psh1416CacheSerializerOptionsAnalyzerCoverageTests
{
    /// <summary>Verifies options built in top-level statements run once and are not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OptionsInTopLevelStatementsAreCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System.Text.Json;

                       var options = new JsonSerializerOptions();
                       System.Console.WriteLine(options);
                       """,
        };
        test.TestState.OutputKind = OutputKind.ConsoleApplication;

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies options built from <c>this</c>, <c>base</c>, parameters or instance state are not reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OptionsBuiltFromCallerStateAreCleanAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System.Text.Json;

                       public class Base
                       {
                           protected int Limit => 3;
                       }

                       public class C : Base
                       {
                           private readonly int _depth = 4;

                           public int Width => 5;

                           public JsonSerializerOptions FromThis() => new JsonSerializerOptions { MaxDepth = this.Width };

                           public JsonSerializerOptions FromBase() => new JsonSerializerOptions { MaxDepth = base.Limit };

                           public JsonSerializerOptions FromField() => new JsonSerializerOptions { MaxDepth = _depth };

                           public JsonSerializerOptions FromProperty() => new JsonSerializerOptions { MaxDepth = Width };

                           public JsonSerializerOptions FromParameterMember(string text) => new JsonSerializerOptions { MaxDepth = text.Length };
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies options built only from constants and static state are reported in each per-call position.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OptionsBuiltFromStaticStateAreReportedAsync()
    {
        var test = new Verify.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = """
                       using System;
                       using System.Text.Json;

                       public class C
                       {
                           private static readonly int StaticDepth = 4;

                           public JsonSerializerOptions Computed => {|PSH1416:new JsonSerializerOptions { MaxDepth = StaticDepth }|};

                           public JsonSerializerOptions Cached { get; } = new JsonSerializerOptions { MaxDepth = StaticDepth };

                           public Func<JsonSerializerOptions> Factory() => () => {|PSH1416:new JsonSerializerOptions()|};

                           public JsonSerializerOptions Local()
                           {
                               return Create();

                               JsonSerializerOptions Create() => {|PSH1416:new JsonSerializerOptions { MaxDepth = StaticDepth }|};
                           }
                       }
                       """,
        };

        await test.RunAsync(CancellationToken.None);
    }
}
