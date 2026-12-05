// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using VerifyLoopCondition = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.LoopConditionAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers constant loop conditions in <see cref="LoopConditionAnalyzer"/>.</summary>
public class LoopConditionAnalyzerCoverageTests
{
    /// <summary>Verifies a loop whose condition names no variable is not reported as invariant.</summary>
    /// <param name="loop">The loop statement.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("while (1 < 2) { }")]
    [Arguments("for (; 1 < 2; ) { }")]
    public async Task ConditionWithoutVariablesIsCleanAsync(string loop)
    {
        var source = $$"""
            public class C
            {
                public void M()
                {
                    {{loop}}
                }
            }
            """;
        await VerifyLoopCondition.VerifyAnalyzerAsync(source);
    }
}
