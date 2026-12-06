// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using VerifyCast = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2326InterfaceToConcreteCastAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the SST2326 allow-list that does not name the cast target.</summary>
public class Sst2326InterfaceToConcreteCastAnalyzerCoverageTests
{
    /// <summary>Checks a cast is still reported when the allow-list names other and unknown types.</summary>
    /// <returns>The verification task.</returns>
    [Test]
    public async Task AllowListWithoutTheTargetStillReportsAsync()
    {
        var test = new VerifyCast.Test
        {
            TestCode = """
                using System.Collections.Generic;

                class Consumer
                {
                    void Use(IEnumerable<int> items)
                    {
                        var list = ({|SST2326:List<int>|})items;
                        var queue = (Queue<int>)items;
                        _ = list;
                        _ = queue;
                    }
                }
                """,
        };

        test.TestState.AnalyzerConfigFiles.Add(
            ("/.editorconfig", """
            root = true
            [*.cs]
            stylesharp.SST2326.allowed_types = System.Collections.Generic.Queue`1, ,No.Such.Type

            """));

        await test.RunAsync(CancellationToken.None);
    }
}
