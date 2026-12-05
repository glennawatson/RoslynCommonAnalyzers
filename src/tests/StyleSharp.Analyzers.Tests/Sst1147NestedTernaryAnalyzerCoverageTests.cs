// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using VerifyNestedTernary = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst1147NestedTernaryAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for parenthesized nesting in <see cref="Sst1147NestedTernaryAnalyzer"/>.</summary>
public class Sst1147NestedTernaryAnalyzerCoverageTests
{
    /// <summary>Verifies a conditional wrapped in parentheses inside another conditional is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task ParenthesizedNestedConditionalIsReportedAsync() => VerifyNestedTernary.VerifyAnalyzerAsync(
            """
            public class C
            {
                public int M(bool first, bool second) => first ? ({|SST1147:second ? 1 : 2|}) : 3;
            }
            """);
}
