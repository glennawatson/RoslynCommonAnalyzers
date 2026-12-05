// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyReadonlyGenericWrite = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2421ReadonlyGenericFieldWriteAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers indexer writes in <see cref="Sst2421ReadonlyGenericFieldWriteAnalyzer"/>.</summary>
public class Sst2421ReadonlyGenericFieldWriteAnalyzerCoverageTests
{
    /// <summary>Verifies an indexer assignment through a readonly generic field is reported.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task IndexerWriteThroughReadonlyFieldIsReportedAsync()
    {
        const string Source = """
            public class C<T>
                where T : System.Collections.Generic.IList<int>
            {
                private readonly T _items;

                public C(T items)
                {
                    _items = items;
                }

                public void M()
                {
                    {|SST2421:_items[0] = 1|};
                }
            }
            """;
        var test = new VerifyReadonlyGenericWrite.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
