// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using RoslynCommon.Analyzers.Tests;
using VerifyHidingOverload = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2427HidingGeneralOverloadAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Covers reference-kind and params differences in <see cref="Sst2427HidingGeneralOverloadAnalyzer"/>.</summary>
public class Sst2427HidingGeneralOverloadAnalyzerCoverageTests
{
    /// <summary>Verifies overloads that differ in reference kind or use params are not treated as hiding a base overload.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ReferenceKindAndParamsDifferencesAreCleanAsync()
    {
        const string Source = """
            public class B
            {
                public void M(string value)
                {
                }

                public void N(string[] values)
                {
                }
            }

            public class D : B
            {
                public void M(ref string value)
                {
                }

                public void N(params object[] values)
                {
                }
            }
            """;
        var test = new VerifyHidingOverload.Test { ReferenceAssemblies = AnalyzerFrameworks.Net90, TestCode = Source };
        await test.RunAsync(CancellationToken.None);
    }
}
