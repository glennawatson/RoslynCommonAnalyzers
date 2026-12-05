// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyLocalNaming = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1312LocalVariableNamingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for constant locals in <see cref="Sst1312LocalVariableNamingAnalyzer"/>.</summary>
public class Sst1312LocalVariableNamingAnalyzerCoverageTests
{
    /// <summary>Verifies a constant local named in PascalCase is not held to the camelCase rule.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ConstantLocalIsCleanAsync() => VerifyLocalNaming.VerifyAnalyzerAsync(
            """
            public class C
            {
                public int M()
                {
                    const int Limit = 3;
                    return Limit;
                }
            }
            """);
}
