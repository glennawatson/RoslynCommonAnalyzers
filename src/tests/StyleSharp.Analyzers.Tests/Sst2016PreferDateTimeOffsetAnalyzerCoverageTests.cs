// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyDateTimeOffset = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2016PreferDateTimeOffsetAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for indexer parameters in <see cref="Sst2016PreferDateTimeOffsetAnalyzer"/>.</summary>
public class Sst2016PreferDateTimeOffsetAnalyzerCoverageTests
{
    /// <summary>Verifies a <c>DateTime</c> parameter on a public indexer is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task IndexerParameterIsReportedAsync()
    {
        var test = new VerifyDateTimeOffset.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net80,
            TestCode = """
                       using System;

                       public class C
                       {
                           public int this[{|SST2016:DateTime|} when] => when.Year;
                       }
                       """,
        };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a <c>DateTime</c> parameter on an internal indexer is left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task InternalIndexerParameterIsCleanAsync()
    {
        var test = new VerifyDateTimeOffset.Test
        {
            ReferenceAssemblies = AnalyzerFrameworks.Net80,
            TestCode = """
                       using System;

                       internal class C
                       {
                           public int this[DateTime when] => when.Year;
                       }
                       """,
        };
        await test.RunAsync(CancellationToken.None);
    }
}
