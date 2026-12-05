// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using RoslynCommon.Analyzers.Tests;
using VerifyTimeProvider = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2010UseTimeProviderAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for clock reads outside a type in <see cref="Sst2010UseTimeProviderAnalyzer"/>.</summary>
public class Sst2010UseTimeProviderAnalyzerCoverageTests
{
    /// <summary>Verifies a clock read in a top-level statement is left alone because there is no type to hold a provider.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task TopLevelClockReadIsCleanAsync()
    {
        var test = new VerifyTimeProvider.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net80,
            TestCode = """
                       using System;

                       var now = DateTime.UtcNow;
                       Console.WriteLine(now);
                       """,
        };
        test.TestState.OutputKind = OutputKind.ConsoleApplication;
        await test.RunAsync(CancellationToken.None);
    }
}
