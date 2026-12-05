// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyToStringNull = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2431ToStringReturnsNullAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers wrapped null returns in <see cref="Sst2431ToStringReturnsNullAnalyzer"/>.</summary>
public class Sst2431ToStringReturnsNullAnalyzerCoverageTests
{
    /// <summary>Verifies nulls hidden behind casts, parentheses, suppressions and conditionals are reported.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task WrappedNullReturnsAreReportedAsync()
    {
        const string Source = """
            public class C
            {
                public bool Flag;

                public override string ToString()
                {
                    if (Flag)
                    {
                        return {|SST2431:(string)null|};
                    }

                    if (Flag)
                    {
                        return {|SST2431:(null)|};
                    }

                    if (Flag)
                    {
                        return {|SST2431:null!|};
                    }

                    return (Flag ? {|SST2431:null|} : "x");
                }
            }
            """;
        var test = new VerifyToStringNull.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
