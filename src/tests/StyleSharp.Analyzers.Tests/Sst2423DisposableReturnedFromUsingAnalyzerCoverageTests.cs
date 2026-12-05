// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyReturnedFromUsing = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2423DisposableReturnedFromUsingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers yield returns in <see cref="Sst2423DisposableReturnedFromUsingAnalyzer"/>.</summary>
public class Sst2423DisposableReturnedFromUsingAnalyzerCoverageTests
{
    /// <summary>Verifies a using local yielded from an iterator is reported.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task YieldedUsingLocalIsReportedAsync()
    {
        const string Source = """
            public class C
            {
                public System.Collections.Generic.IEnumerable<object> M()
                {
                    using var stream = new System.IO.MemoryStream();
                    yield return {|SST2423:stream|};
                }
            }
            """;
        var test = new VerifyReturnedFromUsing.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
