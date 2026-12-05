// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyTupleNaming = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1316TupleElementNamingAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for unnamed and underscore element names in <see cref="Sst1316TupleElementNamingAnalyzer"/>.</summary>
public class Sst1316TupleElementNamingAnalyzerCoverageTests
{
    /// <summary>Verifies underscore-only and unnamed tuple elements are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task UnderscoreAndUnnamedElementsAreCleanAsync() => VerifyTupleNaming.VerifyAnalyzerAsync(
            """
            public class C
            {
                public (int _, int Valid) Named() => (default, default);

                public (int, int) Unnamed() => (1, 2);
            }
            """);
}
