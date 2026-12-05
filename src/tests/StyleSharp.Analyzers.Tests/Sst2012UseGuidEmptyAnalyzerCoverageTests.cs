// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyGuidEmpty = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2012UseGuidEmptyAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for target-typed construction in <see cref="Sst2012UseGuidEmptyAnalyzer"/>.</summary>
public class Sst2012UseGuidEmptyAnalyzerCoverageTests
{
    /// <summary>Verifies target-typed constructions of other generic types and tuples are left alone.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task TargetTypedConstructionOfOtherTypesIsCleanAsync() => VerifyGuidEmpty.VerifyAnalyzerAsync(
            """
            using System.Collections.Generic;

            public class C
            {
                public int M()
                {
                    List<int> list = new();
                    (int, int) pair = new();
                    return list.Count + pair.Item1;
                }
            }
            """);
}
