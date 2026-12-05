// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1503PreferOutputCachingAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for the partial-marker handling in <see cref="Psh1503PreferOutputCachingAnalyzer"/>.</summary>
public class Psh1503PreferOutputCachingAnalyzerCoverageTests
{
    /// <summary>The service collection and application builder abstractions both extensions target.</summary>
    private const string AbstractionsSource = """
        namespace Microsoft.Extensions.DependencyInjection
        {
            public interface IServiceCollection
            {
            }
        }

        namespace Microsoft.AspNetCore.Builder
        {
            public interface IApplicationBuilder
            {
            }
        }
        """;

    /// <summary>The output-cache extensions type that gates the rule.</summary>
    private const string OutputCacheSource = """
        namespace Microsoft.Extensions.DependencyInjection
        {
            public static class OutputCacheServiceCollectionExtensions
            {
                public static IServiceCollection AddOutputCache(this IServiceCollection services) => services;
            }
        }
        """;

    /// <summary>Only the service-collection half of the legacy response-caching extensions.</summary>
    private const string ServicesOnlySource = """
        namespace Microsoft.Extensions.DependencyInjection
        {
            public static class ResponseCachingServicesExtensions
            {
                public static IServiceCollection AddResponseCaching(this IServiceCollection services) => services;
            }
        }
        """;

    /// <summary>Verifies a project with output caching but no legacy response-caching types is never reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task OutputCachingWithoutLegacyTypesIsCleanAsync()
    {
        const string Source = """
                              using Microsoft.AspNetCore.Builder;
                              using Microsoft.Extensions.DependencyInjection;

                              public static class Mine
                              {
                                  public static IServiceCollection AddResponseCaching(this IServiceCollection services) => services;
                              }

                              public class C
                              {
                                  public void M(IServiceCollection services) => services.AddResponseCaching();
                              }
                              """;

        await RunAsync(Source, AbstractionsSource, OutputCacheSource);
    }

    /// <summary>Verifies the service-collection extension alone is reported, and a lookalike builder method is not.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ServicesExtensionAloneIsReportedAndLookalikeIsCleanAsync()
    {
        const string Source = """
                              using Microsoft.AspNetCore.Builder;
                              using Microsoft.Extensions.DependencyInjection;

                              public static class Mine
                              {
                                  public static IApplicationBuilder UseResponseCaching(this IApplicationBuilder app) => app;
                              }

                              public class C
                              {
                                  public void M(IServiceCollection services, IApplicationBuilder app)
                                  {
                                      {|PSH1503:services.AddResponseCaching()|};
                                      app.UseResponseCaching();
                                  }
                              }
                              """;

        await RunAsync(Source, AbstractionsSource, OutputCacheSource, ServicesOnlySource);
    }

    /// <summary>Runs the analyzer over the source with the given stub files added.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <param name="stubs">The stub files to add to the compilation.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task RunAsync(string source, params string[] stubs)
    {
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = source };
        for (var i = 0; i < stubs.Length; i++)
        {
            test.TestState.Sources.Add(stubs[i]);
        }

        await test.RunAsync(CancellationToken.None);
    }
}
