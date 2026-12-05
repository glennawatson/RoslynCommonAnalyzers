// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;

using Verify = PerformanceSharp.Analyzers.Tests.CSharpAnalyzerVerifier<
    PerformanceSharp.Analyzers.Psh1017PropertyCopiesCollectionAnalyzer>;

namespace PerformanceSharp.Analyzers.Tests;

/// <summary>Coverage tests for <see cref="Psh1017PropertyCopiesCollectionAnalyzer"/> accessor shapes.</summary>
public class Psh1017PropertyCopiesCollectionAnalyzerCoverageTests
{
    /// <summary>Verifies a property with only a setter stays clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task SetOnlyPropertyIsCleanAsync()
    {
        const string Source = """
            public class C
            {
                private int[] _values = new int[0];

                public int[] Values
                {
                    set { _values = value; }
                }
            }
            """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a getter-only auto-property stays clean.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task AutoPropertyIsCleanAsync()
    {
        const string Source = """
            public class C
            {
                public int[] Values { get; } = new int[0];
            }
            """;
        var test = new Verify.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
