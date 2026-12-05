// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyParameterizedTest = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2505ParameterizedTestWithoutDataSourceAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for non-named parameter types in <see cref="Sst2505ParameterizedTestWithoutDataSourceAnalyzer"/>.</summary>
public class Sst2505ParameterizedTestWithoutDataSourceAnalyzerCoverageTests
{
    /// <summary>Minimal TUnit attribute stubs, including the data-source interface its data attributes implement.</summary>
    private const string TUnitStubs = """
                                      namespace TUnit.Core
                                      {
                                          using System;
                                          public interface IDataSourceAttribute { }
                                          public sealed class TestAttribute : Attribute { }
                                      }
                                      """;

    /// <summary>Verifies a test whose only parameter is an array is reported because no runner injects an array.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ArrayParameterWithoutDataSourceIsReportedAsync()
    {
        var test = new VerifyParameterizedTest.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net90,
            TestCode = $$"""
                         public class Tests
                         {
                             [TUnit.Core.Test]
                             public void {|SST2505:Run|}(int[] values)
                             {
                             }
                         }

                         {{TUnitStubs}}
                         """,
        };
        await test.RunAsync(CancellationToken.None);
    }
}
