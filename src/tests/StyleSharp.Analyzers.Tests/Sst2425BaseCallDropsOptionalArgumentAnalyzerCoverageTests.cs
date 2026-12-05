// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyDroppedOptional = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2425BaseCallDropsOptionalArgumentAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers base calls outside an override in <see cref="Sst2425BaseCallDropsOptionalArgumentAnalyzer"/>.</summary>
public class Sst2425BaseCallDropsOptionalArgumentAnalyzerCoverageTests
{
    /// <summary>Verifies base calls from non-overrides, property bodies, and overrides without the optional parameter are clean.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task BaseCallsOutsideMatchingOverridesAreCleanAsync()
    {
        const string Source = """
            public class B
            {
                public virtual void M(int x = 1)
                {
                }
            }

            public class D : B
            {
                public string P => base.ToString();

                public override void M(int x)
                {
                    base.M();
                }

                public void N()
                {
                    base.ToString();
                }
            }
            """;
        var test = new VerifyDroppedOptional.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
