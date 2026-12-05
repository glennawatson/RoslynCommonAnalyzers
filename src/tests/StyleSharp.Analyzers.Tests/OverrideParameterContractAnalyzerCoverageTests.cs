// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using VerifyOverrideContract = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.OverrideParameterContractAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers an override with no base method in <see cref="OverrideParameterContractAnalyzer"/>.</summary>
public class OverrideParameterContractAnalyzerCoverageTests
{
    /// <summary>Verifies an override that has nothing to override is left to the compiler.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task OverrideWithoutBaseMethodIsCleanAsync()
    {
        const string Source = """
            public class B
            {
            }

            public class D : B
            {
                public override void {|CS0115:M|}(int a = 1)
                {
                }
            }
            """;
        await VerifyOverrideContract.VerifyAnalyzerAsync(Source);
    }
}
