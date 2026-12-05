// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Verify = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1421WriteOnlyPropertyAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for the accessor-list edge cases of <see cref="Sst1421WriteOnlyPropertyAnalyzer"/> (SST1421).</summary>
public class Sst1421WriteOnlyPropertyAnalyzerCoverageTests
{
    /// <summary>Verifies a property with an empty accessor list is not a write-only property.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PropertyWithEmptyAccessorListIsCleanAsync() =>
        Verify.VerifyAnalyzerAsync("""
            public class C
            {
                public int {|CS0548:Value|} { }
            }
            """);
}
